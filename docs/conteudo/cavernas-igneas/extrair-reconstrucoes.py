"""Extrai somente a região 389 de snapshots identificados; não executa SQL.

Uso: python extrair-reconstrucoes.py cmangos.sql.gz mangos.sqlite saida.json [3867.sql]
Biblioteca padrão. SQLite aberto em mode=ro. O gzip é lido como texto.
Saída auxiliar, não esquema executável nem prova de Vanilla.
"""
import collections
import csv
import gzip
import hashlib
import json
import pathlib
import re
import sqlite3
import sys

ENTRIES = {8996, 11318, 11319, 11320, 11321, 11322, 11323, 11324,
           11517, 11518, 11519, 11520, 11834}
CM_HASH = '4f92db520868ab4e566726f68b5b2e380ae781209beaf22237b4f7f04600d0c0'
VM_HASH = '13ede6d49d5ce2e9731c153ff5148b8d780f89e8c5103d9bf72394b8b8e5c98f'
TUPLE = re.compile(r"\((?:[^'()]|'(?:\\.|[^'\\])*')*\)")


def digest(p):
    h = hashlib.sha256()
    with open(p, 'rb') as f:
        for block in iter(lambda: f.read(1024 * 1024), b''):
            h.update(block)
    return h.hexdigest()


def scalar(s):
    if s == 'NULL':
        return None
    try:
        return int(s)
    except ValueError:
        try:
            return float(s)
        except ValueError:
            return s


def cm_extract(p):
    assert digest(p) == CM_HASH, 'Snapshot CMaNGOS diferente do documentado'
    tables = {x: [] for x in ['creature', 'creature_spawn_entry', 'creature_movement',
        'creature_movement_template', 'creature_linking', 'creature_linking_template',
        'creature_template', 'creature_ai_scripts', 'creature_addon',
        'creature_template_addon', 'gameobject', 'gameobject_template',
        'pool_creature', 'pool_gameobject', 'pool_template', 'instance_template',
        'areatrigger_teleport']}
    schemas = {}
    current = None
    guids, object_guids, object_entries, pools = set(), set(), set(), set()
    with gzip.open(p, 'rt', encoding='utf8') as f:
        for lineno, line in enumerate(f, 1):
            create = re.match(r'CREATE TABLE `([^`]+)`', line)
            if create:
                current = create[1]
                schemas[current] = []
                continue
            if current:
                field = re.match(r'  `([^`]+)`', line)
                if field:
                    schemas[current].append(field[1])
                if line.startswith(') ENGINE='):
                    current = None
                continue
            insert = re.match(r'INSERT INTO `([^`]+)` VALUES ', line)
            if not insert or insert[1] not in tables:
                continue
            table = insert[1]
            for match in TUPLE.finditer(line[insert.end():]):
                vals = next(csv.reader([match[0][1:-1]], delimiter=',', quotechar="'",
                                       escapechar='\\', doublequote=True))
                assert len(vals) == len(schemas[table]), (table, lineno, len(vals))
                row = dict(zip(schemas[table], map(scalar, vals)))
                keep = False
                if table == 'creature':
                    keep = row['map'] == 389
                    if keep:
                        guids.add(row['guid'])
                elif table == 'gameobject':
                    keep = row['map'] == 389
                    if keep:
                        object_guids.add(row['guid'])
                        object_entries.add(row['id'])
                elif table == 'creature_template':
                    keep = row['Entry'] in ENTRIES
                elif table == 'creature_ai_scripts':
                    keep = row['creature_id'] in ENTRIES
                elif table in ('creature_addon', 'creature_spawn_entry'):
                    keep = row['guid'] in guids
                elif table == 'creature_movement':
                    keep = row['Id'] in guids
                elif table == 'creature_movement_template':
                    keep = row['Entry'] in ENTRIES
                elif table == 'creature_linking':
                    keep = row['guid'] in guids or row['master_guid'] in guids
                elif table == 'creature_linking_template':
                    keep = row['map'] == 389
                elif table == 'creature_template_addon':
                    keep = row['entry'] in ENTRIES
                elif table == 'gameobject_template':
                    keep = row['entry'] in object_entries
                elif table in ('pool_creature', 'pool_gameobject'):
                    keep = row['guid'] in (guids if table == 'pool_creature' else object_guids)
                    if keep:
                        pools.add(row['pool_entry'])
                elif table == 'pool_template':
                    keep = row['entry'] in pools
                elif table == 'instance_template':
                    keep = row['map'] == 389
                elif table == 'areatrigger_teleport':
                    keep = row['target_map'] == 389 or 'Ragefire' in str(row['name'])
                if keep:
                    row['_dump_line'] = lineno
                    tables[table].append(row)
    return {'source_id': 'F26', 'namespace': 'cmangos.classicdb.z2815',
            'classification': 'reconstrucao', 'input_sha256': digest(p),
            'scope': 'map=389; sem aplicar Updates posteriores ao dump-base',
            'tables': tables}


def vm_extract(p):
    assert digest(p) == VM_HASH, 'Snapshot vMaNGOS diferente do documentado'
    c = sqlite3.connect(p.resolve().as_uri() + '?mode=ro', uri=True)
    c.row_factory = sqlite3.Row
    def query(sql):
        return [dict(r) for r in c.execute(sql)]
    creatures = query('select * from creature where map=389 order by guid')
    guids = ','.join(str(r['guid']) for r in creatures)
    entries = ','.join(map(str, sorted(ENTRIES)))
    # Preserva todas as versões de template; não escolhe silenciosamente patch.
    tables = {'creature': creatures}
    tables['creature_template'] = query('select * from creature_template where entry in (' + entries + ') order by entry,patch')
    for table, condition in {
        'creature_movement': 'id in (' + guids + ')',
        'creature_movement_special': 'id in (' + guids + ')',
        'creature_movement_template': 'entry in (' + entries + ')',
        'creature_groups': 'leader_guid in (' + guids + ') or member_guid in (' + guids + ')',
        'creature_linking': 'guid in (' + guids + ') or master_guid in (' + guids + ')',
        'creature_linking_template': 'map=389',
        'creature_addon': 'guid in (' + guids + ')',
        'creature_ai_events': 'creature_id in (' + entries + ')',
        'gameobject': 'map=389',
        'map_template': 'entry=389',
        'areatrigger_teleport': "target_map=389 or name like '%Ragefire%'",
        'pool_creature': 'guid in (' + guids + ')',
        'game_event_creature': 'guid in (' + guids + ')',
    }.items():
        tables[table] = query('select * from ' + table + ' where ' + condition)
    objects = ','.join(str(r['id']) for r in tables['gameobject']) or '-1'
    tables['gameobject_template'] = query('select * from gameobject_template where entry in (' + objects + ')')
    object_guids = ','.join(str(r['guid']) for r in tables['gameobject']) or '-1'
    tables['pool_gameobject'] = query('select * from pool_gameobject where guid in (' + object_guids + ')')
    pools = ','.join(str(r['pool_entry']) for t in ('pool_creature', 'pool_gameobject') for r in tables[t]) or '-1'
    tables['pool_template'] = query('select * from pool_template where entry in (' + pools + ')')
    spell_lists = ','.join(str(r['spell_list_id']) for r in tables['creature_template'] if r['spell_list_id']) or '-1'
    tables['creature_spells'] = query('select * from creature_spells where entry in (' + spell_lists + ')')
    script_keys = ','.join(str(r[k]) for r in tables['creature_ai_events'] for k in
                           ('action1_script', 'action2_script', 'action3_script') if r[k]) or '-1'
    tables['creature_ai_scripts'] = query('select * from creature_ai_scripts where id in (' + script_keys + ')')
    c.close()
    return {'source_id': 'F27', 'namespace': 'vmangos.db.52896ed',
            'classification': 'reconstrucao', 'input_sha256': digest(p),
            'scope': 'map=389; todas as variantes de template preservadas; faixas de patch cruas',
            'tables': tables}


def cm_delta(p):
    text = p.read_text(encoding='utf8')
    assert 'SET @CGUID := 3890000;' in text
    tables = {}
    for match in re.finditer(r'INSERT INTO (\w+)\s*\((.*?)\) VALUES\s*(.*?);', text, re.S):
        table, fields, values = match.groups()
        fields = [x.strip() for x in fields.split(',')]
        rows = []
        for tup in TUPLE.finditer(values):
            content = re.sub(r'@CGUID\+(\d+)', lambda m: str(3890000 + int(m[1])), tup[0][1:-1])
            assert '@' not in content, 'Expressão não suportada no delta'
            vals = next(csv.reader([content], delimiter=',', quotechar="'", escapechar='\\', doublequote=True))
            assert len(vals) == len(fields)
            rows.append(dict(zip(fields, map(scalar, vals))))
        tables[table] = rows
    return {'source_id': 'F34', 'namespace': 'cmangos.delta.3867',
            'classification': 'reconstrucao', 'input_sha256': digest(p),
            'scope': 'Somente INSERTs do delta 3867; não é banco instalado nem merge com dump-base',
            'tables': tables}


def main():
    cm, vm, out = map(pathlib.Path, sys.argv[1:4])
    result = {'format_version': '1.0.0', 'historical_certification': False,
              'coordinate_system': 'coordenadas internas dos emuladores; não casas/metros certificados',
              'datasets': [cm_extract(cm), vm_extract(vm)]}
    if len(sys.argv) == 5:
        result['datasets'].append(cm_delta(pathlib.Path(sys.argv[4])))
    # Uma linha por tupla: compacto e rastreável, sem redistribuir dumps globais.
    lines = ['{', '  "format_version": "1.0.0",',
             '  "historical_certification": false,',
             '  "coordinate_system": ' + json.dumps(result['coordinate_system'], ensure_ascii=False) + ',',
             '  "datasets": [']
    for ix, dataset in enumerate(result['datasets']):
        tables = dataset.pop('tables')
        lines.append('    {')
        for k, v in dataset.items():
            lines.append('      ' + json.dumps(k) + ': ' + json.dumps(v, ensure_ascii=False) + ',')
        lines.append('      "tables": {')
        for ti, (table, rows) in enumerate(tables.items()):
            lines.append('        ' + json.dumps(table) + ': [')
            for ri, row in enumerate(rows):
                # Chave documental estável por tabela/PK; IDs crus seguem separados.
                primary = {
                    'creature': ['guid'], 'creature_template': ['Entry'] if 'Entry' in row else ['entry', 'patch'],
                    'creature_movement': ['Id', 'Point'] if 'Id' in row else ['id', 'point', 'path_id'] if 'path_id' in row else ['id', 'point'],
                    'creature_groups': ['member_guid'], 'creature_linking': ['guid'],
                    'creature_linking_template': ['entry', 'map'],
                    'creature_ai_events': ['id'], 'creature_ai_scripts': ['id'],
                    'creature_addon': ['guid', 'patch'] if 'patch' in row else ['guid'],
                    'creature_template_addon': ['entry'], 'gameobject': ['guid'],
                    'gameobject_template': ['entry', 'patch'] if 'patch' in row else ['entry'],
                    'instance_template': ['map'], 'map_template': ['entry', 'patch'],
                    'areatrigger_teleport': ['id', 'patch'] if 'patch' in row else ['id'],
                    'creature_spells': ['entry'],
                }.get(table)
                assert primary is not None, 'Tabela não mapeada: ' + table
                row['_record_key'] = dataset['source_id'] + '/' + table + '/' + '/'.join(str(row[k]) for k in primary)
                lines.append('          ' + json.dumps(row, ensure_ascii=False, separators=(',', ':')) + (',' if ri + 1 < len(rows) else ''))
            lines.append('        ]' + (',' if ti + 1 < len(tables) else ''))
        lines.extend(['      }', '    }' + (',' if ix + 1 < len(result['datasets']) else '')])
        print(dataset['source_id'], {t: len(r) for t, r in tables.items()})
        print('counts', dict(collections.Counter(r['id'] for r in tables['creature'])))
    lines.extend(['  ]', '}'])
    out.write_text('\n'.join(lines) + '\n', encoding='utf8')


if __name__ == '__main__':
    main()
