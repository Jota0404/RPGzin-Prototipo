using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using RPGzin.Core;
using RPGzin.Lab;
using RPGzin.Preparation;

static class PreparationTests
{
    internal const string Arms = "corte-do-braseiro";
    internal const string Taunt = "desafiar-da-vigia";
    internal const string Defense = "defesa-da-vigia";

    internal static PreparationCatalog Catalog()
    {
        using var source = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Content", "brasas-da-vigia.xml"));
        return new PreparationCatalog(E1AbilityPackage.Read(source));
    }

    internal static void Run(Action<bool, string> check)
    {
        var localePath = Path.Combine(AppContext.BaseDirectory, "Content", "e2-pt-BR.xml");
        using var resource = File.OpenRead(localePath);
        var fallback = new E2Text(resource, "en");
        resource.Position = 0;
        var pseudo = new E2Text(resource, "qps-ploc");
        check(fallback.Get("prep.ready") == "Ficha confirmada" && fallback.Get("unknown.test") == "[unknown.test]",
            "E2 LOC-01/02 fallback PT-BR e diagnóstico de chave ausente");
        check(pseudo.Get("prep.ready").Length > fallback.Get("prep.ready").Length &&
            Enum.GetNames<PreparationIssue>().All(issue => fallback.Has("issue." + issue)) &&
            Enum.GetNames<ProfileStorageError>().All(error => fallback.Has("error." + error)),
            "E2 LOC-01/02 pseudolocalização e chaves de feedback");
        ProfileTests.WithDirectory(directory =>
        {
            var store = new LocalProfileStore(directory);
            var profile = store.Update(store.Open().Revision, data =>
            {
                var hero = new CharacterProfile { Id = Guid.NewGuid(), Name = "Ficha v1", ClassId = "Warrior", RaceId = "Human" };
                var config = new SavedLoadout { Id = Guid.NewGuid(), RoleId = "Tank", SpecializationId = "protection" };
                Configure(config, E1Gear.WeaponAndShield, Defense, Taunt);
                hero.Loadouts.Add(config);
                data.Characters.Add(hero);
            });
            string path = Path.Combine(directory, "profile.xml");
            var envelope = XElement.Load(path);
            var old = XElement.Parse(Encoding.UTF8.GetString(Convert.FromBase64String((string)envelope.Attribute("payload"))));
            old.Attribute("activeCharacter").Remove();
            old.Element("character").Attribute("activeLoadout").Remove();
            byte[] legacy = Encoding.UTF8.GetBytes(old.ToString(SaveOptions.DisableFormatting));
            envelope.SetAttributeValue("schema", 1);
            envelope.SetAttributeValue("checksum", Convert.ToHexString(SHA256.HashData(legacy)).ToLowerInvariant());
            envelope.SetAttributeValue("payload", Convert.ToBase64String(legacy));
            envelope.Save(path);
            byte[] original = File.ReadAllBytes(path);

            var hero = profile.Characters.Single();
            var prep = new CharacterPreparation(store, Catalog());
            prep.Select(hero.Id);
            check(store.Open().ActiveCharacterId == hero.Id && prep.Draft.RoleId == "Tank" &&
                prep.Draft.Bar.SequenceEqual(new[] { Defense, Taunt }) && File.ReadAllBytes(path).SequenceEqual(original),
                "E2 ARQ-11 perfil v1 reabre em Proteção com os dados originais intactos");
            prep.Save();
            check((int)XElement.Load(path).Attribute("schema") == 2 &&
                File.ReadAllBytes(path + ".bak").SequenceEqual(original),
                "E2 ARQ-11 salvar após migração grava v2 e mantém v1 no backup");
        });

        ProfileTests.WithDirectory(directory =>
        {
            var store = new LocalProfileStore(directory);
            var catalog = Catalog();
            var id = Guid.NewGuid();
            var profile = store.Update(store.Open().Revision, data => data.Characters.Add(new CharacterProfile
            {
                Id = id, Name = "Guerreiro", ClassId = "Warrior", RaceId = "Human"
            }));
            var preparation = new CharacterPreparation(store, catalog);
            preparation.Select(id, E1Role.Damage);
            preparation.Edit(config => Configure(config, E1Gear.TwoHandedWeapon, Arms));
            check(!preparation.Confirm() && CannotStart(preparation) &&
                preparation.Issues().Any(item => item.Issue == PreparationIssue.UnownedEquipment) &&
                preparation.Issues().Any(item => item.Issue == PreparationIssue.LockedAbility),
                "E2 PER-03/04 recusa ficha sem posse e informa os requisitos");
            preparation.Select(id, E1Role.Tank);
            check(store.Open().Characters.Single().Inventory.Count == 0 &&
                store.Open().Characters.Single().Unlocks.Count == 0, "E2 PER-04 trocar função não concede nada");
            profile = store.Update(profile.Revision, data =>
            {
                catalog.InstallWarriorFixture(data.Characters.Single());
                catalog.InstallWarriorFixture(data.Characters.Single());
            });
            var grants = profile.Characters.Single();
            check(grants.Inventory.Count == 2 && grants.Inventory.Values.All(value => value == 1) &&
                grants.Unlocks.Count == grants.Unlocks.Distinct().Count(), "E2 PER-04 importação explícita da bancada é idempotente");

            preparation.Select(id, E1Role.Damage);
            preparation.Edit(config => Configure(config, E1Gear.TwoHandedWeapon, Arms));
            preparation.Save();
            Guid armsId = preparation.Draft.Id;
            check(preparation.Confirm(), "E2 PER-03 confirma Armas validado pelo pacote");
            var arms = preparation.Start(snapshot => snapshot);
            check(arms.CharacterId == id && arms.ProfileId == profile.Id && arms.LoadoutId == armsId &&
                arms.Sheet.Role == E1Role.Damage && arms.Bar.SequenceEqual(new[] { Arms }),
                "E2 PER-02 usa a configuração Armas confirmada");

            preparation.Select(id, E1Role.Tank);
            preparation.Edit(config => Configure(config, E1Gear.WeaponAndShield, Taunt, Defense));
            preparation.Edit(config => config.Bar.Reverse());
            preparation.Save();
            var tankId = preparation.Draft.Id;
            var reopened = new CharacterPreparation(new LocalProfileStore(directory), catalog);
            reopened.Select(id, E1Role.Tank, tankId);
            check(reopened.Confirm(), "E2 PER-02 restaura configuração Proteção após reabertura");
            var tank = reopened.Start(snapshot => snapshot);
            check(tank.CharacterId == arms.CharacterId && tank.ProfileId == arms.ProfileId &&
                tank.Sheet.Gear == E1Gear.WeaponAndShield && tank.Bar.SequenceEqual(new[] { Defense, Taunt }) &&
                store.Open().Characters.Single().Inventory.SequenceEqual(grants.Inventory),
                "E2 PER-02 mesmo guerreiro em Proteção, barra ordenada e inventário preservado");

            foreach (var snapshot in new[] { arms, tank })
            {
                var session = new E1LabSession(() => 0, snapshot, catalog.Package);
                int hero = session.UnitFor(2);
                check(session.Board.phase == "exploração" &&
                    session.Game.TryGetPlayableProfile(hero, out var installed) && installed.Role == snapshot.Sheet.Role &&
                    installed.Race == snapshot.Sheet.Race && installed.Gear == snapshot.Sheet.Gear &&
                    snapshot.Bar.All(id => session.Game.TryGetInstalledAbility(hero, id, out _)) &&
                    !session.Game.TryGetInstalledAbility(hero, snapshot.Sheet.Role == E1Role.Tank ? Arms : Taunt, out _),
                    "E2 PER-03 início instala exatamente a ficha confirmada e abre exploração");
                check(!session.Send(99, new DungeonCommand { action = "move", actor = hero, x = 2, y = 3 }, out _) &&
                    session.Send(2, new DungeonCommand { action = "move", actor = hero, x = 2, y = 3 }, out _) &&
                    store.Open().Characters.Single().Id == snapshot.CharacterId,
                    "E2 ARQ-12 remetente temporário não recria a identidade persistente");
                check(session.Send(0, new DungeonCommand { action = "combat" }, out _) && session.Board.phase == "combate",
                    "E2 PER-03 sem sinalização, a autoridade inicia combate pelas regras da mesa");
            }

            reopened.Select(id, E1Role.Tank, newLoadout: true);
            reopened.Edit(config => Configure(config, E1Gear.WeaponAndShield, Taunt));
            reopened.Save();
            Guid secondTank = reopened.Draft.Id;
            reopened.Select(id, E1Role.Tank, tankId);
            check(secondTank != tankId && reopened.Draft.Bar.SequenceEqual(new[] { Defense, Taunt }) &&
                store.Open().Characters.Single().Loadouts.Count(loadout => loadout.RoleId == "Tank") == 2,
                "E2 PER-02 duas configurações salvas na mesma função preservam a barra anterior");

            var resumed = new CharacterPreparation(new LocalProfileStore(directory), catalog);
            resumed.Select(id);
            check(resumed.Draft.Id == secondTank && resumed.Draft.RoleId == "Tank" &&
                resumed.Draft.Equipment.SequenceEqual(new[] { "WeaponAndShield" }) &&
                resumed.Draft.Abilities.SequenceEqual(new[] { Taunt }),
                "E2 PER-02 retomada seleciona a última ficha salva, com função e equipamento");
            reopened.Select(id, E1Role.Tank, tankId);
            reopened.Save();
            resumed.Select(id);
            check(resumed.Draft.Id == tankId && resumed.Draft.Bar.SequenceEqual(new[] { Defense, Taunt }),
                "E2 PER-02 salvar uma ficha anterior a torna a escolha da próxima abertura");

            foreach (Action<SavedLoadout> edit in new Action<SavedLoadout>[]
            {
                config => config.Equipment.Clear(), config => config.Abilities.Clear(), config => config.Bar.Reverse(),
                config => config.RoleId = "Damage", config => config.SpecializationId = "arms",
                config => config.Talents.Add("future")
            })
            {
                reopened.Select(id, E1Role.Tank, tankId);
                if (!reopened.Confirm()) throw new Exception("E2 fixture not valid");
                reopened.Edit(edit);
                check(!reopened.IsReady && CannotStart(reopened), "E2 PER-03 edição de configuração cancela a confirmação");
            }

            reopened.Select(id, E1Role.Tank, tankId);
            reopened.Confirm();
            store.Update(store.Open().Revision, data => data.Characters.Single().Inventory.Remove("WeaponAndShield"));
            try { reopened.Start<bool>(_ => throw new Exception("stale snapshot launched")); }
            catch (ProfileStorageException failure) when (failure.Error == ProfileStorageError.StaleRevision) { }
            check(!reopened.IsReady && CannotStart(reopened), "E2 PER-03 escrita concorrente impede início antigo");

            reopened.Select(id, E1Role.Tank, tankId);
            reopened.Edit(config => Configure(config, E1Gear.WeaponAndShield, Arms));
            check(reopened.Issues().Any(issue => issue.Issue == PreparationIssue.IncompatibleSelection),
                "E2 REG-01 E1 recusa habilidade de Armas em Proteção");
            reopened.Edit(config => Configure(config, E1Gear.WeaponAndShield, "removed"));
            check(reopened.Issues().Any(issue => issue.Issue == PreparationIssue.UnknownAbility && issue.ContentId == "removed"),
                "E2 PER-04 identifica ID de habilidade não instalada");
        });
    }

    internal static void Configure(SavedLoadout config, E1Gear gear, params string[] abilities)
    {
        config.Equipment.Clear();
        config.Equipment.Add(gear.ToString());
        config.Abilities.Clear();
        config.Abilities.AddRange(abilities);
        config.Bar.Clear();
        config.Bar.AddRange(abilities);
    }

    static bool CannotStart(CharacterPreparation preparation)
    {
        try { preparation.Start(snapshot => snapshot); }
        catch (InvalidOperationException) { return true; }
        return false;
    }
}
