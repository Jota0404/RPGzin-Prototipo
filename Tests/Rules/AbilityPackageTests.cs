using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using RPGzin.Core;

static class AbilityPackageTests
{
    sealed class Table
    {
        public readonly DungeonGame Game = new DungeonGame(new SequenceDice(20, 1, 1, 3),
            timing: new SchedulerTiming(() => 0, recordReplay: true));
        int sequence;

        public Table(E1Class actorClass = E1Class.Mage)
        {
            Send("hero", choice: actorClass == E1Class.Warrior ? "guerreiro" : "mago", sender: 7);
            Send("monster", choice: "lobo", x: 3, y: 1);
            Game.SetE1Attributes(1, actorClass, new E1AttributeInput(0, 0, 0, 0, 0));
            Game.SetE1Attributes(2, E1Class.Npc, new E1AttributeInput(0, 0, 0, 0, 0));
        }

        public void Install(E1AbilityPackage package, params string[] abilities) =>
            Game.InstallAbilityPackage(1, new CombatResource(ResourceKind.Mana, 10, 10), package, abilities);

        public void Start()
        {
            Send("begin");
            Send("combat");
        }

        public void Cast(string skill) => Send("ability", actor: 1, target: 2, choice: skill, sender: 7);

        void Send(string action, int actor = 0, int target = 0, string choice = null, ulong sender = 0, int x = 0, int y = 0)
        {
            var command = new DungeonCommand { action = action, actor = actor, target = target, x = x, y = y,
                choice = choice, species = "elfo", sequence = ++sequence, revision = Game.Revision, commandId = $"pacote-{sequence}" };
            if (!Game.Apply(sender, sender == 0, command, out string error))
                throw new InvalidOperationException($"{action}: {error}");
        }
    }

    static string Content(string name) => Path.Combine(AppContext.BaseDirectory, "Content", name + ".xml");

    static E1AbilityPackage LoadFile(string path)
    {
        using var file = File.OpenRead(path);
        return E1AbilityPackage.Read(file);
    }

    static E1AbilityPackage Parse(string text)
    {
        using var bytes = new MemoryStream(Encoding.UTF8.GetBytes(text));
        return E1AbilityPackage.Read(bytes);
    }

    static bool Rejects<T>(Action action) where T : Exception
    {
        try { action(); return false; }
        catch (T) { return true; }
    }

    static void PlayableProfiles(E1AbilityPackage package, Action<bool, string> check)
    {
        var allowedRaces = new Dictionary<E1Class, E1Race[]>
        {
            [E1Class.Paladin] = new[] { E1Race.Human, E1Race.Dwarf },
            [E1Class.Shaman] = new[] { E1Race.Orc, E1Race.Tauren, E1Race.Troll },
            [E1Class.Mage] = new[] { E1Race.Human, E1Race.Gnome, E1Race.Troll, E1Race.Undead },
            [E1Class.Warrior] = Enum.GetValues<E1Race>()
        };
        var sets = new[]
        {
            (E1Class.Paladin, E1Role.Tank, E1Gear.WeaponAndShield, "luz-da-vigia"),
            (E1Class.Shaman, E1Role.Healer, E1Gear.CasterFocus, "curativo-da-vigia"),
            (E1Class.Mage, E1Role.Damage, E1Gear.CasterFocus, "toque-de-fuligem"),
            (E1Class.Warrior, E1Role.Damage, E1Gear.TwoHandedWeapon, "corte-do-braseiro"),
            (E1Class.Warrior, E1Role.Tank, E1Gear.WeaponAndShield, "repelir-da-vigia")
        };
        var candidates =
            from race in Enum.GetValues<E1Race>()
            from actorClass in Enum.GetValues<E1Class>()
            from role in Enum.GetValues<E1Role>()
            from gear in Enum.GetValues<E1Gear>()
            select new E1PlayableProfile(race, actorClass, role, gear);
        check(candidates.All(p => p.IsCompatible == (allowedRaces.TryGetValue(p.Class, out var races) &&
            races.Contains(p.Race) && sets.Any(s => (s.Item1, s.Item2, s.Item3) == (p.Class, p.Role, p.Gear)))) &&
            !new E1PlayableProfile((E1Race)42, E1Class.Warrior, E1Role.Tank, E1Gear.WeaponAndShield).IsCompatible,
            "REG-01 tabela completa de raça, classe, papel e equipamento do recorte experimental");

        foreach (var (actorClass, role, gear, ability) in sets)
        {
            var table = new Table(actorClass);
            var profile = new E1PlayableProfile(allowedRaces[actorClass][0], actorClass, role, gear);
            var resource = actorClass == E1Class.Warrior ? new CombatResource(ResourceKind.Rage, 0, 100) :
                new CombatResource(ResourceKind.Mana, 10, 10);
            string incompatible = actorClass == E1Class.Mage ? "curativo-da-vigia" : "toque-de-fuligem";
            int before = table.Game.Revision;
            check(Rejects<InvalidOperationException>(() => table.Game.ConfigurePlayableProfile(1, profile, resource, package,
                    ability, incompatible)) && !table.Game.TryGetPlayableProfile(1, out _) && table.Game.Revision == before,
                $"REG-01 {actorClass}/{role}: rejeita seleção incompatível sem aceitar parte da ficha");
            table.Game.ConfigurePlayableProfile(1, profile, resource, package, ability);
            table.Start();
            var replay = table.Game.Replay();
            check(Rejects<InvalidOperationException>(() => table.Game.ConfigurePlayableProfile(1, profile, resource, package, ability)) &&
                table.Game.TryGetPlayableProfile(1, out var actual) && actual.Equals(profile) &&
                replay.TryGetPlayableProfile(1, out var restored) && restored.Equals(profile),
                $"REG-05 {actorClass}/{role}: congela a ficha instalada e a preserva no diário");
            if (actorClass == E1Class.Mage)
            {
                table.Cast(ability);
                check(table.Game.NumericResults.Single().HealthLost == 5,
                    "REG-01 habilidade elegível da ficha ativa usa o executor autoritativo");
            }
        }

        var warrior = new Table(E1Class.Warrior);
        var tank = new E1PlayableProfile(E1Race.Human, E1Class.Warrior, E1Role.Tank, E1Gear.WeaponAndShield);
        check(Rejects<InvalidOperationException>(() => warrior.Game.ConfigurePlayableProfile(1, tank,
                new CombatResource(ResourceKind.Rage, 0, 100), package, "corte-do-braseiro")),
            "REG-01 guerreiro tanque recusa habilidade reservada a dano");
    }

    public static void Run(Action<bool, string> check)
    {
        var original = LoadFile(Content("brasas-da-vigia"));
        var fixture = LoadFile(Content("brasa-de-bancada"));
        PlayableProfiles(original, check);
        check(original.Id == "brasas-da-vigia" && original.Provenance.Contains("criação original") &&
            fixture.Id == "brasa-de-bancada" && fixture.Provenance.Contains("sintéticos"),
            "ARQ-15 mesma leitura conserva origem e identidade de dois pacotes");

        var table = new Table();
        var choices = new[] { "toque-de-fuligem" };
        table.Install(original, choices);
        table.Start();
        choices[0] = "curativo-da-vigia";
        check(Rejects<InvalidOperationException>(() => table.Install(original, choices)),
            "REG-05 autoridade recusa reinstalar pacote depois do início");
        table.Cast("toque-de-fuligem");
        check(table.Game.NumericResults.Single().HealthLost == 5 && table.Game.AbilityEvents.First().Balance.Current == 8,
            "ARQ-15 pacote original usa execução normal e preserva a seleção original");

        string scratch = Path.Combine(Path.GetTempPath(), $"rpgzin-{Guid.NewGuid():N}.xml");
        try
        {
            const string skill = "brasa-alterada-apenas-por-arquivo";
            string change = File.ReadAllText(Content("brasa-de-bancada")).Replace("brasa-imobilizadora", skill);
            File.WriteAllText(scratch, change);
            var experimental = new Table();
            experimental.Install(LoadFile(scratch), skill);
            experimental.Start();

            File.WriteAllText(scratch, change.Replace("power=\"4\"", "power=\"9\"").Replace("roots=\"true\"", "roots=\"false\""));
            experimental.Cast(skill);
            check(experimental.Game.NumericResults.Single().HealthLost == 4 &&
                experimental.Game.View(0, true).actors.Single(a => a.id == 2).rooted &&
                experimental.Game.CooldownRemaining(1, skill) == 2,
                "ARQ-03 arquivo novo compõe dano, raiz e recarga e REG-05 ignora edição do arquivo ativo");

            var next = new Table();
            next.Install(LoadFile(scratch), skill);
            next.Start();
            next.Cast(skill);
            check(next.Game.NumericResults.Single().HealthLost == 9 && !next.Game.View(0, true).actors.Single(a => a.id == 2).rooted &&
                experimental.Game.Replay().NumericResults.Single().HealthLost == 4,
                "REG-05 nova partida lê o arquivo revisado e o diário anterior mantém os dados originais");
        }
        finally { File.Delete(scratch); }

        var malformed = File.ReadAllText(Content("brasa-de-bancada"));
        check(Rejects<FormatException>(() => Parse(malformed.Replace("schema=\"1\"", "schema=\"2\""))) &&
            Rejects<FormatException>(() => Parse(malformed.Replace("<control ", "<desconhecido "))) &&
            Rejects<XmlException>(() => Parse("<!DOCTYPE abilities [<!ENTITY p 'externo'>]><abilities>&p;</abilities>")),
            "ARQ-03 importação rejeita versão, primitiva ou DTD desconhecidos");

        var atomic = new Table();
        atomic.Install(original, "toque-de-fuligem");
        var invalid = Parse(malformed.Replace("cooldown=\"2\"", "cooldown=\"-1\""));
        check(Rejects<ArgumentException>(() => atomic.Install(invalid, "brasa-imobilizadora")),
            "ARQ-03 pacote incompatível falha antes de trocar a seleção");
        atomic.Start();
        atomic.Cast("toque-de-fuligem");
        check(atomic.Game.NumericResults.Single().HealthLost == 5, "ARQ-03 falha de importação preserva configuração anterior");
    }
}
