using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using RPGzin.Core;

static class ProfileTests
{
    internal static void WriteIdentity(string directory)
    {
        var profile = new LocalProfileStore(directory).Open();
        Console.WriteLine(Identity(profile));
    }

    internal static void Run(Action<bool, string> check)
    {
        WithDirectory(directory =>
        {
            var store = new LocalProfileStore(directory);
            var profile = store.Open();
            check(store.Open().Id == profile.Id, "E2 ARQ-12 perfil existe uma vez");
            var character = Sample();
            var saved = store.Update(profile.Revision, data =>
            {
                data.TextScale = 135;
                data.Characters.Add(character);
                data.Characters.Add(Sample());
            });
            var loaded = new LocalProfileStore(directory).Open();
            var hero = loaded.Characters[0];
            check(loaded.TextScale == 135 && saved.Revision == loaded.Revision && loaded.Id == profile.Id
                && hero.Id == character.Id && loaded.Characters[1].Id != hero.Id,
                "E2 PER-01 e ARQ-12 reabertura preserva preferências, revisão e GUIDs distintos");
            check(hero.Name == character.Name && hero.AppearanceId == character.AppearanceId
                && hero.PortraitId == character.PortraitId && hero.RaceId == character.RaceId
                && hero.ClassId == character.ClassId && hero.Level == 4 && hero.Experience == 900
                && hero.Unlocks.SequenceEqual(character.Unlocks) && hero.Inventory["arma"] == 2
                && hero.Loadouts.Single().Bar.SequenceEqual(new[] { "b", "a" })
                && hero.Loadouts.Single().Equipment.SequenceEqual(new[] { "arma" })
                && hero.Loadouts.Single().Abilities.SequenceEqual(new[] { "a", "b" })
                && hero.Loadouts.Single().Talents.SequenceEqual(new[] { "t" }),
                "E2 PER-01 identidade, evolução, inventário e configuração reaparecem");
            check(ChildIdentity(directory) == Identity(loaded), "E2 ARQ-12 mesmo perfil e personagens em outro processo");
            check(Throws(ProfileStorageError.StaleRevision, () => store.Update(profile.Revision, data => data.Characters.Add(character))),
                "E2 ARQ-11 escrita antiga recusada");
            check(Throws(ProfileStorageError.Corrupt, () => store.Update(loaded.Revision, data => data.Characters.Add(hero)))
                && store.Open().Characters.Count == 2, "E2 ARQ-11 GUID repetido é recusado sem perder estado");
        });

        foreach (var damage in new[] { "truncated", "checksum", "version" })
        {
            WithDirectory(directory =>
            {
                var store = new LocalProfileStore(directory);
                var original = store.Open();
                var saved = store.Update(original.Revision, data => data.Characters.Add(Sample()));
                store.Update(saved.Revision, data => data.TextScale = 120);
                string path = Path.Combine(directory, "profile.xml");
                var file = XElement.Load(path);
                if (damage == "truncated") File.WriteAllText(path, "<profileFile");
                else
                {
                    file.SetAttributeValue(damage == "version" ? "schema" : "checksum", "99");
                    file.Save(path);
                }
                byte[] failed = File.ReadAllBytes(path);
                byte[] backup = File.ReadAllBytes(path + ".bak");
                var expected = damage == "version" ? ProfileStorageError.IncompatibleVersion : ProfileStorageError.Corrupt;
                check(Throws(expected, () => store.Open()) &&
                    Throws(expected, () => store.Update(saved.Revision, _ => throw new Exception())) &&
                    failed.SequenceEqual(File.ReadAllBytes(path)), "E2 ARQ-11 preserva original " + damage);
                var restored = store.RestoreBackup();
                check(restored.Id == original.Id && restored.Characters.Single().Id == saved.Characters.Single().Id
                    && File.ReadAllBytes(path + ".bak").SequenceEqual(backup)
                    && File.ReadAllBytes(Directory.GetFiles(directory, "*.rejected-*").Single()).SequenceEqual(failed)
                    && store.Open().Revision == restored.Revision && restored.Revision != saved.Revision,
                    "E2 ARQ-11 restauração explícita conserva original e backup " + damage);
                check(Throws(ProfileStorageError.HealthyFile, () => store.RestoreBackup()),
                    "E2 ARQ-11 restauração repetida preserva perfil saudável " + damage);
            });
        }

        foreach (var point in Enum.GetValues<ProfileWritePoint>())
        {
            WithDirectory(directory =>
            {
                var store = new LocalProfileStore(directory);
                var profile = store.Open();
                var fault = new LocalProfileStore(directory, current =>
                {
                    if (point == current) throw new IOException("interrupted");
                });
                try { fault.Update(profile.Revision, data => data.Characters.Add(Sample())); }
                catch (IOException e) when (e.Message == "interrupted") { }
                int committed = point == ProfileWritePoint.AfterReplace ? 1 : 0;
                check(store.Open().Characters.Count == committed && Directory.GetFiles(directory, "*.tmp-*").Length == 0,
                    "E2 ARQ-11 falha em " + point);
            });
        }

        WithDirectory(directory =>
        {
            var store = new LocalProfileStore(directory);
            var profile = store.Open();
            store.Update(profile.Revision, data => data.TextScale = 130);
            File.Delete(Path.Combine(directory, "profile.xml"));
            check(Throws(ProfileStorageError.RecoveryRequired, () => store.Open()) && store.RestoreBackup().Id == profile.Id,
                "E2 ARQ-11 falta do primário com backup exige restauração");
            Directory.CreateDirectory(Path.Combine(directory, "blocked"));
            var blocked = new LocalProfileStore(directory);
            File.Delete(Path.Combine(directory, "profile.xml"));
            Directory.Move(Path.Combine(directory, "blocked"), Path.Combine(directory, "profile.xml"));
            bool failed = false;
            try { blocked.Open(); } catch (UnauthorizedAccessException) { failed = true; } catch (IOException) { failed = true; }
            check(failed && Directory.Exists(Path.Combine(directory, "profile.xml")),
                "E2 ARQ-11 erro de acesso não vira arquivo ausente");
        });
    }

    internal static void WithDirectory(Action<string> scenario)
    {
        string directory = Path.Combine(Path.GetTempPath(), "rpgzin-e2-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try { scenario(directory); }
        finally { Directory.Delete(directory, recursive: true); }
    }

    static bool Throws(ProfileStorageError error, Action action)
    {
        try { action(); }
        catch (ProfileStorageException e) { return e.Error == error; }
        return false;
    }

    static string ChildIdentity(string directory)
    {
        var info = new ProcessStartInfo(Environment.ProcessPath) { RedirectStandardOutput = true, UseShellExecute = false };
        if (Path.GetFileNameWithoutExtension(info.FileName) == "dotnet")
            info.ArgumentList.Add(Assembly.GetExecutingAssembly().Location);
        info.ArgumentList.Add("--e2-profile-id");
        info.ArgumentList.Add(directory);
        using var child = Process.Start(info);
        string captured = child.StandardOutput.ReadToEnd().Trim();
        child.WaitForExit();
        if (child.ExitCode != 0) throw new Exception("E2 restart failed");
        return captured;
    }

    static string Identity(PlayerProfile profile) =>
        profile.Id + ":" + string.Join(",", profile.Characters.Select(character => character.Id));

    static CharacterProfile Sample()
    {
        var hero = new CharacterProfile
        {
            Id = Guid.NewGuid(), Name = "João e Érica", ClassId = "Warrior", RaceId = "Orc",
            PortraitId = "square", AppearanceId = "plain", Level = 4, Experience = 900
        };
        var loadout = new SavedLoadout { Id = Guid.NewGuid(), RoleId = "Damage", SpecializationId = "arms" };
        loadout.Equipment.Add("arma");
        loadout.Abilities.AddRange(new[] { "a", "b" });
        loadout.Talents.Add("t");
        loadout.Bar.AddRange(new[] { "b", "a" });
        hero.Inventory.Add("arma", 2);
        hero.Unlocks.AddRange(new[] { "a", "b" });
        hero.Loadouts.Add(loadout);
        return hero;
    }
}
