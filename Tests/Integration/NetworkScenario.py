#!/usr/bin/env python3
"""Opt-in synthetic three-process integration scenario. Usage: python3 NetworkScenario.py PLAYER LOCAL|RELAY OUTPUT_DIR."""
import json, os, pathlib, subprocess, sys, time
player, mode, out = sys.argv[1:4]
editor = len(sys.argv)>4 and sys.argv[4]=="editor"
out=pathlib.Path(out); out.mkdir(parents=True,exist_ok=True)
if any(out.iterdir()): raise RuntimeError('use uma pasta de saída vazia')
processes=[]; serial=0

def launch(role, code):
    path=out/role
    with open(str(path)+'.log','wb') as log:
        processes.append(subprocess.Popen([player,*(['-rpgEditorSession'] if editor else []),'-batchmode','-nographics','-rpgMailbox',role,str(path),code,'-logFile',str(path)+'.unity.log'],stdout=log,stderr=subprocess.STDOUT))

def wait(predicate, message, timeout=25):
    limit=time.monotonic()+timeout
    while time.monotonic()<limit:
        for p in processes:
            if p.poll() is not None: raise RuntimeError('processo de teste encerrou: '+str(p.returncode))
        try:
            value=predicate()
            if value: return value
        except (FileNotFoundError,json.JSONDecodeError,KeyError,IndexError): pass
        time.sleep(.05)
    raise RuntimeError('tempo esgotado: '+message)

def state(role='host'):
    return json.loads((out/(role+'.state')).read_text())

def send(role,action,**fields):
    global serial
    serial+=1; revision=state()['revision']; payload={'serial':serial,'action':action,**fields}
    path=out/(role+'.command'); temp=out/(role+'.command.tmp'); temp.write_text(json.dumps(payload,ensure_ascii=False)); os.replace(temp,path)
    wait(lambda: (out/(role+'.ack')).exists() and (out/(role+'.ack')).read_text().startswith(str(serial)+' '),role+' ack')
    wait(lambda: state()['revision']>revision,role+' '+action)
    new=state()['revision']
    for client in ('one','two'):
        if (out/(client+'.state')).exists(): wait(lambda: state(client)['revision']>=new,client+' atualização')
    return state()

def reject(role,action,**fields):
    global serial
    serial+=1; before=state()['revision']; payload={'serial':serial,'action':action,**fields}
    path=out/(role+'.command'); temp=out/(role+'.command.tmp'); temp.write_text(json.dumps(payload,ensure_ascii=False)); os.replace(temp,path)
    wait(lambda: (out/(role+'.ack')).exists() and (out/(role+'.ack')).read_text().startswith(str(serial)+' '),role+' ack de recusa')
    time.sleep(1)
    assert state()['revision']==before, 'comando sem permissão alterou o estado'

def actor(id): return next(a for a in state()['actors'] if a['id']==id)
def hero_owner(ident): return next(a for a in state()['actors'] if not a['monster'] and a['owner']==ident)
def turn_for(ident):
    for _ in range(9):
        s=state()
        if s['phase']!='combate': return False
        if s['turnId']==ident:return True
        a=next(x for x in s['actors'] if x['id']==s['turnId'])
        role='host' if a['monster'] else ('one' if a['id']==one else 'two')
        send(role,'turn',actor=a['id'])
    raise RuntimeError('turno não chegou')
try:
    launch('host', 'LOCAL' if mode=='LOCAL' else 'RELAY')
    wait(lambda: (out/'host.code').exists(),'host'); code=(out/'host.code').read_text()
    launch('one',code); wait(lambda: (out/'one.state').exists(),'cliente 1')
    launch('two',code); wait(lambda: (out/'two.state').exists(),'cliente 2')
    if editor:
        send('one','hero',choice='guerreiro',species='anão')
        send('two','hero',choice='ranger',species='elfo')
        for role in ('one','two'):
            assert state(role)['tiles']==[] and state(role)['spawns']==[] and len(state(role)['actors'])==1
            assert state(role)['actors'][0]['x']==-1
        reject('one','floorarea',x=0,y=0,endX=5,endY=5)
        send('host','floorarea',x=14,y=12,endX=22,endY=20)
        reject('host','tile',x=19,y=14,choice='ClosedDoor')
        send('host','tile',x=19,y=14,choice='Wall')
        send('host','tile',x=19,y=14,choice='ClosedDoor')
        send('host','monster',x=20,y=18,choice='goblin')
        send('host','erase',x=20,y=18)
        send('host','undo')
        assert state()['history']==[] and state()['round']==0 and state()['turnId']==0
        send('host','spawn',x=15,y=13,value=0)
        send('host','spawn',x=16,y=13,value=1)
        assert state('one')['tiles']==[] and state('two')['tiles']==[], 'mapa vazou no lobby pronto'
        send('host','begin')
        one=next(a['id'] for a in state()['actors'] if a['kind']=='guerreiro')
        two=next(a['id'] for a in state()['actors'] if a['kind']=='ranger')
        assert (actor(one)['x'],actor(one)['y'])==(15,13)
        assert (actor(two)['x'],actor(two)['y'])==(16,13)
        assert state('one')['tiles'] and state('two')['tiles']
        for role in ('one','two'):
            assert all(a['maxHp']==0 and a['armor']==0 for a in state(role)['actors'] if a['monster'])
        reject('one','spawn',x=17,y=13,value=0)
        reject('two','move',actor=one,x=15,y=14)
        send('one','path',actor=one,x=17,y=14,choice='16,14;17,14')
        assert (actor(one)['x'],actor(one)['y'])==(17,14)
        reject('host','erase',x=20,y=18)
        for role in ('host','one','two'):
            (out/(role+'.final.json')).write_text(json.dumps(state(role),ensure_ascii=False,indent=2))
        print('PASS: editor 32x24, lobby privado, portas, borracha/desfazer, dois spawns e caminho em '+mode)
    else:
        assert not state('one')['tiles'] and not state('two')['actors'], 'mapa vazou antes da escolha da ficha'
        send('one','hero',choice='guerreiro',species='anão')
        send('two','hero',choice='ranger',species='elfo')
        heroes=[a for a in state()['actors'] if not a['monster']]; one=heroes[0]['id']; two=heroes[1]['id']
        assert actor(one)['owner']!=actor(two)['owner'] and actor(one)['maxHp']==49
        reject('two','move',actor=one,x=1,y=2)
        assert (actor(one)['x'],actor(one)['y'])==(1,1), 'jogador moveu ficha alheia'
        for x,y,kind in [(2,2,'ClosedDoor'),(3,1,'LockedDoor'),(3,2,'LockedDoor')]+[(5,y,'ClosedDoor' if y==2 else 'Wall') for y in range(1,9)]: send('host','tile',x=x,y=y,choice=kind)
        for x,y,group,kind in [(1,2,1,'goblin'),(6,2,2,'lobo'),(9,8,3,'goblin')]:
            s=send('host','monster',x=x,y=y,value=group,choice=kind)
            mob=next(a for a in s['actors'] if a['monster'] and a['encounter']==group)
            send('host','auto',actor=mob['id']); send('host','surprise',actor=mob['id'])
        mobs={a['encounter']:a['id'] for a in state()['actors'] if a['monster']}
        assert not any(a['id']==mobs[3] for a in state('one')['actors']), 'criatura oculta vazou'
        assert not any(a['id']==mobs[2] for a in state('two')['actors']), 'parede ou porta fechada vazou criatura'
        send('host','begin')
        send('two','door',actor=two,x=2,y=2)
        for x,y,method in [(3,1,'destreza'),(3,2,'força')]:
            for _ in range(50):
                if next(t for t in state()['tiles'] if t['x']==x and t['y']==y)['kind']=='OpenDoor': break
                send('two','door',actor=two,x=x,y=y,choice=method)
            else: raise RuntimeError('porta trancada não abriu')
        send('one','move',actor=one,x=2,y=2)
        send('host','combat'); turn_for(one)
        assert any('iniciativa' in line and '[' in line for line in state()['history']), 'surpresa sem dois dados'
        send('one','move',actor=one,x=3,y=3)
        assert not actor(mobs[1])['reaction'], 'oportunidade não consumiu reação'
        send('one','move',actor=one,x=2,y=3)
        send('one','attack',actor=one,target=mobs[1]); assert state()['effect']=='espada'
        if actor(mobs[1])['hp']==0: send('host','hp',actor=mobs[1],value=100)
        send('one','attack',actor=one,target=mobs[1]); send('one','surge',actor=one)
        send('host','hp',actor=one,value=-10); before=actor(one)['hp']; send('one','heal',actor=one); assert actor(one)['hp']>before
        if actor(mobs[1])['hp']==0: send('host','hp',actor=mobs[1],value=100)
        send('host','hp',actor=mobs[1],value=-100); send('one','turn',actor=one)
        assert state()['phase']=='exploração'
        for x,y in [(3,1),(4,1),(4,2)]: send('two','move',actor=two,x=x,y=y)
        send('two','door',actor=two,x=5,y=2)
        assert any(a['id']==mobs[2] for a in state('two')['actors']), 'porta aberta não atualizou visão'
        send('host','combat'); turn_for(two)
        send('host','hp',actor=two,value=-10)
        send('two','mark',actor=two,target=mobs[2]); send('two','cure',actor=two,target=two)
        assert actor(two)['hp']>34 and actor(two)['marks']==1 and actor(two)['cureSlots']==3
        send('two','turn',actor=two); turn_for(mobs[2])
        rev=state()['revision']; send('host','auto',actor=mobs[2])
        wait(lambda: state()['revision']>rev+1,'ação automática do lobo')
        assert any('lobo' in h and 'ataca' in h for h in state()['history']), 'lobo não atacou automaticamente'
        send('host','hp',actor=mobs[2],value=-100)
        if turn_for(two): send('two','turn',actor=two)
        assert state()['phase']=='exploração'
        if actor(two)['prone']: send('two','stand',actor=two)
        # Move the archer closer; the third opponent remains unseen until approached.
        for x,y in [(5,2),(6,2),(6,3),(7,4)]: send('two','move',actor=two,x=x,y=y)
        assert any(a['id']==mobs[3] for a in state('two')['actors']), 'visão não revelou inimigo aproximado'
        send('host','combat'); turn_for(two)
        send('two','attack',actor=two,target=mobs[3]); assert state()['effect']=='flecha'
        if actor(mobs[3])['hp']==0: send('host','hp',actor=mobs[3],value=100)
        send('two','attack',actor=two,target=mobs[3])
        if actor(mobs[3])['hp']==0: send('host','hp',actor=mobs[3],value=100)
        send('host','hp',actor=mobs[3],value=-100); send('two','turn',actor=two)
        assert state()['encounters']==3 and state()['phase']=='concluída'
        for role in ('host','one','two'):
            (out/(role+'.final.json')).write_text(json.dumps(state(role),ensure_ascii=False,indent=2))
        print('PASS: duas fichas, sigilo, portas normal/trancadas, surpresa, oportunidade, habilidades e três encontros em '+mode)
finally:
    for p in processes: p.terminate()
    for p in processes:
        try:p.wait(timeout=5)
        except subprocess.TimeoutExpired:p.kill();p.wait()
