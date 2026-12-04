using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace RPGzin.Core
{
    public enum ProfileStorageError { Corrupt, IncompatibleVersion, RecoveryRequired, NoBackup, HealthyFile, StaleRevision }

    public sealed class ProfileStorageException : IOException
    {
        public ProfileStorageError Error { get; }

        internal ProfileStorageException(ProfileStorageError error, Exception inner = null) : base(error.ToString(), inner)
        {
            Error = error;
        }
    }

    public enum ProfileWritePoint { BeforeWrite, AfterFlush, BeforeReplace, AfterReplace }

    public sealed partial class LocalProfileStore
    {
        readonly string directory;
        readonly Action<ProfileWritePoint> writeProbe;
        string Primary => Path.Combine(directory, "profile.xml");
        string Backup => Primary + ".bak";

        public LocalProfileStore(string directory, Action<ProfileWritePoint> writeProbe = null)
        {
            this.directory = Path.GetFullPath(directory);
            this.writeProbe = writeProbe;
        }

        public PlayerProfile Open()
        {
            using var lease = Acquire();
            return RecoverRewards(LoadOrCreate());
        }

        public PlayerProfile Update(Guid expectedRevision, Action<PlayerProfile> edit)
        {
            if (edit == null) throw new ArgumentNullException(nameof(edit));
            using var lease = Acquire();
            var profile = LoadOrCreate();
            if (profile.Revision != expectedRevision) throw new ProfileStorageException(ProfileStorageError.StaleRevision);
            edit(profile);
            Commit(profile);
            return profile;
        }

        internal T WithRevision<T>(Guid expectedRevision, Func<PlayerProfile, T> action)
        {
            using var lease = Acquire();
            var profile = LoadOrCreate();
            if (profile.Revision != expectedRevision) throw new ProfileStorageException(ProfileStorageError.StaleRevision);
            return action(profile);
        }

        public PlayerProfile RestoreBackup()
        {
            using var lease = Acquire();
            PlayerProfile current;
            try { current = Read(Primary); }
            catch (ProfileStorageException) { current = null; }
            if (current != null) throw new ProfileStorageException(ProfileStorageError.HealthyFile);

            var backup = Read(Backup) ?? throw new ProfileStorageException(ProfileStorageError.NoBackup);
            RecoverRewards(backup, commit: false);
            backup.Revision = Guid.NewGuid();
            string preserved = Primary + ".rejected-" + Guid.NewGuid().ToString("N");
            Write(Primary, preserved, "profileFile", ProfileFormat.Write(backup), ProfileFormat.ProfileVersion);
            return backup;
        }

        PlayerProfile LoadOrCreate()
        {
            var existing = Read(Primary);
            if (existing != null) return existing;
            if (Exists(Backup)) throw new ProfileStorageException(ProfileStorageError.RecoveryRequired);
            var profile = new PlayerProfile { Id = Guid.NewGuid(), Revision = Guid.NewGuid() };
            Write(Primary, Backup, "profileFile", ProfileFormat.Write(profile), ProfileFormat.ProfileVersion);
            return profile;
        }

        void Commit(PlayerProfile profile)
        {
            profile.Revision = Guid.NewGuid();
            var payload = ProfileFormat.Write(profile);
            ProfileFormat.Read(payload);
            Write(Primary, Backup, "profileFile", payload, ProfileFormat.ProfileVersion);
        }

        FileStream Acquire()
        {
            Directory.CreateDirectory(directory);
            return new FileStream(Path.Combine(directory, "profile.lock"), FileMode.OpenOrCreate,
                FileAccess.ReadWrite, FileShare.None);
        }

        static PlayerProfile Read(string path) =>
            Read(path, "profileFile", ProfileFormat.Read, ProfileFormat.ProfileVersion, ProfileFormat.ReadLegacy);

        static T Read<T>(string path, string fileType, Func<XElement, T> decode,
            int currentVersion = ProfileFormat.Version, Func<XElement, T> legacyDecode = null) where T : class
        {
            FileStream stream;
            try { stream = File.OpenRead(path); }
            catch (FileNotFoundException) { return null; }

            using (stream)
            {
                try
                {
                    XElement envelope = ProfileFormat.Parse(stream);
                    if (envelope?.Name != fileType || envelope.Attribute("schema") == null) throw ProfileFormat.Invalid();
                    int version = (int)envelope.Attribute("schema");
                    if (version == ProfileFormat.Version && legacyDecode != null) decode = legacyDecode;
                    else if (version != currentVersion) throw new ProfileStorageException(ProfileStorageError.IncompatibleVersion);
                    ProfileFormat.AttributeLeaf(envelope, fileType, "schema", "checksum", "payload");
                    byte[] bytes = Convert.FromBase64String(ProfileFormat.Value(envelope, "payload"));
                    if (ProfileFormat.Hash(bytes) != ProfileFormat.Value(envelope, "checksum")) throw ProfileFormat.Invalid();
                    using var payload = new MemoryStream(bytes);
                    return decode(ProfileFormat.Parse(payload));
                }
                catch (Exception e) when (e is XmlException || e is FormatException || e is OverflowException)
                {
                    throw new ProfileStorageException(ProfileStorageError.Corrupt, e);
                }
            }
        }

        static bool Exists(string path)
        {
            try { using var stream = File.OpenRead(path); return true; }
            catch (FileNotFoundException) { return false; }
        }

        void Write(string path, string backup, string fileType, XElement payload, int version = ProfileFormat.Version)
        {
            byte[] data = Encoding.UTF8.GetBytes(payload.ToString(SaveOptions.DisableFormatting));
            var envelope = new XElement(fileType, new XAttribute("schema", version),
                new XAttribute("checksum", ProfileFormat.Hash(data)),
                new XAttribute("payload", Convert.ToBase64String(data)));
            byte[] bytes = Encoding.UTF8.GetBytes(envelope.ToString(SaveOptions.DisableFormatting));
            string temporary = path + ".tmp-" + Guid.NewGuid().ToString("N");
            try
            {
                writeProbe?.Invoke(ProfileWritePoint.BeforeWrite);
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(flushToDisk: true);
                }
                writeProbe?.Invoke(ProfileWritePoint.AfterFlush);
                if (Read(temporary, fileType, node => node, version) == null) throw ProfileFormat.Invalid();
                writeProbe?.Invoke(ProfileWritePoint.BeforeReplace);
                if (Exists(path))
                    File.Replace(temporary, path, backup);
                else
                    File.Move(temporary, path);
                writeProbe?.Invoke(ProfileWritePoint.AfterReplace);
            }
            finally
            {
                if (File.Exists(temporary)) File.Delete(temporary);
            }
        }
    }
}
