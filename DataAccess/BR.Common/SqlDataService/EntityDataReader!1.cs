using System;
using System.Data;

namespace BR.Common.SqlDataService
{
    public abstract class EntityDataReader<T>
    {
        protected IDataReader reader;

        public EntityDataReader(IDataReader reader)
        {
            this.reader = reader;
            this.ResolveOrdinal();
        }

        public bool GetBool(int ordinal) => 
            (((ordinal != -1) && !this.reader.IsDBNull(ordinal)) ? this.reader.GetBoolean(ordinal) : false);

        public bool GetBool(string ColumnName) => 
            this.GetBool(this.reader.GetOrdinal(ColumnName));

        public byte GetByte(int ordinal) => 
            ((byte)(((ordinal != -1) && !this.reader.IsDBNull(ordinal)) ? this.reader.GetByte(ordinal) : 0));

        public DateTime GetDate(int ordinal) => 
            (((ordinal != -1) && !this.reader.IsDBNull(ordinal)) ? this.reader.GetDateTime(ordinal) : DateTime.MinValue);

        public DateTime GetDate(string ColumnName) => 
            this.GetDate(this.reader.GetOrdinal(ColumnName));

        public decimal GetDecimal(int ordinal) => 
            (((ordinal != -1) && !this.reader.IsDBNull(ordinal)) ? this.reader.GetDecimal(ordinal) : decimal.MinValue);

        public decimal GetDecimal(string ColumnName) => 
            this.GetDecimal(this.reader.GetOrdinal(ColumnName));

        public double GetDouble(int ordinal) => 
            (((ordinal != -1) && !this.reader.IsDBNull(ordinal)) ? this.reader.GetDouble(ordinal) : double.MinValue);

        public double GetDouble(string ColumnName) => 
            this.GetDouble(this.reader.GetOrdinal(ColumnName));

        public float GetFloat(int ordinal) => 
            (((ordinal != -1) && !this.reader.IsDBNull(ordinal)) ? this.reader.GetFloat(ordinal) : float.MinValue);

        public float GetFloat(string ColumnName) => 
            this.GetFloat(this.reader.GetOrdinal(ColumnName));

        public int GetInt(int ordinal) => 
            (((ordinal != -1) && !this.reader.IsDBNull(ordinal)) ? this.reader.GetInt32(ordinal) : -2147483648);

        public int GetInt(string ColumnName) => 
            this.GetInt(this.reader.GetOrdinal(ColumnName));

        public int GetSmallInt(int ordinal) => 
            (((ordinal != -1) && !this.reader.IsDBNull(ordinal)) ? this.reader.GetInt16(ordinal) : -2147483648);

        protected string GetString(int ordinal) => 
            (((ordinal != -1) && !this.reader.IsDBNull(ordinal)) ? this.reader.GetString(ordinal) : string.Empty);

        public string GetString(string ColumnName) => 
            this.GetString(this.reader.GetOrdinal(ColumnName));

        public TimeSpan GetTime(int ordinal) => 
            (((ordinal != -1) && !this.reader.IsDBNull(ordinal)) ? this.reader.GetDateTime(ordinal).TimeOfDay : TimeSpan.MinValue);

        public TimeSpan GetTime(string ColumnName) => 
            this.GetTime(this.reader.GetOrdinal(ColumnName));

        public bool IsEmpty(int ordinal) => 
            ((ordinal == -1) || this.reader.IsDBNull(ordinal));

        public abstract T Read();
        protected abstract void ResolveOrdinal();
    }
}

