using System;
using System.Linq;
using RPGzin.Core;
using RPGzin.Lab;

static class E1LabTests
{
    public static void Run(Action<bool, string> check)
    {
        long now = 0;
        var lab = new E1LabSession(() => now);
        int mage = lab.UnitFor(1), warrior = lab.UnitFor(2), shaman = lab.UnitFor(3);
        int guard = lab.Board.actors.First(a => a.monster).id;
        int sentinel = lab.Board.actors.Last(a => a.monster).id;

        bool Send(ulong role, string action, int actor, int target = 0, string choice = null, int x = 0, int y = 0, int value = 0)
            => lab.Send(role, new DungeonCommand { action = action, actor = actor, target = target, choice = choice, x = x, y = y, value = value }, out _);
        DungeonActor Actor(int id) => lab.Board.actors.Single(a => a.id == id);
        bool Choose(ulong role, int id) => Send(1, "nominate", id) && Send(role, "accept", id);
        bool Pass(ulong role) => Send(role, "turn", lab.Board.turnId);
        bool Skill(ulong role, int target, string ability) => Send(role, "ability", lab.Board.turnId, target, ability);
        string Snapshot() => string.Join(";", lab.Board.actors.Select(a => (a.id, a.hp, a.x, a.y, a.initiative)))
            + "|" + string.Join(",", lab.Board.eligible);

        var initial = Snapshot();
        check(lab.Profile.Id == "e1-num-0" && lab.Board.phase == "combate" &&
            lab.Board.actors.Count(a => a.monster) == 2 && lab.Board.eligible.OrderBy(id => id).SequenceEqual(new[] { mage, warrior, shaman }),
            "laboratório abre e1-num-0 com três candidatos e dois inimigos");
        check(Send(2, "nominate", mage) && !Send(2, "accept", mage) && Send(1, "accept", mage) &&
            !Pass(2) && lab.Board.turnId == mage, "laboratório preserva dono no aceite e na passagem");
        check(!Send(1, "move", mage, x: 2, y: 1) && !Send(1, "move", mage, x: 2, y: 2) && Actor(mage).movement == 6,
            "laboratório recusa diagonal pela quina e destino ocupado pelo aliado");

        var view = lab.Game.View(1, false);
        var mover = view.actors.Single(a => a.id == mage);
        var path = PathPreview.Encode(PathPreview.Path(view, mover, mover.movement, 3, 2));
        check(path == "2,2;3,2" && Send(1, "path", mage, choice: path, x: 3, y: 2) &&
            Actor(mage).movement == 4 && Actor(warrior).x == 2, "laboratório atravessa o aliado pelo comando de rota");
        check(!Skill(1, sentinel, E1LabSession.Direct) && Actor(mage).action &&
            Send(1, "attack", mage, guard) && !Send(1, "attack", mage, guard) &&
            lab.Game.NumericResults.Single().Component.Kind == E1ImpactKind.RangedWeapon,
            "laboratório bloqueia visão por parede e encaminha um único básico numérico");

        check(Skill(1, guard, E1LabSession.Prepared) && !Actor(mage).action && Pass(1) &&
            Choose(3, shaman) && Skill(3, guard, E1LabSession.Periodic) && !Actor(shaman).bonus && Pass(3),
            "laboratório inicia preparação e aplica periódico no primeiro bloco");
        check(!Send(2, "attack", warrior, guard) && Actor(warrior).attacks == 1 && Pass(2),
            "laboratório recusa básico fora do alcance sem consumir o orçamento");
        check(!Send(1, "choose", guard) && Send(0, "choose", guard) &&
            lab.Game.NumericResults.Last().Component.Delivery == E1Delivery.Pulse &&
            Skill(0, mage, E1LabSession.Direct) && Actor(mage).hp < Actor(mage).maxHp && Pass(0) && Pass(0),
            "laboratório resolve pulso na abertura inimiga e conclui a primeira rodada");
        check(lab.Board.round == 2 && Choose(1, mage) && Actor(mage).action &&
            lab.Game.AbilityEvents.Any(e => e.Ability.Id == E1LabSession.Prepared && e.Stage == AbilityStage.Completed)
            && Pass(1) && Choose(3, shaman), "laboratório conclui preparação sem consumir a nova ação principal");
        int wounded = Actor(mage).hp;
        check(Skill(3, mage, E1LabSession.Heal) && Actor(mage).hp > wounded &&
            lab.Game.NumericResults.Last().Component.Kind == E1ImpactKind.Healing,
            "laboratório cura os PV perdidos pelo golpe");

        lab = new E1LabSession(() => now);
        check(Snapshot() == initial && lab.Game.AbilityEvents.Count == 0 && lab.Game.NumericResults.Count == 0,
            "laboratório reconstrói o mesmo encontro a partir da semente");
        check(Choose(1, mage) && Send(1, "path", mage, choice: path, x: 3, y: 2) &&
            Skill(1, guard, E1LabSession.Prepared) && Send(1, "move", mage, x: 2, y: 3) &&
            lab.Game.TryGetResource(mage, out var mana) && mana.Current == mana.Maximum - 3 &&
            lab.Game.AbilityEvents.Last().Stage == AbilityStage.Cancelled,
            "laboratório interrompe preparação por movimento sem devolver mana");

        check(lab.Game.NumericResults.Count == 0 && Actor(mage).hp == Actor(mage).maxHp,
            "laboratório sai do alcance inimigo sem acionar reação legada");

        now += E1LabSession.DecisionMilliseconds;
        check(lab.PollDeadline() && lab.Board.turnId == 0 &&
            lab.Game.TurnTransitions.Last().Reason == "prazo", "laboratório expira a decisão pelo relógio do agendador");
        int first = lab.Board.eligible[0];
        check(!lab.PollDeadline(), "laboratório preserva o prazo da nova escolha");
        now += E1LabSession.ChoiceMilliseconds;
        check(lab.PollDeadline() && lab.Board.turnId == first && Pass(Actor(first).owner) &&
            Pass(Actor(lab.Board.turnId).owner), "laboratório expira escolha e usa o primeiro candidato");
        check(Send(0, "choose", guard) && Skill(0, mage, E1LabSession.Lethal) && Actor(mage).hp == 0 &&
            lab.Game.NumericResults.Last().Overkill > 0 && !Pass(1), "laboratório causa morte por impacto do executor");

        lab = new E1LabSession(() => now);
        check(Choose(3, shaman) && Skill(3, shaman, E1LabSession.FireTotem) &&
            lab.Game.View(3, false).totems.Single().element == TotemElement.Fire &&
            lab.Game.View(1, false).totems.Single().hp == -1 && lab.Game.View(0, true).totems.Single().hp == 2,
            "laboratório instala totem pelo comando normal e filtra PV e pulsos para outras identidades");
        int totem = lab.Board.totems.Single().id;
        check(Pass(3) && Choose(1, mage) && Pass(1) && Pass(2) && Send(0, "choose", guard) &&
            Send(0, "move", guard, x: 3, y: 3) && Send(0, "attacktotem", guard, totem) &&
            lab.Board.totems.Count == 0, "laboratório seleciona a peça e a destrói pelo básico autorizado");

        lab = new E1LabSession(() => now);
        check(!Send(1, "flee", 0) && Send(0, "flee", 0) && lab.Board.phase == "exploração" &&
            lab.Game.RewardedEncounters.Count == 0, "laboratório permite fuga pela saída com confirmação do Mestre");
        check(Send(0, "hp", mage, value: -100) && Send(3, "move", shaman, x: 1, y: 3) &&
            Send(3, "revive", shaman, mage) && Actor(mage).hp == 5,
            "laboratório permite selecionar e ressuscitar um aliado na exploração");
        check(Send(0, "combat", 0) && Send(0, "hp", mage, value: -100) && Send(0, "hp", warrior, value: -100) &&
            Send(0, "hp", shaman, value: -100) && Send(0, "recover", 0) && lab.Board.phase == "exploração" &&
            lab.Board.actors.Where(actor => !actor.monster).All(actor => actor.hp == actor.maxHp),
            "laboratório pode reentrar, sofrer wipe e retomar a partida pelo checkpoint");
    }
}
