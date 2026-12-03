'use strict';
// Consistência documental. Nenhuma dependência, execução de jogo ou acesso à rede.
const fs = require('node:fs');
const path = require('node:path');
const cp = require('node:child_process');
const assert = require('node:assert/strict');
const dir = __dirname;
const root = path.resolve(dir, '../../..');
const prefix = 'docs/conteudo/cavernas-igneas/';
const m = JSON.parse(fs.readFileSync(path.join(dir, 'manifesto.json'), 'utf8'));
const keys = ['sources', 'areas', 'connections', 'creature_types', 'spawns',
  'groups', 'patrols', 'bosses', 'mechanics', 'interactives', 'objectives',
  'gaps', 'divergences', 'adaptations'];
const classes = new Set(['confirmado_referencia', 'indicio_sem_patch',
  'reconstrucao', 'desconhecido_conflitante', 'adaptacao_proposta']);
const ids = new Map();
assert.equal(m.manifest_version, '0.1.0');
assert.match(m.base.documentation_sha, /^[a-f0-9]{40}$/);
assert.equal(m.reference.approval, 'provisoria_sem_aceite');
assert.equal(m.reference.exact_patch_confirmed, false);
assert.equal(m.coverage.reference_population_total, null);
for (const key of keys) {
  assert(Array.isArray(m[key]), key);
  for (const r of m[key]) {
    assert.equal(typeof r.id, 'string');
    assert(!ids.has(r.id), 'ID duplicado: ' + r.id);
    ids.set(r.id, key);
    if (key === 'sources') {
      for (const field of ['title', 'publisher', 'nature', 'locator', 'claims', 'limitations']) {
        assert.equal(typeof r[field], 'string', r.id + '.' + field);
        assert(r[field].length > 0);
      }
      assert.equal(r.consulted_at, '2026-12-03');
      assert.equal(new URL(r.url).protocol, 'https:');
      assert('represented_version' in r);
    } else {
      assert(classes.has(r.classification), r.id + ': classe');
      assert(Array.isArray(r.evidence), r.id + ': evidência');
      if (!['gaps', 'adaptations'].includes(key)) assert(r.evidence.length > 0, r.id);
      for (const e of r.evidence) assert(e.locator && e.source_id, r.id + ': localizador');
    }
  }
}
const typed = {
  source_id: 'sources', from_id: 'areas', to_id: 'areas', area_id: 'areas',
  area_ids: 'areas', creature_type_id: 'creature_types', creature_type_ids: 'creature_types',
  boss_id: 'bosses', group_id: 'groups', mechanic_ids: 'mechanics', behavior_ids: 'mechanics',
  interactive_ids: 'interactives', objective_ids: 'objectives'
};
let references = 0;
function visit(value, location = '') {
  if (!value || typeof value !== 'object') return;
  for (const [key, child] of Object.entries(value)) {
    const loc = location + '.' + key;
    if (key === 'external_ids') {
      for (const ext of child) assert(ext.namespace && ext.value && 'version' in ext, loc);
      continue;
    }
    if (key.endsWith('_id') || key.endsWith('_ids')) {
      for (const id of Array.isArray(child) ? child : [child]) {
        if (id === null) continue;
        assert.equal(typeof id, 'string', loc);
        assert(ids.has(id), 'Referência não resolvida: ' + loc + '=' + id);
        if (typed[key]) assert.equal(ids.get(id), typed[key], loc);
        references++;
      }
    }
    visit(child, loc);
  }
}
visit(m);
for (const r of [...m.spawns, ...m.groups]) {
  assert(ids.has(r.area_id), r.id + ': sem área');
  assert(['relatada_na_fonte', 'desconhecida'].includes(r.quantity.kind));
  const n = r.quantity.value;
  assert(n === null || (Number.isInteger(n) && n > 0), r.id + ': quantidade');
  if (n === null) assert.equal(r.quantity.kind, 'desconhecida');
  if (r.members && n !== null) {
    assert(r.members.every(x => Number.isInteger(x.count) && x.count > 0), r.id);
    assert.equal(r.members.reduce((sum, x) => sum + x.count, 0), n, r.id + ': soma');
  }
  assert.equal('spawn_coordinates' in r ? r.spawn_coordinates : r.coordinates, null);
}
for (const t of m.creature_types) {
  assert.equal(t.reference_total, null, t.id + ': censo não certificado');
  assert.equal(t.location_classification, 'reconstrucao');
  assert(t.location_evidence.length > 0);
  for (const c of t.reported_totals) assert(c.total === null || (Number.isInteger(c.total) && c.total > 0));
}
for (const p of m.patrols) {
  assert(p.area_ids.length > 0);
  for (const k of ['count', 'waypoints', 'waits', 'return_point', 'aggro_link']) assert.equal(p[k], null);
}
const adjacency = new Map(m.areas.map(a => [a.id, []]));
const edges = new Set();
for (const c of m.connections) {
  assert.notEqual(c.from_id, c.to_id, c.id);
  assert(['bidirectional', 'forward'].includes(c.direction));
  const edge = [c.from_id, c.to_id, c.direction].join(':');
  assert(!edges.has(edge), 'Aresta duplicada: ' + c.id);
  edges.add(edge);
  adjacency.get(c.from_id).push(c.to_id);
  if (c.direction === 'bidirectional') adjacency.get(c.to_id).push(c.from_id);
  assert.equal(c.geometry, 'esquematica');
}
function reachable(start) {
  const seen = new Set([start]), queue = [start];
  for (let i = 0; i < queue.length; i++) for (const to of adjacency.get(queue[i])) {
    if (!seen.has(to)) { seen.add(to); queue.push(to); }
  }
  return seen;
}
assert.equal(reachable('A01').size, m.areas.length, 'Áreas desconectadas');
const expectedBosses = ['Oggleflint', 'Taragaman the Hungerer', 'Jergosh the Invoker', 'Bazzalan'];
assert.deepEqual(m.bosses.map(b => b.name).sort(), expectedBosses.sort(), 'Reconciliação do elenco F01/F04/F05');
for (const b of m.bosses) {
  assert(reachable(b.area_id).has('A01'), b.id + ': sem retorno macro');
  assert(m.spawns.some(s => s.boss_id === b.id && s.area_id === b.area_id), b.id + ': localização');
  const g = m.groups.find(g => g.id === b.group_id);
  assert(g.members.some(x => x.boss_id === b.id && x.count === 1), b.id + ': grupo');
  for (const id of b.mechanic_ids) assert.equal(m.mechanics.find(x => x.id === id).boss_id, b.id);
}
for (const a of m.adaptations) assert.equal(a.classification, 'adaptacao_proposta');
assert(m.gaps.some(g => g.blocks_full_acceptance), 'Lacunas impeditivas devem permanecer explícitas');
const markdown = fs.readdirSync(dir).filter(f => f.endsWith('.md'));
let localLinks = 0;
for (const f of markdown) {
  const text = fs.readFileSync(path.join(dir, f), 'utf8');
  for (const match of text.matchAll(/\[[^\]]*\]\(([^)]+)\)/g)) {
    const target = match[1];
    if (/^https?:/.test(target) || target.startsWith('#')) continue;
    assert(fs.existsSync(path.resolve(dir, target.split('#')[0])), f + ': link ' + target);
    localLinks++;
  }
}
const pop = fs.readFileSync(path.join(dir, 'POPULACAO-E-ENCONTROS.md'), 'utf8');
for (const t of m.creature_types) {
  const row = `| ${t.id} | ${t.name} | ${t.reported_totals[0].total ?? 'null'} | ${t.reported_totals[1].total ?? 'null'} |`;
  assert(pop.includes(row), 'Tabela de contagens divergente: ' + t.id);
}
const map = fs.readFileSync(path.join(dir, 'MAPA-E-CONEXOES.md'), 'utf8');
for (const a of m.areas) assert(map.includes(`| ${a.id} | ${a.name} |`), 'Legenda divergente: ' + a.id);
const diagram = map.match(/```mermaid\n([\s\S]*?)```/)[1];
let diagramEdges = 0;
for (const c of m.connections) {
  const line = c.direction === 'forward' ? `${c.from_id} -. ${c.id} .-> ${c.to_id}` : `${c.from_id} <--> ${c.to_id}`;
  assert(diagram.includes(line), 'Grafo documental diverge: ' + c.id);
  diagramEdges++;
}
assert.equal(diagram.trim().split('\n').length - 1, diagramEdges, 'Aresta extra no diagrama');
function git(args) { return cp.execFileSync('git', args, {cwd: root, encoding: 'utf8'}).trim(); }
assert.equal(git(['branch', '--show-current']), m.base.branch);
assert.equal(git(['rev-parse', m.base.documentation_sha + '^{commit}']), m.base.documentation_sha);
const changed = new Set([
  ...git(['diff', '--name-only', m.base.documentation_sha, '--']).split('\n'),
  ...git(['ls-files', '--others', '--exclude-standard']).split('\n')
].filter(Boolean));
for (const f of changed) assert(f.startsWith(prefix), 'Arquivo fora do escopo: ' + f);
git(['diff', '--check', m.base.documentation_sha, '--']);
console.log(JSON.stringify({result: 'PASS', ids: ids.size, references,
  areas: m.areas.length, connections: m.connections.length,
  creature_types: m.creature_types.length, boss_spawns: m.spawns.length,
  group_observations: m.groups.length, patrol_regions: m.patrols.length,
  bosses: m.bosses.length, mechanics: m.mechanics.length, local_links: localLinks,
  changed_files: changed.size, full_historical_fidelity: 'NOT_PROVEN'}, null, 2));
