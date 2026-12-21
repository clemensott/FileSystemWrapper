using System.Collections.Generic;
using System.Data.Common;

namespace FileSystemCommon.Services.Database;

static class SqlDatabaseExtensions
{
    extension(DbDataReader reader)
    {
        public bool? GetBooleanFromNullableLong(string name)
        {
            int ordinal = reader.GetOrdinal(name);
            if (reader.IsDBNull(ordinal))
            {
                return null;
            }

            return reader.GetInt64(ordinal) == 1L;
        }

        public long GetInt64(string name)
        {
            return reader.GetInt64(reader.GetOrdinal(name));
        }

        public long? GetInt64Nullable(string name)
        {
            int ordinal = reader.GetOrdinal(name);
            if (reader.IsDBNull(ordinal))
            {
                return null;
            }

            return reader.GetInt64(reader.GetOrdinal(name));
        }

        public string GetString(string name)
        {
            return reader.GetString(reader.GetOrdinal(name));
        }

        public string? GetStringNullable(string name)
        {
            int ordinal = reader.GetOrdinal(name);
            return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
        }
    }

    public static KeyValuePair<string, object?> CreateParam(string key, object? value)
    {
        return new KeyValuePair<string, object?>(key, value);
    }

    public static long? ToNullableLong(bool? value)
    {
        if (value.HasValue)
        {
            return value.Value ? 1L : 0L;
        }

        return null;
    }
}