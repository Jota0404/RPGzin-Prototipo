#!/usr/bin/env python3
"""Opt-in synthetic three-process integration scenario. Usage: python3 NetworkScenario.py PLAYER LOCAL|RELAY OUTPUT_DIR."""
import json, os, pathlib, subprocess, sys, time
player, mode, out = sys.argv[1:]
out=pathlib.Path(out); out.mkdir(parents=True,exist_ok=True)
if any(out.iterdir()): raise RuntimeError('use uma pasta de saída vazia')
processes=[]; serial=0

def launch(role, code):
    path=out/role
    with open(str(path)+'.log','wb') as log:
        processes.append(subprocess.Popen([player,'-batchmode','-nographics','-rpgMailbox',role,str(path),code,'-logFile',str(path)+'.unity.log'],stdout=log,stderr=subprocess.STDOUT))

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
        if s['turnId']==ident:return
        a=next(x for x in s['actors'] if x['id']==s['turnId'])
        role='host' if a['monster'] else ('one' if a['id']==one else 'two')
        send(role,'turn',actor=a['id'])
    raise RuntimeError('turno não chegou')
try:
    launch('host','LOCAL' if mode=='LOCAL' else 'RELAY')
    wait(lambda:(out/'host.code').exists(),'host'); code=(out/'host.code').read_text()
    launch('one',code); wait(lambda:(out/'one.state').exists(),'cliente 1')
    launch('two',code); wait(lambda:(out/'two.state').exists(),'cliente 2')
    send('one','hero',choice='mago',species='humano'); send('two','hero',choice='mago',species='elfo')
    heroes=[a for a in state()['actors'] if not a['monster']]; one=heroes[0]['id']; two=heroes[1]['id']
    send('host','monster',x=2,y=2,value=1,choice='goblin'); send('host','monster',x=3,y=2,value=1,choice='lobo')
    mobs=[a['id'] for a in state()['actors'] if a['monster']]
    for mob in mobs: send('host','auto',actor=mob)
    send('one','shield',actor=one); send('host','begin'); send('host','combat')
    for _ in range(30):
        turn_for(mobs[0]); send('host','hp',actor=one,value=100)
        send('host','attack',actor=mobs[0],target=one)
        if actor(one)['shieldSlots']<4: break
        send('host','turn',actor=mobs[0])
    else: raise RuntimeError('reação Escudo não ocorreu')
    assert state()['effect']=='escudo', 'efeito de escudo não confirmado'
    send('host','turn',actor=mobs[0]); turn_for(one)
    send('one','missiles',actor=one,target=mobs[0]); assert actor(one)['shieldSlots']==2 and state()['effect']=='magia'
    send('one','turn',actor=one); turn_for(one)
    before=len(state()['history']); send('one','fireball',actor=one,x=3,y=2)
    history=state()['history'][before:]
    assert sum('Bola de Fogo:' in h for h in history)==1, 'rolagem de dano não foi única'
    assert sum('resistência' in h for h in history)>=2, 'salvamentos individuais ausentes'
    assert state()['effect']=='magia', 'efeito mágico não confirmado'
    for role in ('host','one','two'): (out/(role+'.final.json')).write_text(json.dumps(state(role),ensure_ascii=False,indent=2))
    print('PASS: dois magos, reação Escudo, Mísseis e Bola de Fogo com dano único e salvamentos individuais em '+mode)
finally:
    for p in processes:p.terminate()
    for p in processes:
        try:p.wait(timeout=5)
        except subprocess.TimeoutExpired:p.kill();p.wait()
