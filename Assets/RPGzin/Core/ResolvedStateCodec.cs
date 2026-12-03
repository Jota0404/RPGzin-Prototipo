using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace RPGzin.Core
{
    // The caller supplies the schema type. A payload never supplies CLR names or constructors.
    internal static class ResolvedStateCodec
    {
        internal const int Limit = 16 * 1024 * 1024;
        const int MaxItems = 1000000;
        static readonly Encoding Utf8 = new UTF8Encoding(false, true);
        static readonly Type[] Effects =
        {
            typeof(NumericImpact), typeof(PeriodicDamage), typeof(DestroyTotem), typeof(TurnControl),
            typeof(ForcedStep), typeof(GrantAbsorption), typeof(TurnTaunt), typeof(AdoptStance),
            typeof(GrantRage), typeof(PlaceTotem)
        };

        static readonly Dictionary<Type, FieldInfo[]> cachedFields = new Dictionary<Type, FieldInfo[]>();

        static FieldInfo[] RecordFields(Type type)
        {
            lock (cachedFields)
            {
                if (!cachedFields.TryGetValue(type, out var fields))
                {
                    fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                        .Where(f => type != typeof(DungeonActor) || (f.Name != nameof(DungeonActor.health) &&
                            f.Name != nameof(DungeonActor.rooted) && f.Name != nameof(DungeonActor.movementStepCost)))
                        .OrderBy(f => f.Name, StringComparer.Ordinal).ToArray();
                    cachedFields.Add(type, fields);
                }
                return fields;
            }
        }

        internal static byte[] Pack(Action<BinaryWriter> write)
        {
            using var stream = new MemoryStream();
            using (var writer = new BinaryWriter(stream, Utf8, leaveOpen: true)) write(writer);
            if (stream.Length > Limit) throw new InvalidDataException("Registro de autoridade excede o limite do formato.");
            return stream.ToArray();
        }

        internal static T Unpack<T>(byte[] bytes, Func<BinaryReader, T> read)
        {
            if (bytes == null || bytes.Length > Limit) throw new InvalidDataException("Registro de autoridade inválido.");
            using var stream = new MemoryStream(bytes, writable: false);
            using var reader = new BinaryReader(stream, Utf8);
            try
            {
                var result = read(reader);
                if (stream.Position != stream.Length) throw new InvalidDataException("Dados após o fim do registro.");
                return result;
            }
            catch (Exception e) when (e is EndOfStreamException || e is ArgumentException || e is OverflowException ||
                e is TargetInvocationException || e is FormatException || e is IndexOutOfRangeException)
            {
                throw new InvalidDataException("Registro de autoridade corrompido.", e);
            }
        }

        internal static void Blob(BinaryWriter writer, byte[] bytes)
        {
            writer.Write(bytes.Length);
            writer.Write(bytes);
        }

        internal static byte[] Blob(BinaryReader reader)
        {
            int size = Count(reader, Limit);
            if (size > reader.BaseStream.Length - reader.BaseStream.Position) throw new InvalidDataException("Campo truncado.");
            return reader.ReadBytes(size);
        }

        internal static int Count(BinaryReader reader, int maximum = MaxItems)
        {
            int count = reader.ReadInt32();
            if (count < 0 || count > maximum) throw new InvalidDataException("Contagem inválida.");
            return count;
        }

        static bool Flag(BinaryReader reader) => reader.ReadByte() switch
        {
            0 => false, 1 => true, _ => throw new InvalidDataException("Booleano inválido.")
        };

        internal static byte[] Encode<T>(T value) => Encode(typeof(T), value);
        internal static byte[] Encode(Type type, object value) => Pack(w => Write(w, type, value));
        internal static T Decode<T>(byte[] bytes) => (T)Decode(typeof(T), bytes);
        internal static object Decode(Type type, byte[] bytes)
        {
            var result = Unpack(bytes, r => Read(r, type));
            if (!bytes.SequenceEqual(Encode(type, result))) throw new InvalidDataException("Campo fora da forma canônica.");
            return result;
        }

        static Type Definition(Type type) => type.IsGenericType ? type.GetGenericTypeDefinition() : null;

        static bool Record(Type type) => type.Assembly == typeof(DungeonGame).Assembly ||
            (type.IsValueType && type.FullName.StartsWith("System.ValueTuple`", StringComparison.Ordinal));

        static void Write(BinaryWriter writer, Type type, object value)
        {
            var nullable = Nullable.GetUnderlyingType(type);
            if (!type.IsValueType || nullable != null)
            {
                writer.Write(value != null);
                if (value == null) return;
            }
            if (nullable != null) type = nullable;
            if (type == typeof(bool)) { writer.Write((bool)value); return; }
            if (type == typeof(byte)) { writer.Write((byte)value); return; }
            if (type == typeof(int)) { writer.Write((int)value); return; }
            if (type == typeof(long)) { writer.Write((long)value); return; }
            if (type == typeof(ulong)) { writer.Write((ulong)value); return; }
            if (type == typeof(string)) { Blob(writer, Utf8.GetBytes((string)value)); return; }
            if (type.IsEnum) { writer.Write(Convert.ToInt32(value)); return; }
            if (type == typeof(AbilityEffect))
            {
                type = value.GetType();
                int tag = Array.IndexOf(Effects, type);
                if (tag < 0) throw new InvalidDataException("Efeito sem codec autoritativo.");
                writer.Write(tag);
            }

            if (value is Array array)
            {
                for (int rank = 0; rank < array.Rank; rank++) writer.Write(array.GetLength(rank));
                foreach (object item in array) Write(writer, type.GetElementType(), item);
                return;
            }
            var definition = Definition(type);
            if (definition == typeof(Dictionary<,>))
            {
                var dictionary = (IDictionary)value;
                var types = type.GetGenericArguments();
                var sorted = new List<(byte[] key, object value)>(dictionary.Count);
                foreach (DictionaryEntry item in dictionary) sorted.Add((Encode(types[0], item.Key), item.Value));
                writer.Write(sorted.Count);
                foreach (var item in sorted.OrderBy(e => e.key, BytesComparer.Instance))
                {
                    writer.Write(item.key);
                    Write(writer, types[1], item.value);
                }
                return;
            }
            if (definition == typeof(List<>))
            {
                var list = (IList)value;
                writer.Write(list.Count);
                foreach (object item in list) Write(writer, type.GetGenericArguments()[0], item);
                return;
            }
            if (definition == typeof(HashSet<>))
            {
                var element = type.GetGenericArguments()[0];
                var sorted = ((IEnumerable)value).Cast<object>().Select(v => Encode(element, v))
                    .OrderBy(b => b, BytesComparer.Instance).ToArray();
                writer.Write(sorted.Length);
                foreach (byte[] item in sorted) writer.Write(item);
                return;
            }
            if (!Record(type)) throw new InvalidDataException("Tipo fora do esquema autoritativo: " + type.Name);
            foreach (var field in RecordFields(type)) Write(writer, field.FieldType, field.GetValue(value));
        }

        static object Read(BinaryReader reader, Type type)
        {
            var nullable = Nullable.GetUnderlyingType(type);
            if ((!type.IsValueType || nullable != null) && !Flag(reader)) return null;
            if (nullable != null) type = nullable;
            if (type == typeof(bool)) return Flag(reader);
            if (type == typeof(byte)) return reader.ReadByte();
            if (type == typeof(int)) return reader.ReadInt32();
            if (type == typeof(long)) return reader.ReadInt64();
            if (type == typeof(ulong)) return reader.ReadUInt64();
            if (type == typeof(string)) return Utf8.GetString(Blob(reader));
            if (type.IsEnum)
            {
                var value = Enum.ToObject(type, reader.ReadInt32());
                if (!Enum.IsDefined(type, value)) throw new InvalidDataException("Enum inválido.");
                return value;
            }
            if (type == typeof(AbilityEffect))
            {
                int tag = Count(reader, Effects.Length - 1);
                type = Effects[tag];
            }
            if (type.IsArray) return ReadArray(reader, type);
            var definition = Definition(type);
            if (definition == typeof(Dictionary<,>))
            {
                int count = Count(reader);
                var types = type.GetGenericArguments();
                var dictionary = (IDictionary)Activator.CreateInstance(type);
                for (int i = 0; i < count; i++) dictionary.Add(Read(reader, types[0]), Read(reader, types[1]));
                return dictionary;
            }
            if (definition == typeof(List<>))
            {
                int count = Count(reader);
                var list = (IList)Activator.CreateInstance(type);
                for (int i = 0; i < count; i++) list.Add(Read(reader, type.GetGenericArguments()[0]));
                return list;
            }
            if (definition == typeof(HashSet<>))
            {
                int count = Count(reader);
                var set = Activator.CreateInstance(type);
                var add = type.GetMethod("Add");
                for (int i = 0; i < count; i++)
                    if (!(bool)add.Invoke(set, new[] { Read(reader, type.GetGenericArguments()[0]) }))
                        throw new InvalidDataException("Chave repetida.");
                return set;
            }
            if (!Record(type)) throw new InvalidDataException("Tipo fora do esquema autoritativo: " + type.Name);
            object record = GetRecord(type);
            foreach (var field in RecordFields(type)) field.SetValue(record, Read(reader, field.FieldType));
            return record;
        }

        static Array ReadArray(BinaryReader reader, Type type)
        {
            var element = type.GetElementType();
            if (type.GetArrayRank() == 1)
            {
                int size = Count(reader);
                var items = Array.CreateInstance(element, size);
                for (int i = 0; i < size; i++) items.SetValue(Read(reader, element), i);
                return items;
            }
            if (type.GetArrayRank() != 2) throw new InvalidDataException("Dimensão fora do esquema.");
            int rows = Count(reader, 128), cols = Count(reader, 128);
            var grid = Array.CreateInstance(element, rows, cols);
            for (int row = 0; row < rows; row++)
                for (int col = 0; col < cols; col++) grid.SetValue(Read(reader, element), row, col);
            return grid;
        }

        // Domain records have private immutable fields. Use the Unity-compatible BCL API for
        // this fixed schema and never deserialize objects from a name embedded in the input.
        static object GetRecord(Type type)
        {
#pragma warning disable SYSLIB0050
            return System.Runtime.Serialization.FormatterServices.GetUninitializedObject(type);
#pragma warning restore SYSLIB0050
        }

        sealed class BytesComparer : IComparer<byte[]>
        {
            public static readonly BytesComparer Instance = new BytesComparer();
            public int Compare(byte[] x, byte[] y)
            {
                int limit = Math.Min(x.Length, y.Length);
                for (int i = 0; i < limit; i++)
                    if (x[i] != y[i]) return x[i].CompareTo(y[i]);
                return x.Length.CompareTo(y.Length);
            }
        }
    }
}
