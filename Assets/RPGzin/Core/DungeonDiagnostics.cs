using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RPGzin.Core
{
    public sealed partial class DungeonGame
    {
        sealed class DiagnosticLog
        {
            readonly Guid session;
            readonly Version build;
            readonly string contentHash;
            readonly int capacity;
            readonly Queue<string> entries = new Queue<string>();
            long sequence, encounter;

            public DiagnosticLog(Guid session, Version build, string contentHash, int capacity)
            {
                this.session = session;
                this.build = build;
                this.contentHash = contentHash;
                this.capacity = capacity;
            }

            public void StartEncounter() => encounter++;

            public void Add(string level, string code, int actor)
            {
                // Only validated identifiers and fixed codes are interpolated into JSON.
                var encounterId = encounter == 0 ? "null" :
                    FormattableString.Invariant($"\"{session:N}:{encounter}\"");
                var entry = FormattableString.Invariant(
                    $"{{\"schemaVersion\":1,\"buildVersion\":\"{build}\",\"contentHash\":\"{contentHash}\",\"level\":\"{level}\",\"sequence\":{++sequence},\"sessionId\":\"{session:N}\",\"encounterInstanceId\":{encounterId},\"actorId\":{actor},\"eventCode\":\"{code}\"}}");
                if (entries.Count == capacity) entries.Dequeue();
                entries.Enqueue(entry);
            }

            public string[] Snapshot() => entries.ToArray();
        }

        DiagnosticLog diagnostics;

        // Diagnostic IDs are independent from accounts, transport sessions and the replay.
        public void ConfigureDiagnostics(Guid diagnosticSession, Version build, string contentHash, int capacity = 256)
        {
            if (diagnosticSession == Guid.Empty || build == null || contentHash == null ||
                contentHash.Length != 64 || !contentHash.All(Uri.IsHexDigit) || capacity < 1 || capacity > 4096)
                throw new ArgumentException("Configuração de diagnóstico inválida.");
            lock (commandLock)
            {
                if (phase != "preparação" || diagnostics != null)
                    throw new InvalidOperationException("Configure o diagnóstico uma vez durante a preparação.");
                diagnostics = new DiagnosticLog(diagnosticSession, build, contentHash.ToLowerInvariant(), capacity);
            }
        }

        // Host export only. Capture under the lock and write without blocking game receipts.
        public void ExportDiagnostics(TextWriter destination)
        {
            if (destination == null) throw new ArgumentNullException(nameof(destination));
            string[] records;
            lock (commandLock) records = diagnostics?.Snapshot() ?? Array.Empty<string>();
            foreach (var record in records)
            {
                destination.Write(record);
                destination.Write('\n');
            }
        }
    }
}
