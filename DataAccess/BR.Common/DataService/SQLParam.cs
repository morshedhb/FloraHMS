using System.Data;

namespace BR.Common.DataService
{
    public class SQLParam
    {
        private string _name;
        private object _value;
        private ParameterDirection _dir;
        private SqlDbType _dbType;
        private int _size;
        private int _decimalPlace;

        public SQLParam(string name, object val)
        {
            this._name = name;
            this._value = val;
            this._dir = ParameterDirection.Input;
        }

        public SQLParam(string name, object val, ParameterDirection dir)
        {
            this._name = name;
            this._value = val;
            this._dir = dir;
        }

        public SQLParam(string name, object val, SqlDbType dbType)
        {
            this._name = name;
            this._value = val;
            this._dir = ParameterDirection.Input;
            this._dbType = dbType;
        }

        public SQLParam(string name, object val, ParameterDirection dir, SqlDbType dbType)
        {
            this._name = name;
            this._value = val;
            this._dir = dir;
            this._dbType = dbType;
        }

        public SQLParam(string name, object val, ParameterDirection dir, SqlDbType dbType, int size)
        {
            this._name = name;
            this._value = val;
            this._dir = dir;
            this._dbType = dbType;
            this._size = size;
        }

        public SQLParam(string name, object val, ParameterDirection dir, SqlDbType dbType, int size, int decimalPlace)
        {
            this._name = name;
            this._value = val;
            this._dir = dir;
            this._dbType = dbType;
            this._size = size;
            this._decimalPlace = decimalPlace;
        }

        public override string ToString() =>
            $"SQLParam(Name:'{this._name}', Value:'{this._value}', Direction:{this._dir}, sqlDataType:{this._dbType})";

        public string Name // { get; set; }
        {
            get => this._name;
            set => this._name = value;
        }

        public object Value //{ get; set; }
        {
            get => this._value;
            set => this._value = value;
        }

        public SqlDbType Type //{ get; set; }
        {
            get => this._dbType;
            set => this._dbType = value;
        }

        public ParameterDirection Direction //{ get; set; }
        {
            get => this._dir;
            set => this._dir = value;
        }

        public int Size //{ get; set; }
        {
            get => this._size;
            set => this._size = value;
        }

		public int DecimalPlace //{ get; set; }
		{
			get => this._decimalPlace;
			set => this._decimalPlace = value;
		}


	}
}

