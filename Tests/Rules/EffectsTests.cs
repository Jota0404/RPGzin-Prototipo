using System;
using System.Linq;
using RPGzin.Core;

static class EffectsTests
{
    sealed class Fixture
    {
        public readonly DungeonGame Game;
        public readonly int Hero, Enemy;
        int sequence;
        public long Now;
        public Fixture(bool extraEnemy = false, int vigor = 0)
        {
            Game = new DungeonGame(new SequenceDice(20, 9, 1, 1, 1, 1, 1, 1, 1),
                timing: new SchedulerTiming(() => Now, recordReplay: true));
            Send("hero", choice: "mago", sender: 7, master: false);
            Send("monster", choice: "goblin", x: 2, y: 1);
            var actors = Game.View(0, true).actors;
            Hero = actors.Single(a => !a.monster).id;
            Enemy = actors.Single(a => a.monster).id;
            if (extraEnemy) Send("monster", choice: "goblin", x: 3, y: 2);
            Game.ConfigureTurnStats(Hero, vigor, 2);
            Game.ConfigureAbilities(Hero, new CombatResource(ResourceKind.Mana, 10, 10),
                Skill("prep", AbilityAction.Main, prepared: true),
                Skill("totem", AbilityAction.Bonus), Skill("slow", AbilityAction.Main, allies: true));
            Game.ConfigureAbilities(Enemy, new CombatResource(ResourceKind.Mana, 10, 10),
                Skill("debuff", AbilityAction.Main));
            Game.ConfigureAbilityClock(Hero, "prep", 2);
        }

        static AbilityDefinition Skill(string id, AbilityAction action, bool prepared = false, bool allies = false)
            => new AbilityDefinition(id, ResourceKind.Mana, 3, 4, action, prepared, allies);

        public void Send(string action, int actor = 0, int target = 0, string choice = "", int x = 0, int y = 0,
            ulong sender = 0, bool master = true)
        {
            var command = new DungeonCommand {action = action, actor = actor, target = target, choice = choice,
                commandId = "fx-" + ++sequence, sequence = sequence, revision = Game.Revision, species = "humano", x = x, y = y};
            if (!Game.Apply(sender, master, command, out var error)) throw new Exception(action + "/" + choice + ": " + error);
        }

        public void Start() { Send("begin"); Send("combat"); }
        public void Pass() => Send("turn", Game.View(0, true).turnId);
        public void Cast(int actor, int target, string ability) => Send("ability", actor, target, ability);
        public int Hp(int actor) => Game.View(0, true).actors.Single(a => a.id == actor).hp;
        public int Mana => Game.TryGetResource(Hero, out var value) ? value.Current : -1;
    }

    static void PreparationAndControl(Action<bool, string> check)
    {
        var f = new Fixture(vigor: 20);
        f.Game.ConfigureAbilityEffects(f.Enemy, "debuff", new PeriodicDamage(PulseClock.Target, 2, 1, false),
            new PeriodicDamage(PulseClock.Target, 3, 1, false), new TurnControl(1, true, false));
        var resolved = new ResolvedJournalTests.Proof(f.Game);
        f.Start();
        f.Cast(f.Hero, f.Enemy, "prep");
        f.Pass();
        int before = f.Hp(f.Hero);
        f.Cast(f.Enemy, f.Hero, "debuff");
        var checkpoint = resolved.Checkpoint();
        var continued = DungeonGame.RestoreResolved(checkpoint.bytes, Array.Empty<byte[]>(), ResolvedJournalTests.Content,
            now: () => 0, dice: new SequenceDice(1, 1));
        check(f.Game.AbilityEvents.Count(e => e.Actor == f.Hero) == 1, "impedimento simples preserva a preparação");
        f.Pass();
        var steps = f.Game.TurnTransitions.Where(t => t.Actor == f.Hero && t.Round == 2).ToArray();
        check(steps.Select(t => t.Kind).SequenceEqual(new[] {
            "abertura", "pulso", "vigor", "pulso", "vigor", "preparação", "mana", "recarga", "duração", "encerramento"
        }) && steps.Last().Reason == "controle", "dois danos reais e conclusões antes de perder o turno por controle");
        check(f.Game.View(0, true).turnId == f.Enemy && f.Hp(f.Hero) == before - 5 && f.Mana == 9 &&
            f.Game.CooldownRemaining(f.Hero, "prep") == 1 && f.Game.AbilityEvents.Any(e =>
                e.Actor == f.Hero && e.Stage == AbilityStage.Completed), "perda automática preserva conclusão e avança relógios uma vez");
        resolved.Verify(checkpoint, fork => fork.View(0, true).actors.Single(a => a.id == f.Hero).hp == before - 5 &&
            fork.TryGetResource(f.Hero, out var balance) && balance.Current == 9 &&
            fork.CooldownRemaining(f.Hero, "prep") == 1 && fork.View(0, true).turnId == f.Enemy,
            check, "pulsos comuns resolvidos, Vigor, preparo, controle e relógios");
        check(continued.Apply(0, true, new DungeonCommand { action = "turn", actor = f.Enemy,
                sequence = 1000, revision = continued.Revision, commandId = "efeitos-continuados" }, out _) &&
            continued.View(0, true).actors.Single(a => a.id == f.Hero).hp == before - 5 &&
            continued.TurnTransitions.Count(t => t.Kind == "vigor") == 2 &&
            continued.AbilityEvents.Single().Stage == AbilityStage.Completed &&
            continued.CooldownRemaining(f.Hero, "prep") == 1 && continued.View(0, true).turnId == f.Enemy,
            "ARQ-08 continuidade reativa dois pulsos pendentes e preserva a ordem D1–D3");
        f.Pass();
        check(f.Game.View(0, true).turnId == f.Hero && f.Mana == 10 && f.Game.CooldownRemaining(f.Hero, "prep") == 0,
            "controle expirado libera próxima decisão; mana e recarga respeitam limites");
        f.Pass();
        f.Pass();
        check(f.Mana == 10 && f.Game.CooldownRemaining(f.Hero, "prep") == 0 && f.Game.TurnTransitions.Count(
            t => t.Kind == "vigor") == 2, "espera e registros de dano não reaplicam testes de Vigor");
    }

    static void Interrupted(Action<bool, string> check)
    {
        foreach (var effect in new AbilityEffect[] {new TurnControl(1, false, true), new ForcedStep(0, 1),
            new PeriodicDamage(PulseClock.Target, 3, 1, false)})
        {
            var f = new Fixture();
            f.Game.ConfigureAbilityEffects(f.Enemy, "debuff", effect);
            f.Start();
            f.Cast(f.Hero, f.Enemy, "prep");
            f.Pass();
            f.Cast(f.Enemy, f.Hero, "debuff");
            if (!(effect is PeriodicDamage))
                check(f.Game.AbilityEvents.Last().Stage == AbilityStage.Cancelled && f.Mana == 7,
                    "interrupção imediata sem reembolso: " + effect.GetType().Name);
            f.Pass();
            check(f.Game.AbilityEvents.Count(e => e.Actor == f.Hero && e.Stage == AbilityStage.Cancelled) == 1 &&
                !f.Game.AbilityEvents.Any(e => e.Actor == f.Hero && e.Stage == AbilityStage.Completed),
                "um único cancelamento: " + effect.GetType().Name);
        }
    }

    static void DependenciesAndDefeat(Action<bool, string> check)
    {
        var f = new Fixture(extraEnemy: true);
        f.Game.ConfigureAbilityEffects(f.Enemy, "debuff",
            new PeriodicDamage(PulseClock.Target, 1, 1, true, sourceDamage: 100),
            new PeriodicDamage(PulseClock.Target, 4, 1, true), new PeriodicDamage(PulseClock.Target, 8, 1, false));
        f.Start();
        f.Pass();
        f.Cast(f.Enemy, f.Hero, "debuff");
        f.Pass();
        f.Pass();
        check(f.Hp(f.Enemy) == 0 && f.Hp(f.Hero) == 23 && f.Game.View(0, true).turnId == f.Hero &&
            f.Game.TurnTransitions.Count(t => t.Kind == "pulso") == 2,
            "morte da fonte entre pulsos impede o dependente e mantém o aplicado independente");

        f = new Fixture();
        f.Game.ConfigureAbilityEffects(f.Enemy, "debuff",
            new PeriodicDamage(PulseClock.Target, 100, 1, true, sourceDamage: 100));
        f.Start();
        f.Cast(f.Hero, f.Enemy, "prep");
        f.Pass();
        f.Cast(f.Enemy, f.Hero, "debuff");
        f.Pass();
        check(f.Hp(f.Hero) == 0 && f.Hp(f.Enemy) == 0 && f.Game.View(0, true).phase == "derrota" &&
            f.Mana == 7 && f.Game.AbilityEvents.Count(e => e.Actor == f.Hero && e.Stage == AbilityStage.Cancelled) == 1,
            "efeito indivisível resolve os dois danos, cancela preparação e registra derrota sem regenerar");
    }

    static void TotemsAndNewPulses(Action<bool, string> check)
    {
        var f = new Fixture();
        f.Game.ConfigureAbilityEffects(f.Hero, "totem",
            new PeriodicDamage(PulseClock.Source, 2, 5, true, totem: TotemElement.Earth));
        f.Game.ConfigureAbilityEffects(f.Enemy, "debuff", new DestroyTotem(TotemElement.Earth));
        f.Start();
        int hp = f.Hp(f.Enemy);
        f.Cast(f.Hero, f.Enemy, "totem");
        f.Pass(); f.Pass();
        check(f.Hp(f.Enemy) == hp - 2, "primeiro pulso no turno regular do invocador");
        f.Cast(f.Hero, f.Enemy, "totem");
        f.Pass(); f.Pass();
        check(f.Hp(f.Enemy) == hp - 4, "recolocar elemento substitui o pulso anterior");
        f.Pass();
        f.Cast(f.Enemy, f.Hero, "debuff");
        f.Pass();
        check(f.Hp(f.Enemy) == hp - 4, "destruição do totem antes do vencimento impede seu pulso");

        f = new Fixture();
        f.Game.ConfigureAbilityEffects(f.Hero, "prep", new PeriodicDamage(PulseClock.Source, 2, 1, false));
        f.Start();
        hp = f.Hp(f.Enemy);
        f.Cast(f.Hero, f.Enemy, "prep");
        f.Pass(); f.Pass();
        check(f.Hp(f.Enemy) == hp, "periódico criado na conclusão não entra no conjunto congelado");
        f.Pass(); f.Pass();
        check(f.Hp(f.Enemy) == hp - 2, "primeiro pulso do novo efeito ocorre somente na próxima abertura");
    }

    static void ExpiredPreparation(Action<bool, string> check)
    {
        var f = new Fixture(vigor: 12);
        f.Game.ConfigureAbilityEffects(f.Enemy, "debuff", new PeriodicDamage(PulseClock.Target, 1, 1, false));
        f.Start();
        f.Cast(f.Hero, f.Enemy, "prep");
        f.Pass();
        f.Cast(f.Enemy, f.Hero, "debuff");
        f.Pass();
        long token = f.Game.DeadlineToken;
        f.Now = 60000;
        check(f.Game.PollDeadline(token) && !f.Game.PollDeadline(token) && f.Mana == 9 &&
            f.Game.CooldownRemaining(f.Hero, "prep") == 1 && f.Game.View(0, true).turnId == f.Enemy,
            "prazo sem ação fecha a abertura preparada uma vez");
        var expected = new[] { "abertura", "pulso", "vigor", "preparação", "mana", "recarga", "encerramento" };
        var replay = f.Game.Replay();
        foreach (var game in new[] {f.Game, replay})
        {
            var history = game.TurnTransitions.Where(t => t.Actor == f.Hero && t.Round == 2).ToArray();
            check(history.Select(t => t.Kind).SequenceEqual(expected) && history.Last().Reason == "prazo" &&
                game.AbilityEvents.Count(e => e.Ability.Id == "prep" && e.Stage == AbilityStage.Completed) == 1,
                "ordem e terminal da preparação no vencimento e no replay");
        }
    }

    public static void Run(Action<bool, string> check)
    {
        ExpiredPreparation(check);
        PreparationAndControl(check);
        Interrupted(check);
        DependenciesAndDefeat(check);
        TotemsAndNewPulses(check);

        var f = new Fixture();
        f.Game.ConfigureAbilityEffects(f.Hero, "slow", new TurnControl(1, true, false));
        f.Start();
        f.Cast(f.Hero, f.Hero, "slow");
        check(f.Game.View(0, true).turnId == f.Enemy && !f.Game.TurnTransitions.Any(t => t.Kind == "duração"),
            "controle aplicado no próprio turno fecha o restante sem consumir a duração");
        f.Pass();
        check(f.Game.View(0, true).turnId == f.Enemy &&
            f.Game.TurnTransitions.Count(t => t.Actor == f.Hero && t.Kind == "encerramento" && t.Reason == "controle") == 2,
            "duração aplicada no turno do alvo conta o próximo turno perdido");
        f.Pass();
        check(f.Game.View(0, true).turnId == f.Hero, "expiração devolve a oportunidade seguinte");
    }
}
