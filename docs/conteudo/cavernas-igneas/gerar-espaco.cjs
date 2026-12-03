'use strict';
// Dados e desenho documentais. Não gera malha, colisão ou conteúdo de runtime.
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const assert = require('node:assert/strict');
const dir = __dirname;
const spec = JSON.parse(fs.readFileSync(path.join(dir, 'espaco-descritivo.json'), 'utf8'));
const m = JSON.parse(fs.readFileSync(path.join(dir, 'manifesto.json'), 'utf8'));
const rawBuffer = fs.readFileSync(path.join(dir, 'reconstrucoes.json'));
const raw = JSON.parse(rawBuffer).datasets.find(d => d.source_id === 'F27').tables;
const esc = x => String(x).replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;').replaceAll('"','&quot;');
const bossRow = id => raw.creature.find(r => r.id === Number(m.bosses.find(b => b.id === id).external_ids[0].value));
const projection = r => [-r.position_y, -r.position_x];
function derive() {
  assert.equal(crypto.createHash('sha256').update(rawBuffer.toString('utf8').replace(/\r\n/g,'\n')).digest('hex'), spec.raw_data_sha256, 'Dados crus alterados');
  const [c0,c1] = spec.registration_trial.fit_controls;
  const [u0,v0] = projection(bossRow(c0.boss_id)), [u1,v1] = projection(bossRow(c1.boss_id));
  const [q0x,q0y] = c0.atlas_pixel, [q1x,q1y] = c1.atlas_pixel;
  const du=u1-u0, dv=v1-v0, dx=q1x-q0x, dy=q1y-q0y, norm=du*du+dv*dv;
  const a=(dx*du+dy*dv)/norm, b=(dy*du-dx*dv)/norm;
  const tx=q0x-a*u0+b*v0, ty=q0y-b*u0-a*v0;
  const trial = r => { const [u,v]=projection(r); return [a*u-b*v+tx,b*u+a*v+ty]; };
  const coords = r => ({x:r.position_x,y:r.position_y,z:r.position_z,orientation:r.orientation});
  const all = [...raw.creature,...raw.creature_movement].map(projection);
  const umin=Math.min(...all.map(x=>x[0])), umax=Math.max(...all.map(x=>x[0]));
  const vmin=Math.min(...all.map(x=>x[1])), vmax=Math.max(...all.map(x=>x[1]));
  const s=Math.min(520/(umax-umin),650/(vmax-vmin));
  const transform={name:'TR01',u:'-Y',v:'-X',z:'preservado; não projetado como piso',scale:s,translate_x:835-s*umin,translate_y:245-s*vmin,formula:'tela_x = scale*(-Y)+translate_x; tela_y = scale*(-X)+translate_y',scope:'Somente painel RD02; nenhuma escala de mundo/metros/casas nem registro com F42.'};
  const held = spec.registration_trial.held_out, heldRow=bossRow(held.boss_id), heldQ=trial(heldRow);
  const residual=heldQ.map((x,i)=>x-held.atlas_pixel[i]);
  return {
    schema_version:'0.1.0',dataset_id:'RD02',source_id:'F27',decision_id:'DS02',raw_data_sha256:spec.raw_data_sha256,
    original_coordinates_modified:false,surface_assignments_accepted:0,
    cartographic_render_transform:{name:'TC01',origin:'F42 pixel (0,0)',formula:'tela_x = 50 + 1.35*u; tela_y = 210 + 1.35*v',scale:1.35,rotation_degrees:0,world_registration:false},
    render_transform:transform,
    registration_trial:{...spec.registration_trial,parameters:{a,b,tx,ty},fit_scale_pixels_per_dump_unit:Math.hypot(a,b),fit_rotation_degrees:Math.atan2(b,a)*180/Math.PI,held_out_result:{boss_id:held.boss_id,observed_atlas_pixel:held.atlas_pixel,predicted_atlas_pixel:heldQ,residual_pixel:residual,residual_length_pixel:Math.hypot(...residual)},excluded_boss_projection:{boss_id:'B01',predicted_atlas_pixel:trial(bossRow('B01')),warning:'Não comparar como resíduo contra marcador 1, que não é controle de B01.'}},
    spawns:raw.creature.map(r=>{
      const boss=m.bosses.find(b=>Number(b.external_ids[0].value)===r.id);
      return {raw_record_key:r._record_key,raw_guid:r.guid,entry:r.id,original:coords(r),patch_range:[r.patch_min,r.patch_max],configured_movement_type:r.movement_type,projection:projection(r),trial_atlas_pixel:trial(r),trial_adopted:false,semantic_area_id:boss?.area_id ?? null,boss_id:boss?.id ?? null,surface_id:null,layer:null,assignment_reason:boss?'Área semântica do manifesto; não atribui superfície física.':'Sem registro geométrico validado; não atribuir por proximidade.'};
    }),
    routes:[...new Set(raw.creature_movement.map(r=>r.id))].map(guid=>{
      const rows=raw.creature_movement.filter(r=>r.id===guid).sort((x,y)=>x.point-y.point);
      return {raw_guid:guid,spawn_record_key:raw.creature.find(r=>r.guid===guid)._record_key,point_count:rows.length,z_min:Math.min(...rows.map(r=>r.position_z)),z_max:Math.max(...rows.map(r=>r.position_z)),interpretation:'Sequência configurada adotada; não caminho observado, superfície, largura, LoS, aggro ou retorno.',layer:null,points:rows.map(r=>({raw_record_key:r._record_key,point:r.point,original:coords(r),waittime:r.waittime,projection:projection(r),surface_id:null,layer:null}))};
    })
  };
}
function svg(d) {
  const o=[`<svg xmlns="http://www.w3.org/2000/svg" width="2100" height="2100" viewBox="0 0 2100 2100" data-plan="PL02" role="img" aria-labelledby="title desc">`,
    '<title id="title">PL02 — Cavernas Ígneas, especificação espacial descritiva</title>',
    '<desc id="desc">Contornos aproximados do Atlas posterior, coordenadas e patrulhas RD02 adotadas em referencial separado, e níveis finais separados. Nenhuma parede, largura ou colisão é derivada das criaturas. Vanilla 1.12 é referência aprovada, mas geometria não certificada. Sem escala de casas.</desc>',
    '<defs><pattern id="lava" width="9" height="9" patternUnits="userSpaceOnUse"><rect width="9" height="9" fill="#ffe6bb"/><path d="M0 9 L9 0" stroke="#d18b28" stroke-width="1"/></pattern></defs>',
    '<style>text{font-family:Arial,sans-serif;fill:#172b43}.title{font-size:32px;font-weight:bold}.sub{font-size:21px;font-weight:bold}.body{font-size:17px}.small{font-size:15px}.tiny{font-size:13px}.label{font-size:13px;font-weight:bold;paint-order:stroke;stroke:white;stroke-width:3px}.frame{fill:#fbfcfe;stroke:#bac8d5;stroke-width:1.5}.unknown{stroke:#697a8a;stroke-dasharray:5 5;fill:none}</style>',
    '<rect width="2100" height="2100" fill="white"/>',
    '<text x="35" y="50" class="title">Cavernas Ígneas · PL02 · especificação espacial descritiva</text>',
    '<text x="35" y="84" class="body">DS01: referência Vanilla 1.12 aprovada · DS02: RD02 adotado para posições/patrulhas · geometria sem certificação histórica</text>',
    '<text x="35" y="114" class="body">Sem unidades de mundo, casas, dimensões inventadas ou colisão. Coordenadas originais preservadas; nenhum spawn ajustado ao desenho.</text>',
    '<rect x="30" y="145" width="750" height="980" rx="12" class="frame"/>',
    '<rect x="800" y="145" width="620" height="980" rx="12" class="frame"/>',
    '<rect x="1440" y="145" width="630" height="980" rx="12" class="frame"/>',
    '<text x="50" y="180" class="sub">R · contornos relativos F42</text>',
    '<text x="50" y="206" class="small">Port 2017; pixels de fonte, não piso/cotas certificados.</text>',
    '<g transform="translate(50 210) scale(1.35)">'];
  for(const f of spec.features) {
    if(!f.geometry)continue;
    const g=f.geometry, pts=g.points.map(x=>x.join(',')).join(' ');
    const lava=f.geometry_role==='perigo_lava_candidato', band=['faixa_rochosa','plataforma'].includes(f.geometry_role);
    const fill=g.type==='polyline'?'none':lava?'url(#lava)':band?'#cce6e3':f.id==='SF22'?'#f3e0d0':'#e5edf5';
    o.push(`<${g.type==='polygon'?'polygon':'polyline'} data-feature="${f.id}" points="${pts}" fill="${fill}" stroke="${lava?'#bf852e':band?'#267f79':'#7390aa'}" stroke-width="${g.type==='polyline'?3:1.2}"${g.type==='polyline'?' stroke-dasharray="5 4"':''}><title>${esc(f.id+' '+f.name+'; '+f.geometry_role+'; '+f.evidence.map(e=>e.source_id+': '+e.locator).join('; '))}</title></${g.type==='polygon'?'polygon':'polyline'}>`);
  }
  const labels=[['SF01',451,57],['SF02',443,129],['SF03',449,269],['SF04',277,143],['SF05',339,149],['SF06',302,227],['SF07',95,353],['SF08',210,267],['SF09',261,325],['SF10',204,300],['SF11',165,255],['SF12',234,277],['SF13',164,324],['SF14',234,345],['SF15',78,396],['SF16',127,436]];
  for(const [label,x,y] of labels)o.push(`<text x="${x}" y="${y}" class="label">${label}</text>`);
  for(const [label,x,y] of [['B02?',212,296],['B03?',158,434],['B04?',224,456]])o.push(`<circle cx="${x}" cy="${y}" r="4" fill="#a53a4a"/><text x="${x+7}" y="${y+14}" class="label">${label}</text>`);
  o.push('</g>',
    '<text x="50" y="940" class="body">SF16 é envelope de níveis sobrepostos: NÃO um piso único.</text>',
    '<text x="50" y="970" class="small">SF15: início oeste do acesso (F01 p.3, marcador 3).</text>',
    '<text x="50" y="996" class="small">Continuidade elevada completa até Bazzalan: desconhecida.</text>',
    '<text x="50" y="1022" class="small">SF17 saliência / SF18 ressalto: sem contorno ou XY levantado.</text>',
    '<text x="50" y="1048" class="small">SF19–22: relevos/fenda internos; não são paredes verificadas.</text>',
    '<text x="50" y="1074" class="small">Marcador 1 de Maur/Oggleflint não é controle individual B01.</text>',
    '<text x="820" y="180" class="sub">A · RD02 / F27 — posições e patrulhas</text>',
    '<text x="820" y="206" class="small">136 spawns / 147 waypoints / 9 sequências configuradas.</text>');
  const t=d.render_transform, xy=r=>[t.scale*r.projection[0]+t.translate_x,t.scale*r.projection[1]+t.translate_y];
  const colors=['#7c3fa0','#217f72','#b34a40','#a56b0a','#3655a3','#5d8130','#923c70','#267d9a','#655542'];
  for(const [i,r] of d.routes.entries())o.push(`<polyline data-route="${r.raw_guid}" points="${r.points.map(p=>xy(p).join(',')).join(' ')}" fill="none" stroke="${colors[i]}" stroke-width="2"><title>GUID ${r.raw_guid}: ${r.point_count} pontos; Z ${r.z_min} a ${r.z_max}; sem camada atribuída</title></polyline>`);
  for(const r of d.spawns){const [x,y]=xy(r);o.push(`<circle data-spawn="${r.raw_guid}" cx="${x}" cy="${y}" r="3.4" fill="#617e9b"><title>${esc(r.raw_record_key)}; XYZ originais ${r.original.x},${r.original.y},${r.original.z}; superfície desconhecida</title></circle>`);if(r.boss_id)o.push(`<circle cx="${x}" cy="${y}" r="7" fill="#a53a4a"/><text x="${x+9}" y="${y-8}" class="small">${r.boss_id}</text>`);}
  const trial=d.registration_trial;
  o.push('<text x="820" y="940" class="small">TR01: u=−Y; v=−X; Z preservado separadamente.</text>',
    '<text x="820" y="966" class="small">Sem registro geométrico adotado com o painel F42.</text>',
    '<text x="820" y="1004" class="body">TR02 · ensaio de registro NÃO adotado</text>',
    '<text x="820" y="1031" class="small">Ajuste B02/B03; B04 fora da amostra.</text>',
    `<text x="820" y="1057" class="small">Resíduo B04: ${trial.held_out_result.residual_length_pixel.toFixed(2)} pixels F42; não unidade de mundo.</text>`,
    '<text x="820" y="1083" class="small">Não calibra paredes, largura, colisão ou alturas.</text>',
    '<text x="1460" y="180" class="sub">U/R · níveis finais separados</text>',
    '<text x="1460" y="206" class="small">Mesmo envelope repetido só como contexto, sem piso criado.</text>');
  const chamber=spec.features.find(f=>f.id==='SF16').geometry.points;
  for(const [i,layer] of [['HL03','A11 · piso final inferior relativo'],['HL04','A12 · acesso/rampa incompleto'],['HL05','A13 · saliência superior relativa']].entries()) {
    const y=230+i*210;
    o.push(`<g data-layer="${layer[0]}"><rect x="1460" y="${y}" width="585" height="195" rx="8" fill="#fff" stroke="#d3dde5"/><text x="1475" y="${y+28}" class="body">${layer[0]} · ${layer[1]}</text><polygon points="${chamber.map(([u,v])=>[1490+(u-75)*1.15,y+55+(v-376)*.9].join(',')).join(' ')}" class="unknown"/><text x="1720" y="${y+73}" class="small">Contorno de superfície: U</text><text x="1720" y="${y+100}" class="small">Cota de terreno: null</text><text x="1720" y="${y+127}" class="small">Colisão / LoS: null</text></g>`);
    const boss=i===0?'B03':i===2?'B04':null;
    if(boss){const b=d.spawns.find(r=>r.boss_id===boss);o.push(`<text x="1480" y="${y+179}" class="tiny">${boss} Z configurado: ${b.original.z} (não cota de piso)</text>`);}
  }
  o.push('<text x="1460" y="900" class="body">C13: A09 ↔ acesso HL04 (início oeste candidato)</text>',
    '<text x="1460" y="928" class="body">C14: HL04 ↔ HL05 (trajeto completo desconhecido)</text>',
    '<text x="1460" y="956" class="body">C17: HL05 → HL03 (queda sem aterrissagem validada)</text>',
    '<text x="1460" y="1000" class="small">ΔZ B04−B03 = 29.62284 no dado configurado.</text>',
    '<text x="1460" y="1026" class="small">Não é medida da altura da saliência ou salto permitido.</text>',
    '<text x="1460" y="1065" class="small">A08: via elevada relatada; camada física não atribuída.</text>',
    '<text x="35" y="1170" class="sub">Legenda: H evidência histórica | A reconstrução adotada | R reconstrução cartográfica | U desconhecido | P proposta</text>',
    '<text x="35" y="1200" class="body">H: F01 sem patch certificado; vídeos 2006 sem registro completo. A: somente posições/patrulhas RD02. R: F42 posterior.</text>',
    '<text x="35" y="1230" class="body">Verde claro = rocha/plataforma candidata; azul = envelope projetado; hachura laranja = lava candidata, sem dano/colisão certificados.</text>');
  for(const [i,r] of spec.regions.entries()){
    const x=35+(i%2)*1030, y=1260+Math.floor(i/2)*115;
    o.push(`<g data-region="${r.id}"><rect x="${x}" y="${y}" width="1005" height="99" rx="6" class="frame"/><text x="${x+14}" y="${y+28}" class="body">${r.id} · ${esc(r.name)}</text><text x="${x+14}" y="${y+55}" class="small">${r.area_ids.join(' / ')} · ${esc(r.feature_ids.join(', ')||'contorno não levantado')}</text><text x="${x+14}" y="${y+80}" class="small">${esc(r.id==='RG06'?'Forma relativa mais bem documentada; sem prontidão métrica/colisão.':r.id==='RG08'?'Separar acesso e saliência; rampa completa ainda desconhecida.':r.id==='RG07'?'Nível inferior relativo documentado; limite do piso não levantado.':'Documentação parcial; detalhes e evidências no JSON e especificação.')}</text>${r.area_ids.map(id=>`<metadata data-area="${id}"/>`).join('')}</g>`);
  }
  o.push('<text x="35" y="1770" class="sub">Conexões preservadas (macro; não representam corredores medidos)</text>');
  spec.connections.forEach((c,i)=>{const x=35+(i%3)*690,y=1810+Math.floor(i/3)*34;o.push(`<g data-connection="${c.connection_id}"><text x="${x}" y="${y}" class="small">${c.connection_id} ${c.from_id}${c.direction==='forward'?' → ':' ↔ '}${c.to_id} · ${['C13','C14','C15','C17'].includes(c.connection_id)?'níveis/queda a validar':'geometria parcial ou desconhecida'}</text></g>`);});
  o.push('<text x="35" y="2040" class="body">P · AD05/AD06/AD07 não aprovadas. Sem cena Unity, casas ou implementação. Aceite espacial pendente; E5 não concluído.</text>',
    '<text x="35" y="2070" class="small">Proveniência, transformações, perfis Z e limites: ESPECIFICACAO-ESPACIAL.md / espaco-descritivo.json / vinculos-espaciais-rd02.json</text>','</svg>');
  return o.join('\n')+'\n';
}
function document(d) {
  const out=['# Especificação espacial descritiva — PL02','',
    '[Planta anotada](PLANTA-ESPACIAL.svg) · [Prévia](PLANTA-ESPACIAL.png) · [Contornos/regiões/camadas](espaco-descritivo.json) · [Vínculos e transformações RD02](vinculos-espaciais-rd02.json) · [Decisões](DECISOES.md)','',
    'DS01 aprova a referência Vanilla 1.12. DS02 encerra a seleção: RD02 é base de posições/patrulhas, com RD01/RD03 auxiliares. Não há nova seleção pendente. Este documento descreve geometria sem aprová-la como base de jogo nem certificá-la como 1.12. Nenhum dado depende de runtime, Unity ou escala em casas.','',
    '## Canais de evidência e certeza','',
    '- **H — evidência histórica:** F01 é guia de época sem patch certificado; F39–F47 têm amostras publicadas em 2006, sem registro geométrico completo. Não contêm malha autenticada de 1.12.','- **A — reconstrução adotada:** somente posições/patrulhas RD02/F27, com coordenadas, orientação, ordem e esperas preservadas. Não adota aggro, timers, IA ou geometria.','- **R — reconstrução cartográfica:** contornos simplificados em pixels F42 (port 2017). Fonte visual identificada, sem unidade de mundo. F50 é observação Classic publicada em 2023, em canal posterior explícito.','- **U — desconhecido:** superfície/colisão/LoS, vértices ocultos, cotas, passagens sobrepostas e registro não demonstrados. `null` não significa vazio ou ausência.','- **P — adaptação proposta:** AD05–AD07; nenhuma aprovada/aplicada.','',
    '## Contornos, superfícies e perigos','',
    'SF01–SF22 são descrições rastreáveis. Os vértices foram anotados manualmente na imagem F42 de 512×512 e arredondados; não são malha do cliente. O contorno delimita uma forma visível aproximada, não uma parede física. Pixel não representa largura de corredor nem distância de movimento. Não se supõe que o vazio ao redor seja sólido, lava ou vazio transitável. SF19–SF21 conservam faixas de relevo aparentes do cânion; SF22 registra uma fenda/brilho sem classificar seu piso. Não se convertem em paredes, passagens ou lava por conveniência.','',
    '| ID | Elemento | Áreas semânticas | Papel / camada | Evidência |','| --- | --- | --- | --- | --- |'];
  for(const f of spec.features)out.push(`| ${f.id} | ${f.name} | ${f.area_ids.join(', ')} | ${f.geometry_role} / ${f.layer} | ${f.evidence.map(e=>e.source_id+': '+e.locator).join('; ')} |`);
  out.push('','SF07 é o envelope de um setor que inclui rocha e lava. SF08/SF09/SF10 são faixas/plataforma candidatas; SF11–SF14 representam apenas manchas de lava exemplificadas. Não é inventário completo de bordas perigosas. F50 4:17 permite observar personagens sobre rocha entre lava e um ressalto ao fundo; não calibra seus vértices no Atlas. SF18 não recebe posição, colisão ou LoS por essa observação. Outros brilhos laranja em F42 podem incluir paredes: não foram automaticamente classificados como piso de lava.','',
    '## Alturas e ligações entre níveis','',
    'HL00 é contexto/projeção de nível desconhecido. HL02 descreve pontes/plataforma sem cota. HL03 é piso final inferior relativo, HL04 acesso/rampa e HL05 saliência superior. São relações descritivas, não fatias arbitrárias de Z. SF16 é o envelope projetado de uma câmara com sobreposição; não pode ser preenchido como um único piso caminhável. PL02 repete esse envelope nos cartões de nível apenas como contexto; o contorno de cada superfície continua desconhecido.','',
    'A12 começa no acesso oeste do setor A09, segundo F01 p.3 marcador 3. F42 permite descrever um trecho periférico em SF15; não autoriza fechar a rampa inteira por uma linha reta até Bazzalan. Essa restrição corrige a impressão possível do preenchimento de PL01, que era esquema de grafo. A11/A13 não são unidos por um piso plano. C13/C14 conservam relações macro; C17/C15 não ganham aterrissagem ou altura. Não existe nova passagem criada para ligar pontos RD02.','',
    '| Conexão | Origem / destino | Situação física | Relação de altura |','| --- | --- | --- | --- |');
  for(const c of spec.connections)out.push(`| ${c.connection_id} | ${c.from_id} ${c.direction==='forward'?'→':'↔'} ${c.to_id} | ${c.status} | ${c.layer_transition} |`);
  out.push('','## Referenciais, orientação, origem e escala','',
    'F42 mantém origem no canto superior esquerdo, u para direita e v para baixo. TC01 usa `tela_x=50+1.35*u; tela_y=210+1.35*v`, sem rotação; o fator é somente ampliação gráfica. Não há conversão para coordenadas do mundo. RD02 mantém X/Y/Z/orientation e faixas de patch em seu referencial original. TR01 projeta `u=-Y; v=-X`; essa troca com inversões não transforma orientation em outro heading nem altera os valores originais. Z permanece separado.','',
    `TR01 para o painel: escala gráfica uniforme ${d.render_transform.scale}; translação (${d.render_transform.translate_x}, ${d.render_transform.translate_y}). A escala é calculada dos limites das posições/waypoints apenas para enquadrá-los na página. Não é escala da caverna e não prova chão/parede. Nenhum spawn é movido, eliminado ou encaixado em polígono.`, '',
    '## Ensaio TR02 e relação com RD02','',
    'Pergunta IV13: uma similaridade entre o desenho e os pontos é suficiente? Ajuste com B02→marcador 2 e B03→marcador 3 de F42; B04→marcador 4 é teste fora do ajuste. Centros dos números foram escolhidos editorialmente em pixels, não levantados como posições exatas. B01 foi excluído: marcador 1 agrega Maur/Oggleflint e não pode ser controle individual.','',
    `Modelo em u=-Y/v=-X: qx=a*u−b*v+tx; qy=b*u+a*v+ty. Parâmetros: a=${d.registration_trial.parameters.a}; b=${d.registration_trial.parameters.b}; tx=${d.registration_trial.parameters.tx}; ty=${d.registration_trial.parameters.ty}. Rotação do ensaio ${d.registration_trial.fit_rotation_degrees} graus; escala ${d.registration_trial.fit_scale_pixels_per_dump_unit} pixels por unidade do dump. **Ensaio não adotado** como registro de geometria.`, '',
    `B04 previsto em (${d.registration_trial.held_out_result.predicted_atlas_pixel.join(', ')}), centro editorial consultado (${d.registration_trial.held_out_result.observed_atlas_pixel.join(', ')}), resíduo (${d.registration_trial.held_out_result.residual_pixel.join(', ')}) e módulo ${d.registration_trial.held_out_result.residual_length_pixel} pixels. Não há tolerância de aceitação escolhida. Esse erro não é distância no mundo, e concordância aproximada de um terceiro chefe não valida bordas ou camadas.`, '',
    `B01 teria projeção de ensaio (${d.registration_trial.excluded_boss_projection.predicted_atlas_pixel.join(', ')}); isso não o coloca no marcador 1 nem certifica a bolsa oeste como seu piso. A hipótese regional é explícita em RG04/D15. Para todas as 136 linhas e todos os waypoints, surface_id e layer continuam null. Áreas semânticas dos chefes são as do manifesto anterior; atribuição semântica não é pertencimento físico a um polígono.`, '',
    'A relação geometria/população é portanto rastreável como hipótese e lacuna: fonte/área de chefe, controles candidatos e teste de registro estão identificados; demais criaturas não recebem sala por proximidade. Trajetos configurados adotados são mantidos inteiros mesmo onde saem do envelope cartográfico. Nenhuma parte é recortada para fazê-los caber.','',
    '## Perfis verticais das patrulhas adotadas','',
    '| GUID RD02 | Pontos | Z mínimo | Z máximo | Atribuição física |','| --- | --- | --- | --- | --- |');
  for(const r of d.routes)out.push(`| ${r.raw_guid} | ${r.point_count} | ${r.z_min} | ${r.z_max} | Sem superfície/camada atribuída; ordem e XYZ preservados |`);
  out.push('','As amplitudes Z distinguem os dados 3D de uma linha achatada: cada ponto tem XYZ original no arquivo de vínculos. Não se inferem rampas, degraus ou elevadores entre dois pontos. Segmento é ordem configurada; a trajetória física entre pontos, o fechamento do ciclo, navegação, LoS, aggro e retorno não foram observados por isso. A diferença Z B04−B03 (29.62284 no dump) não é altura medida entre dois pisos nem alcance de salto.','',
    '## Prontidão por região','');
  for(const r of spec.regions){out.push(`### ${r.id} — ${r.name} (${r.area_ids.join(', ')})`,'',`**Forma:** ${r.relative_shape}`,'',`**Níveis:** ${r.height_description}`,'',`**Certeza/evidência:** ${r.historical_evidence} Contornos ${r.feature_ids.join(', ')||'não levantados'} em F42; registro e versão por feature no JSON.`,'',`**RD02 adotado:** ${r.adopted_reconstruction}`,'',`**Limites:** ${r.limitations}`,'',`**Prontidão:** ${r.descriptive_readiness} Conversão técnica integral: **não pronta**.`,'');}
  out.push('A09/A10 possuem melhor cobertura de forma relativa e interface rocha/lava para futura especificação. A11/A13 possuem a relação entre níveis como requisito preservado. A01/A02 oferecem sequência e contorno macro. As outras regiões permanecem mais incertas. Nenhuma dessas avaliações certifica metragem, largura útil ou colisão; o próximo trabalho técnico deverá preservar os nulls até medi-los ou registrar uma adaptação aprovada.','',
    '## Propostas específicas onde falta geometria','',
    '| ID | Proposta não aprovada | Impacto na fidelidade | Alternativa |','| --- | --- | --- | --- |');
  for(const a of m.adaptations.filter(a=>['AD05','AD06','AD07'].includes(a.id)))out.push(`| ${a.id} | ${a.proposal} | ${a.impact} | Manter pendente e levantar evidência geométrica discriminante. |`);
  out.push('','Essas são as decisões ainda pertinentes caso a futura conversão avance antes da prova geométrica. Patch e seleção RD02 não voltam à pauta. Aceitar a documentação PL02 não aprova automaticamente AD05–AD07, dimensões ou colisões.','',
    '## Investigação e limites desta rodada','',
    'F42 foi revisitado com hipótese nova: contornos por região, separação de níveis e teste de registro, conferindo o mesmo SHA256 do BLP já catalogado. F01 p.3 foi confrontado especificamente para localizar o início da rampa. F49 fornece pista metodológica posterior; não foi obtida malha 1.12 autenticada. F50 foi inspecionado em quadros 3:39/4:17/4:53/5:13, sem transformar edição de vídeo em travessia contínua. Guias atuais de Forever/Retail encontrados na busca não foram usados como prova da geometria Vanilla.','',
    'Próximo teste discriminante: cliente 1.12 identificado com WDT/WMO e transformações de colocação, ou percurso visual contínuo com marcos verificáveis e observação dos níveis. Registros de criaturas/waypoints sozinhos não resolvem o teste. Não há bloqueio novo que exija reabrir a seleção de base.','',
    '## Reprodução documental','',
    '`node docs/conteudo/cavernas-igneas/gerar-espaco.cjs` regenera SVG, vínculos RD02 e este documento a partir de espaco-descritivo.json, manifesto e dados crus. `--check` apenas compara os artefatos. A prévia PNG é renderização do SVG inspecionada, sem informação geométrica adicional. Sem runtime, rede, Unity ou testes E0/E1. Aceite espacial pendente; E5 não concluído.');
  return out.join('\n')+'\n';
}
function artifacts(){const d=derive();return {'vinculos-espaciais-rd02.json':JSON.stringify(d,null,2)+'\n','PLANTA-ESPACIAL.svg':svg(d),'ESPECIFICACAO-ESPACIAL.md':document(d)};}
module.exports={derive,artifacts};
if(require.main===module){for(const [file,body] of Object.entries(artifacts())){if(process.argv.includes('--check'))assert.equal(fs.readFileSync(path.join(dir,file),'utf8').replace(/\r\n/g,'\n'),body,file+': desatualizado');else fs.writeFileSync(path.join(dir,file),body);}console.log('PL02: '+(process.argv.includes('--check')?'consistência PASS':'artefatos regenerados'));}
