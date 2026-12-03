'use strict';
// Diagrama documental: coordenadas editoriais, nunca escala de jogo.
const fs = require('node:fs');
const path = require('node:path');
const dir = __dirname;
const plan = JSON.parse(fs.readFileSync(path.join(dir, 'planta-documental.json'), 'utf8'));
const manifest = JSON.parse(fs.readFileSync(path.join(dir, 'manifesto.json'), 'utf8'));
const raw = JSON.parse(fs.readFileSync(path.join(dir, 'reconstrucoes.json'), 'utf8'));
const data = raw.datasets.find(d => d.source_id === plan.dataset_inset.source_id).tables;
const esc = s => String(s).replaceAll('&', '&amp;').replaceAll('<', '&lt;').replaceAll('>', '&gt;').replaceAll('"', '&quot;');
function generate() {
  const out = [`<svg xmlns="http://www.w3.org/2000/svg" width="1800" height="1400" viewBox="0 0 1800 1400" role="img" aria-labelledby="title desc" data-plan="PL01">`,
    '<title id="title">Cavernas Ígneas — PL01, planta documental sem escala</title>',
    '<desc id="desc">Áreas e conexões macro em painel editorial. Lava e rocha aproximadas. Alturas relativas. Painel RD02 separado: posições e patrulhas configuradas, sem registro com a planta. Não é mapa técnico nem Vanilla 1.12 certificado.</desc>',
    '<defs><marker id="arrow" markerWidth="8" markerHeight="8" refX="7" refY="4" orient="auto"><path d="M0,0 L8,4 L0,8" fill="none" stroke="#576274"/></marker></defs>',
    '<style>text{font-family:Arial,sans-serif;fill:#17263c} .title{font-size:30px;font-weight:bold}.subtitle{font-size:18px}.label{font-size:18px;font-weight:bold;paint-order:stroke;stroke:#fff;stroke-width:5px;stroke-linejoin:round}.small{font-size:15px}.tiny{font-size:13px}.edge{stroke:#307fa5;stroke-width:3;fill:none;stroke-dasharray:9 6}.unknown{stroke:#677280;stroke-dasharray:4 7}.floor{fill:#dcecf4;stroke:#3981a4;stroke-width:2}.uarea{fill:#f2f3f5;stroke:#677280;stroke-width:2;stroke-dasharray:5 6}</style>',
    '<rect width="1800" height="1400" fill="#fff"/>',
    '<text class="title" x="40" y="48">Cavernas Ígneas · PL01</text>',
    '<text class="subtitle" x="40" y="80">Planta documental não métrica · referência 1.12 provisória · nenhum aceite implícito</text>',
    '<rect x="30" y="104" width="1045" height="970" rx="12" fill="#fafcfd" stroke="#b5c3d1"/>',
    '<text x="50" y="135" class="subtitle">R · organização macro confrontada com F01 p.3 / F42 (port de 2017)</text>',
    '<text x="50" y="160" class="small">Traçados editoriais; sem largura, escala, colisão ou LoS. Posição do conjunto não calibrada.</text>',
    '<g transform="translate(0 100) scale(1 .88)">',
    '<path d="M335 540 Q370 475 470 510 L565 550 620 630 575 740 440 790 320 725 300 630 Z" fill="#ffe3bb" stroke="#d29b4d" stroke-dasharray="7 5"/>',
    '<text x="305" y="780" class="small">R · lava aproximada</text>',
    '<path d="M610 340 Q620 250 530 225 Q435 210 415 280 Q400 350 455 330" class="floor"/>',
    '<path d="M470 625 L365 580 350 620 420 650 440 710 480 700 505 647 550 600 530 575 Z" class="floor"/>',
    '<path d="M410 855 Q350 800 340 865 Q320 935 410 945 L650 1000 700 940 650 910 620 795 590 800 585 875 Z" class="floor"/>'];
  const anchors = new Map(plan.areas.map(a => [a.area_id, a.anchor]));
  for (const a of plan.areas) {
    const [x,y] = a.anchor;
    const rx = a.area_id === 'A09' ? 40 : 46;
    out.push(`<g data-area="${a.area_id}"><title>${esc(a.label + ': ' + a.form + ' Altura: ' + a.height_relation)}</title><ellipse cx="${x}" cy="${y}" rx="${rx}" ry="32" class="${a.certainty === 'U' ? 'uarea' : 'floor'}"/></g>`);
  }
  for (const c of plan.connections) {
    const [x1,y1] = anchors.get(c.from_id), [x2,y2] = anchors.get(c.to_id);
    // Curvas de quedas e rotas alternativas só separam visualmente arestas.
    let dx = 0, dy = 0;
    if (c.connection_id === 'C15') dx = -70;
    if (c.connection_id === 'C17') dy = 85;
    if (c.connection_id === 'C10') dx = -60;
    const mx = (x1+x2)/2 + dx, my = (y1+y2)/2 + dy;
    const [labelX, labelY] = c.connection_id === 'C11' ? [350, 665] : [mx+6, my-5];
    out.push(`<g data-connection="${c.connection_id}"><title>${esc(c.connection_id + ' ' + c.from_id + ' / ' + c.to_id + ': ' + c.geometry + '; ' + c.note)}</title><path class="edge ${c.certainty === 'U' ? 'unknown' : ''}" d="M${x1} ${y1} Q${mx} ${my} ${x2} ${y2}"${c.direction === 'forward' ? ' marker-end="url(#arrow)"' : ''}/><text x="${labelX}" y="${labelY}" class="tiny">${c.connection_id}</text></g>`);
  }
  for (const a of plan.areas) {
    const [x,y] = a.anchor;
    out.push(`<text x="${x}" y="${y+5}" text-anchor="middle" class="label">${a.area_id}</text>`);
  }
  out.push('</g>',
    '<text x="55" y="340" class="small">U · reunião A07/A08</text>',
    '<text x="55" y="362" class="small">antes da lava ou em A09?</text>',
    '<path d="M280 353 L445 470" stroke="#677280" stroke-dasharray="4 6" fill="none"/>',
    '<text x="55" y="980" class="small">Camadas relacionais: A11 piso / A12 rampa / A13 saliência</text>',
    '<text x="55" y="1005" class="small">C15/C17: queda/salto relatado, sem altura ou aterrissagem validada.</text>',
    '<text x="55" y="1030" class="small">U · A14 sem registro espacial; colocação apenas editorial.</text>',
    '<text x="55" y="205" class="small" fill="#247a59">C · F41 0:53 e 2:54: rocha junto à lava, sem posição registrada aqui.</text>',
    '<rect x="1095" y="104" width="675" height="970" rx="12" fill="#fbfcff" stroke="#b5c3d1"/>',
    '<text x="1115" y="135" class="subtitle">R · RD02 / F27 — referencial próprio</text>',
    '<text x="1115" y="161" class="small">136 posições; 147 waypoints; 9 trajetos configurados.</text>',
    '<text x="1115" y="184" class="small">Sem sobreposição nem registro com a planta à esquerda.</text>');
  const creatures = data.creature;
  const points = [...creatures, ...data.creature_movement];
  const xs = points.map(r => -r.position_y), ys = points.map(r => -r.position_x);
  const xmin = Math.min(...xs), xmax = Math.max(...xs), ymin = Math.min(...ys), ymax = Math.max(...ys);
  const scale = Math.min(570/(xmax-xmin), 630/(ymax-ymin));
  const xy = r => [1135+(-r.position_y-xmin)*scale, 225+(-r.position_x-ymin)*scale];
  const colors = ['#7c3fa0','#217f72','#b34a40','#a56b0a','#3655a3','#5d8130','#923c70','#267d9a','#655542'];
  const routes = [...new Set(data.creature_movement.map(r => r.id))];
  routes.forEach((guid, i) => {
    const rows = data.creature_movement.filter(r => r.id === guid).sort((a,b) => a.point-b.point);
    out.push(`<polyline data-route="${guid}" points="${rows.map(r => xy(r).join(',')).join(' ')}" stroke="${colors[i]}" stroke-width="1.8" fill="none"><title>RD02 creature_movement GUID ${guid}; ${rows.length} pontos, ordem configurada; não observada</title></polyline>`);
  });
  for (const r of creatures) {
    const [x,y] = xy(r);
    out.push(`<circle data-spawn="${r.guid}" cx="${x.toFixed(2)}" cy="${y.toFixed(2)}" r="3.4" fill="#718499" stroke="#fff" stroke-width=".5"><title>${esc(r._record_key)}; entry ${r.id}; Z ${r.position_z}</title></circle>`);
  }
  for (const b of manifest.bosses) {
    const r = creatures.find(r => r.id === Number(b.external_ids[0].value));
    const [x,y] = xy(r);
    out.push(`<circle cx="${x}" cy="${y}" r="7" fill="#b33741"/><text x="${x+10}" y="${y-8}" class="label">${b.id}</text>`);
  }
  out.push('<text x="1115" y="900" class="small">Pontos = posição configurada. Linhas = sequência de waypoint.</text>',
    '<text x="1115" y="925" class="small">Não são piso, patrulha observada, vínculo de aggro ou leash.</text>',
    '<text x="1115" y="950" class="small">Projeção: tela X = −Y; tela Y = −X; ajuste uniforme do painel.</text>');
  manifest.bosses.forEach((b,i) => {
    const r = creatures.find(r => r.id === Number(b.external_ids[0].value));
    out.push(`<text x="1115" y="${980+i*21}" class="tiny">${b.id} ${esc(b.name)} · Z cru RD02: ${r.position_z}</text>`);
  });
  out.push('<text x="40" y="1110" class="subtitle">Legenda de certeza (não equivale a autenticação do patch)</text>',
    '<text x="40" y="1138" class="small">C · confirmado no registro citado | R · reconstruído/esquematizado | U · desconhecido / posição editorial</text>',
    '<text x="40" y="1165" class="small">Azul = superfície candidata aproximada; laranja = lava aproximada; tracejado = ligação macro ou limite incerto.</text>');
  plan.areas.forEach((a,i) => {
    const col = Math.floor(i/5), row = i%5;
    out.push(`<text x="${40+col*575}" y="${1205+row*26}" class="small">${a.area_id} · ${esc(a.label)}</text>`);
  });
  out.push('<text x="40" y="1365" class="small">PL01 · fontes, hipóteses e decisões: QUESTOES-VERIFICAVEIS.md / PLANTA-E-MAPA-TECNICO.md · Sem mapa técnico ou implementação</text>', '</svg>');
  return out.join('\n') + '\n';
}
module.exports = {generate};
if (require.main === module) {
  const result = generate();
  if (process.argv.includes('--check')) {
    require('node:assert/strict').equal(fs.readFileSync(path.join(dir, 'PLANTA-DOCUMENTAL.svg'), 'utf8').replace(/\r\n/g, '\n'), result, 'SVG desatualizado');
    console.log('PL01: geração reprodutível PASS');
  } else {
    fs.writeFileSync(path.join(dir, 'PLANTA-DOCUMENTAL.svg'), result);
    console.log('PL01: SVG regenerado');
  }
}
