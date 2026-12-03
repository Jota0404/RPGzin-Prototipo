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
  'gaps', 'divergences', 'adaptations', 'reconstruction_datasets', 'observations',
  'investigations', 'plans'];
const classes = new Set(['confirmado_referencia', 'indicio_sem_patch',
  'reconstrucao', 'desconhecido_conflitante', 'adaptacao_proposta']);
const ids = new Map();
assert.equal(m.manifest_version, '0.3.0');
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
  interactive_ids: 'interactives', objective_ids: 'objectives', dataset_id: 'reconstruction_datasets'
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
// Dados crus têm IDs próprios do banco, não IDs do manifesto. Validá-los no seu
// namespace evita confundir, por exemplo, creature.id com um ID documental.
const raw = JSON.parse(fs.readFileSync(path.join(dir, 'reconstrucoes.json'), 'utf8'));
assert.equal(raw.historical_certification, false);
assert.equal(raw.datasets.length, m.reconstruction_datasets.length);
const recordKeys = new Set();
let rawSpawns = 0, rawWaypoints = 0, rawLinks = 0;
for (const d of raw.datasets) {
  const catalog = m.reconstruction_datasets.find(x => x.source_id === d.source_id);
  assert(catalog && ids.get(d.source_id) === 'sources');
  assert.equal(catalog.classification, 'reconstrucao');
  assert.equal(d.classification, 'reconstrucao');
  assert.equal(catalog.reference_certified, false);
  assert.equal(catalog.input_sha256, d.input_sha256);
  assert.match(d.input_sha256, /^[a-f0-9]{64}$/);
  assert.deepEqual(catalog.table_counts, Object.fromEntries(Object.entries(d.tables).map(([t, rows]) => [t, rows.length])));
  const creatures = d.tables.creature, guids = new Set(creatures.map(r => r.guid));
  assert.equal(guids.size, creatures.length, d.source_id + ': GUID repetido');
  const templates = d.tables.creature_template || raw.datasets.find(x => x.source_id === 'F26').tables.creature_template;
  const entries = new Set(templates.map(r => r.Entry ?? r.entry));
  for (const r of creatures) {
    assert.equal(r.map, 389);
    assert(entries.has(r.id), d.source_id + ': entry sem template no recorte');
    for (const k of ['position_x', 'position_y', 'position_z', 'orientation', 'spawntimesecsmin', 'spawntimesecsmax']) assert(Number.isFinite(r[k]), d.source_id + ':' + k);
    assert(r.spawntimesecsmin >= 0 && r.spawntimesecsmax >= r.spawntimesecsmin);
  }
  for (const [table, rows] of Object.entries(d.tables)) for (const r of rows) {
    assert(r._record_key?.startsWith(d.source_id + '/' + table + '/'));
    assert(!recordKeys.has(r._record_key), 'Chave crua duplicada: ' + r._record_key);
    recordKeys.add(r._record_key);
  }
  for (const r of d.tables.creature_movement || []) {
    assert(guids.has(r.Id ?? r.id), 'Waypoint sem spawn: ' + r._record_key);
    for (const value of [r.PositionX ?? r.position_x, r.PositionY ?? r.position_y, r.PositionZ ?? r.position_z, r.WaitTime ?? r.waittime]) assert(Number.isFinite(value));
  }
  for (const r of d.tables.creature_linking || []) assert(guids.has(r.guid) && guids.has(r.master_guid), 'Vínculo GUID externo ao recorte');
  for (const r of d.tables.creature_groups || []) assert(guids.has(r.leader_guid) && guids.has(r.member_guid), 'Grupo com GUID ausente');
  for (const r of d.tables.creature_linking_template || []) assert(entries.has(r.entry) && entries.has(r.master_entry));
  const objects = d.tables.gameobject || [], objectTemplates = new Set((d.tables.gameobject_template || []).map(r => r.entry));
  for (const r of objects) assert.equal(r.map, 389);
  if (objects.length) for (const r of objects) assert(objectTemplates.has(r.id));
  for (const t of m.creature_types) {
    const entry = Number(t.external_ids[0].value);
    const reported = t.reported_totals.find(x => x.source_id === d.source_id);
    const total = creatures.filter(r => r.id === entry).length;
    assert.equal(reported.total, total || null, 'Contagem não reconciliada: ' + t.id + '/' + d.source_id);
  }
  rawSpawns += creatures.length;
  rawWaypoints += (d.tables.creature_movement || []).length;
  rawLinks += (d.tables.creature_linking || []).length + (d.tables.creature_groups || []).length;
}
function validateRawReferences(value) {
  if (!value || typeof value !== 'object') return;
  for (const [key, child] of Object.entries(value)) {
    if (key === 'record_key' || key === 'record_keys') for (const ref of Array.isArray(child) ? child : [child]) assert(recordKeys.has(ref), 'Tupla não resolvida: ' + ref);
    validateRawReferences(child);
  }
}
validateRawReferences(m);
const deep = fs.readFileSync(path.join(dir, 'APROFUNDAMENTO.md'), 'utf8');
for (const t of m.creature_types.filter(t => t.id !== 'T08')) {
  const entry = Number(t.external_ids[0].value);
  const totals = raw.datasets.map(d => d.tables.creature.filter(r => r.id === entry).length);
  assert(deep.includes(`| ${entry} / ${t.id} | ${totals.join(' | ')} |`), 'Tabela aprofundada divergente: ' + t.id);
}
const vmData = raw.datasets.find(d => d.source_id === 'F27').tables;
for (const spawn of vmData.creature.filter(r => r.movement_type === 2)) {
  const points = vmData.creature_movement.filter(r => r.id === spawn.guid).length;
  assert(deep.includes(`| ${spawn.guid} | ${spawn.id} | ${points} |`), 'Tabela de patrulha divergente: ' + spawn.guid);
}
const cmData = raw.datasets.find(d => d.source_id === 'F26').tables;
for (const b of m.bosses) {
  const entry = Number(b.external_ids[0].value);
  const a = cmData.creature.find(r => r.id === entry), v = vmData.creature.find(r => r.id === entry);
  assert.deepEqual([a.position_x, a.position_y, a.position_z], [v.position_x, v.position_y, v.position_z]);
  assert(deep.includes(`| ${b.id} | ${a.position_x} | ${a.position_y} | ${a.position_z} | ${a.guid} | ${v.guid} |`), 'Tabela de chefe divergente: ' + b.id);
}
const spatialKey = r => [r.id, r.position_x, r.position_y, r.position_z].join(':');
const cmCoords = new Set(cmData.creature.map(spatialKey));
const exactMatches = vmData.creature.filter(r => cmCoords.has(spatialKey(r))).length;
assert(deep.includes(`${exactMatches} posições coincidentes`), 'Pareamento espacial não reconciliado');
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
  let tableColumns = null;
  for (const line of text.split(/\r?\n/)) {
    if (!line.startsWith('|')) { tableColumns = null; continue; }
    const columns = (line.match(/(?<!\\)\|/g) || []).length - 1;
    if (tableColumns === null) tableColumns = columns;
    assert.equal(columns, tableColumns, f + ': colunas da tabela: ' + line);
  }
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
// Cobertura de perguntas discriminantes, sem encerrar lacunas por preenchimento.
const questions = fs.readFileSync(path.join(dir, 'QUESTOES-VERIFICAVEIS.md'), 'utf8');
const covered = new Set(m.investigations.flatMap(i => i.affected_ids));
for (const r of [...m.gaps, ...m.divergences]) assert(covered.has(r.id), 'Sem investigação: ' + r.id);
for (const i of m.investigations) {
  for (const k of ['question', 'investigation', 'result', 'permitted_conclusion', 'impact', 'next_action']) {
    assert(typeof i[k] === 'string' && i[k].length > 0, i.id + '.' + k);
    assert(questions.includes(i[k]), i.id + ': texto não reconciliado ' + k);
  }
  for (const k of ['favorable', 'contrary', 'hypotheses']) assert(i[k].length >= (k === 'hypotheses' ? 2 : 1), i.id + '.' + k);
  assert(questions.includes('## ' + i.id + ' —'), i.id + ': ausente do documento');
}
const plan = JSON.parse(fs.readFileSync(path.join(dir, 'planta-documental.json'), 'utf8'));
visit(plan, 'planta');
assert.equal(plan.plan_id, 'PL01');
assert.equal(plan.metric, false);
assert.equal(plan.scale, null);
assert.equal(plan.units, null);
assert.equal(plan.reference_certified, false);
assert.equal(plan.dataset_inset.dataset_id, 'RD02');
const svg = fs.readFileSync(path.join(dir, 'PLANTA-DOCUMENTAL.svg'), 'utf8').replace(/\r\n/g, '\n');
assert.equal(svg, require('./gerar-planta.cjs').generate(), 'SVG não corresponde ao gerador/dados');
const svgValues = attr => [...svg.matchAll(new RegExp('data-' + attr + '="([^"]+)"', 'g'))].map(x => x[1]);
assert.deepEqual(plan.areas.map(a => a.area_id).sort(), m.areas.map(a => a.id).sort());
assert.deepEqual(svgValues('area').sort(), m.areas.map(a => a.id).sort());
assert.deepEqual(plan.connections.map(c => c.connection_id).sort(), m.connections.map(c => c.id).sort());
assert.deepEqual(svgValues('connection').sort(), m.connections.map(c => c.id).sort());
for (const c of plan.connections) {
  const original = m.connections.find(x => x.id === c.connection_id);
  for (const k of ['from_id', 'to_id', 'direction']) assert.equal(c[k], original[k], c.connection_id + ':' + k);
}
for (const a of plan.areas) assert(a.form && a.height_relation && a.line_of_sight === 'desconhecida');
assert.deepEqual(svgValues('spawn').map(Number).sort((a,b) => a-b), vmData.creature.map(r => r.guid).sort((a,b) => a-b));
assert.deepEqual(svgValues('route').map(Number).sort((a,b) => a-b), [...new Set(vmData.creature_movement.map(r => r.id))].sort((a,b) => a-b));
for (const k of ['C', 'R', 'U']) assert(plan.legend[k]);
assert(!svg.includes('<image') && !svg.includes('<script') && !svg.includes('href='), 'SVG deve permanecer autônomo');
for (const f of m.plans[0].files) assert(fs.existsSync(path.join(dir, f)), 'Arquivo da planta ausente: ' + f);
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
  changed_files: changed.size, reconstruction_datasets: raw.datasets.length,
  raw_records: recordKeys.size, raw_spawn_rows: rawSpawns,
  raw_waypoints: rawWaypoints, raw_guid_links: rawLinks,
  exact_cm_vm_coordinate_matches: exactMatches,
  investigations: m.investigations.length, covered_gaps: m.gaps.filter(g => covered.has(g.id)).length,
  covered_divergences: m.divergences.filter(d => covered.has(d.id)).length,
  plan_areas: plan.areas.length, plan_connections: plan.connections.length,
  plan_dataset_spawns: svgValues('spawn').length, plan_dataset_routes: svgValues('route').length,
  full_historical_fidelity: 'NOT_PROVEN'}, null, 2));
