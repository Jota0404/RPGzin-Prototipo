using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using RPGzin.Core;

static class DiagnosticsTests
{
    public static void Run(Action<bool, string> check)
    {
        long now = 0;
        const ulong account = 717171717171;
        const string sensitive = "token-de-sala-fixture";
        var game = new DungeonGame(new SequenceDice(20, 1), timing: new SchedulerTiming(() => now,
            decisionMilliseconds: 10, recordReplay: true));
        var session = new Guid("e9d05ccc-bdcc-47de-84ba-c4edc39b15a5");
        string hash = new string('A', 64);
        game.ConfigureDiagnostics(session, new Version(0, 2, 2), hash, capacity: 4);
        int sequence = 0;

        bool Send(string action, int actor = 0, ulong sender = 0, string choice = null)
        {
            int id = ++sequence;
            return game.Apply(sender, sender == 0, new DungeonCommand { action = action, actor = actor,
                choice = choice, x = 2, y = 1, species = "elfo", sequence = id, revision = game.Revision,
                commandId = $"{sensitive}-{id}" }, out _);
        }

        check(Send("hero", sender: account, choice: "mago") && Send("monster", choice: "lobo") &&
            Send("begin") && Send("combat"), "OBS-01 sessão de diagnóstico acompanha recepções reais");
        check(!Send(sensitive, actor: 1, sender: account, choice: sensitive), "OBS-01 registra rejeição com código fixo");
        now = 10;
        check(game.PollDeadline(game.DeadlineToken), "OBS-01 registra o vencimento real de prazo");

        using var writer = new StringWriter();
        game.ExportDiagnostics(writer);
        string exported = writer.ToString();
        var lines = exported.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var records = lines.Select(line => JsonSerializer.Deserialize<JsonElement>(line)).ToArray();

        check(records.Length == 4 &&
            records.Select(e => e.GetProperty("sequence").GetInt64()).SequenceEqual(new long[] { 3, 4, 5, 6 }) &&
            records.All(e => e.GetProperty("schemaVersion").GetInt32() == 1 &&
                e.GetProperty("buildVersion").GetString() == "0.2.2" &&
                e.GetProperty("contentHash").GetString() == hash.ToLowerInvariant() &&
                e.GetProperty("sessionId").GetString() == session.ToString("N")) &&
            records[0].GetProperty("encounterInstanceId").ValueKind == JsonValueKind.Null &&
            records.Skip(1).All(e => e.GetProperty("encounterInstanceId").GetString() == $"{session:N}:1"),
            "OBS-01 JSON Lines versionado identifica sessão, instância e sequência em retenção limitada");
        check(records[2].GetProperty("level").GetString() == "Warning" &&
            records[2].GetProperty("eventCode").GetString() == "command.rejected" &&
            records[3].GetProperty("eventCode").GetString() == "deadline.expired" &&
            records[3].GetProperty("actorId").GetInt32() == 1 &&
            !exported.Contains(sensitive) && !exported.Contains(account.ToString()) && !exported.Contains("mago"),
            "OBS-01 exportação omite conta, tokens, dados de comando e perfil do jogador");

        using var replayOutput = new StringWriter();
        game.Replay().ExportDiagnostics(replayOutput);
        check(replayOutput.ToString().Length == 0, "OBS-01 diagnóstico e replay usam registros distintos");
    }
}
