using System;
using System.Collections.Generic;
//using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;
using Oracle.ManagedDataAccess.Client;
//using static System.Net.Mime.MediaTypeNames;

namespace BR.Common.DataService
{
	public class DbAgent : IDisposable
	{
		public string ConnectionString;
		private string ConnectionStringName;
		public DbConnection objSqlConnection;
		private DbCommand objSqlCommand;
		private DbTransaction objSqlTransaction;



		private OracleConnection ora_con;
		private OracleTransaction ora_transactrion;
		private OracleCommand ora_comm;



		class optionClass
		{
			public string KeyName { get; set; } = "";
			public string KeyValue { get; set; } = "";
		}
		private List<optionClass> optionList = new List<optionClass>();


		public Dictionary<string, string> dbOptions
		{
			set
			{
				optionList = new List<optionClass>();
				if (value != null)
				{
					foreach (var p in value)
					{
						optionClass a = new optionClass();
						a.KeyName = p.Key;
						a.KeyValue = p.Value;

						optionList.Add(a);
					}
				}

			}
		}




		public DbAgent()
		{
			this.ConnectionString = "";
			this.ConnectionStringName = "ConnectionString";
			try
			{
				//this.ConnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
				this.objSqlConnection = this.CreateConnection("ConnectionString");
				this.objSqlCommand = this.objSqlConnection.CreateCommand();
			}
			catch (DbException)
			{
				throw new Exception("An exception has occured while creating the connection. Please check Connection String settings in the web.config file.");
			}
		}

		public DbAgent(string connectionStringName)
		{
			this.ConnectionString = "";
			this.ConnectionStringName = "ConnectionString";
			this.ConnectionStringName = connectionStringName;
			//this.ConnectionString = ConfigurationManager.ConnectionStrings[connectionStringName].ConnectionString;
			try
			{
				this.objSqlConnection = this.CreateConnection(connectionStringName);
				this.objSqlCommand = this.objSqlConnection.CreateCommand();
			}
			catch (DbException)
			{
				throw new Exception("An exception has occured while creating the connection. Please check Connection String settings in the web.config file.");
			}
		}
		public DbAgent(string connectionStringName, Dictionary<string, string> _options)
		{
			optionList = new List<optionClass>();
			this.ConnectionString = "";
			this.ConnectionStringName = "ConnectionString";
			this.ConnectionStringName = connectionStringName;
			//this.ConnectionString = ConfigurationManager.ConnectionStrings[connectionStringName].ConnectionString;
			try
			{
				this.objSqlConnection = this.CreateConnection(connectionStringName);
				this.objSqlCommand = this.objSqlConnection.CreateCommand();

				if (_options != null)
				{
					foreach (var p in _options)
					{
						optionClass a = new optionClass();
						a.KeyName = p.Key;
						a.KeyValue = p.Value;

						optionList.Add(a);
					}
				}

			}
			catch (DbException)
			{
				throw new Exception("An exception has occured while creating the connection. Please check Connection String settings in the web.config file.");
			}
		}

		public DbAgent(string connectionString, string providerName)
		{
			this.ConnectionString = "";
			this.ConnectionStringName = "ConnectionString";
			try
			{
				this.objSqlConnection = this.CreateConnection(connectionString, providerName);
				this.objSqlCommand = this.objSqlConnection.CreateCommand();
				this.ConnectionString = connectionString;

				if (providerName == "Oracle.ManagedDataAccess.Client")
				{
					ora_con = new OracleConnection(this.ConnectionString);
					ora_comm = ora_con.CreateCommand();
				}
			}
			catch (DbException)
			{
				throw new Exception("An exception has occured while creating the connection. Please check Connection String settings in the web.config file.");
			}
		}
		public DbAgent(string connectionString, string providerName, Dictionary<string, string> _options)
		{
			optionList = new List<optionClass>();
			this.ConnectionString = "";
			this.ConnectionStringName = "ConnectionString";
			try
			{
				this.objSqlConnection = this.CreateConnection(connectionString, providerName);
				this.objSqlCommand = this.objSqlConnection.CreateCommand();
				this.ConnectionString = connectionString;

				if (providerName == "Oracle.ManagedDataAccess.Client")
				{
					ora_con = new OracleConnection(this.ConnectionString);
					ora_comm = ora_con.CreateCommand();
				}

				if (_options != null)
				{
					foreach (var p in _options)
					{
						optionClass a = new optionClass();
						a.KeyName = p.Key;
						a.KeyValue = p.Value;

						optionList.Add(a);
					}
				}

			}
			catch (DbException)
			{
				throw new Exception("An exception has occured while creating the connection. Please check Connection String settings in the web.config file.");
			}
		}



		#region private Method

		private void _checkConnection()
		{
			if (this.objSqlConnection.State != ConnectionState.Open)
			{
				this.objSqlConnection.Open();
			}
		}
		private void _checkConnection_Ora()
		{
			if (this.ora_con.State != ConnectionState.Open)
			{
				this.ora_con.Open();
			}
		}

		private void _close()
		{
			try
			{
				if (!ReferenceEquals(this.objSqlCommand, null))
				{
					this.objSqlCommand.Dispose();
					this.objSqlCommand = null;
				}
				if (!ReferenceEquals(this.objSqlTransaction, null))
				{
					this.objSqlTransaction.Dispose();
					this.objSqlTransaction = null;
				}
				if (!ReferenceEquals(this.objSqlConnection, null))
				{
					if (this.objSqlConnection.State != ConnectionState.Closed)
					{
						this.objSqlConnection.Close();
					}
					this.objSqlConnection.Dispose();
					this.objSqlConnection = null;
				}


				if (!ReferenceEquals(this.ora_transactrion, null))
				{
					this.ora_transactrion.Dispose();
					this.ora_transactrion = null;
				}
				if (!ReferenceEquals(this.ora_con, null))
				{
					if (this.ora_con.State != ConnectionState.Closed)
					{
						this.ora_con.Close();
					}
					this.ora_con.Dispose();
					this.ora_con = null;
				}

			}
			catch
			{
			}
		}

		private void _executeNonQuery()
		{
			this._checkConnection();
			this.objSqlCommand.ExecuteNonQuery();
			if (ReferenceEquals(this.objSqlTransaction, null))
			{
				this.objSqlConnection.Close();
			}
		}

		private int _executeNonQueryReturnInt()
		{
			this._checkConnection();
			int num = this.objSqlCommand.ExecuteNonQuery();
			if (ReferenceEquals(this.objSqlTransaction, null))
			{
				this.objSqlConnection.Close();
			}
			return num;
		}

		private DbDataReader _getDataReader()
		{
			try
			{
				this._checkConnection();
				return (ReferenceEquals(this.objSqlTransaction, null) ? this.objSqlCommand.ExecuteReader(CommandBehavior.CloseConnection) : this.objSqlCommand.ExecuteReader());
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return null;
		}

		private object _getScalarObject()
		{
			object obj2 = null;
			object obj3;
			this._checkConnection();
			if (!ReferenceEquals(this.objSqlTransaction, null))
			{
				obj3 = this.objSqlCommand.ExecuteScalar();
			}
			else
			{
				obj2 = this.objSqlCommand.ExecuteScalar();
				this._close();
				obj3 = obj2;
			}
			return obj3;
		}

		private void _makeSqlCommand(string SQL)
		{
			//if ((!SQL.ToUpper().Contains("INSERT INTO") && (!SQL.ToUpper().Contains("UPDATE ") && (!SQL.ToUpper().Contains("DELETE ") && (!SQL.ToUpper().Contains("DROP ") && (!SQL.ToUpper().Contains("TRUNCATE ") && !SQL.ToUpper().Contains("ALTER ")))))) && !SQL.ToUpper().Contains("CREATE "))
			if ((!SQL.ToUpper().Contains("INSERT INTO") && ((!SQL.ToUpper().Contains("DELETE ") && (!SQL.ToUpper().Contains("DROP ") && (!SQL.ToUpper().Contains("TRUNCATE ") && !SQL.ToUpper().Contains("ALTER ")))))) && !SQL.ToUpper().Contains("CREATE "))
			{
				SQL = SQL.Replace("INPUT INTO", "INSERT INTO");
				SQL = SQL.Replace("DEL INTO", "DELETE");
				SQL = SQL.Replace("UPD INTO", "UPDATE");
				SQL = SQL.Replace("NEW INTO", "CREATE");
				SQL = SQL.Replace("ALT INTO", "ALTER");
				SQL = SQL.Replace("DRP INTO", "DROP");

				if (ReferenceEquals(this.objSqlConnection, null))
				{
					this.objSqlConnection = this.CreateConnection("ConnectionString");
				}
				if (ReferenceEquals(this.objSqlCommand, null))
				{
					this.objSqlCommand = this.objSqlConnection.CreateCommand();
				}
				this.objSqlCommand.CommandText = SQL.Trim();
				this.objSqlCommand.CommandType = (SQL.Trim().IndexOf(" ") > -1) ? CommandType.Text : CommandType.StoredProcedure;
				if (!ReferenceEquals(this.objSqlTransaction, null))
				{
					this.objSqlCommand.Transaction = this.objSqlTransaction;
				}
				this.objSqlCommand.Parameters.Clear();
			}
		}

		private void _makeSqlCommand(string SQL, List<DBParam> param)
		{
			//if ((!SQL.ToUpper().Contains("INSERT INTO") && (!SQL.ToUpper().Contains("UPDATE ") && (!SQL.ToUpper().Contains("DELETE ") && (!SQL.ToUpper().Contains("DROP ") && (!SQL.ToUpper().Contains("TRUNCATE ") && !SQL.ToUpper().Contains("ALTER ")))))) && !SQL.ToUpper().Contains("CREATE "))
			if ((!SQL.ToUpper().Contains("INSERT INTO") && ((!SQL.ToUpper().Contains("DELETE ") && (!SQL.ToUpper().Contains("DROP ") && (!SQL.ToUpper().Contains("TRUNCATE ") && !SQL.ToUpper().Contains("ALTER ")))))) && !SQL.ToUpper().Contains("CREATE "))
			{
				SQL = SQL.Replace("INPUT INTO", "INSERT INTO");
				SQL = SQL.Replace("DEL INTO", "DELETE");
				SQL = SQL.Replace("UPD INTO", "UPDATE");
				SQL = SQL.Replace("NEW INTO", "CREATE");
				SQL = SQL.Replace("ALT INTO", "ALTER");
				SQL = SQL.Replace("DRP INTO", "DROP");

				if (ReferenceEquals(this.objSqlConnection, null))
				{
					this.objSqlConnection = this.CreateConnection("ConnectionString");
				}
				if (ReferenceEquals(this.objSqlCommand, null))
				{
					this.objSqlCommand = this.objSqlConnection.CreateCommand();
				}
				this.objSqlCommand.CommandText = SQL.Trim();
				this.objSqlCommand.CommandType = (SQL.Trim().IndexOf(" ") > -1) ? CommandType.Text : CommandType.StoredProcedure;
				if (!ReferenceEquals(this.objSqlTransaction, null))
				{
					this.objSqlCommand.Transaction = this.objSqlTransaction;
				}
				this.objSqlCommand.Parameters.Clear();
				bool flag = !ReferenceEquals(param, null);
				if (flag)
				{
					using (List<DBParam>.Enumerator enumerator = param.GetEnumerator())
					{
						while (true)
						{
							flag = enumerator.MoveNext();
							if (!flag)
							{
								break;
							}
							DBParam current = enumerator.Current;
							IDbDataParameter parameter = this.objSqlCommand.CreateParameter();
							parameter.Direction = current.Direction;
							parameter.ParameterName = current.Name;
							parameter.Value = current.Value;
							parameter.DbType = current.Type;
							parameter.Size = current.Size;
							if (current.Type == DbType.Decimal)
							{
								parameter.Precision = Convert.ToByte(current.Size);
								parameter.Scale = Convert.ToByte(current.DecimalPlace);
							}
							this.objSqlCommand.Parameters.Add(parameter);
						}
					}
				}
			}
		}

		private void _makeSqlCommand(string SQL, List<SQLParam> param)
		{
			//if ((!SQL.ToUpper().Contains("INSERT INTO") && (!SQL.ToUpper().Contains("UPDATE ") && (!SQL.ToUpper().Contains("DELETE ") && (!SQL.ToUpper().Contains("DROP ") && (!SQL.ToUpper().Contains("TRUNCATE ") && !SQL.ToUpper().Contains("ALTER ")))))) && !SQL.ToUpper().Contains("CREATE "))
			if ((!SQL.ToUpper().Contains("INSERT INTO") && ((!SQL.ToUpper().Contains("DELETE ") && (!SQL.ToUpper().Contains("DROP ") && (!SQL.ToUpper().Contains("TRUNCATE ") && !SQL.ToUpper().Contains("ALTER ")))))) && !SQL.ToUpper().Contains("CREATE "))
			{
				SQL = SQL.Replace("INPUT INTO", "INSERT INTO");
				SQL = SQL.Replace("DEL INTO", "DELETE");
				SQL = SQL.Replace("UPD INTO", "UPDATE");
				SQL = SQL.Replace("NEW INTO", "CREATE");
				SQL = SQL.Replace("ALT INTO", "ALTER");
				SQL = SQL.Replace("DRP INTO", "DROP");

				if (ReferenceEquals(this.objSqlConnection, null))
				{
					this.objSqlConnection = this.CreateConnection("ConnectionString");
				}
				if (ReferenceEquals(this.objSqlCommand, null))
				{
					this.objSqlCommand = this.objSqlConnection.CreateCommand();
				}
				this.objSqlCommand.CommandText = SQL.Trim();
				this.objSqlCommand.CommandType = (SQL.Trim().IndexOf(" ") > -1) ? CommandType.Text : CommandType.StoredProcedure;
				if (!ReferenceEquals(this.objSqlTransaction, null))
				{
					this.objSqlCommand.Transaction = this.objSqlTransaction;
				}
				this.objSqlCommand.Parameters.Clear();

				#region comment
				bool flag = !ReferenceEquals(param, null);
				if (flag)
				{
					using (List<SQLParam>.Enumerator enumerator = param.GetEnumerator())
					{
						while (true)
						{
							flag = enumerator.MoveNext();
							if (!flag)
							{
								break;
							}
							SQLParam current = enumerator.Current;
							DbParameter parameter = this.objSqlCommand.CreateParameter();

							parameter.ParameterName = current.Name;
							parameter.DbType = getDbType(current.Type);//this line activated at 09-11-2020 for solving an issue of DMC Update SP Execution
																	   //parameter.Value = current.Value ?? DBNull.Value;
							if (Convert.ToString(current.Value) == "NULL" ||
								Convert.ToString(current.Value).Length <= 0 || current.Value == null)
							{
								parameter.Value = DBNull.Value;
							}
							else
							{
								parameter.Value = current.Value;
							}
							parameter.Direction = current.Direction;
							if (parameter.Direction == ParameterDirection.Output ||
								parameter.Direction == ParameterDirection.InputOutput)
							{
								if (current.Type == SqlDbType.Decimal)
								{
									parameter.Size = current.Size;
									parameter.Precision = (byte)current.Size;
									parameter.Scale = (byte)current.DecimalPlace;
								}
								else
								{
									parameter.Size = 5000;
								}
							}
							else
							{
								parameter.Size = current.Size;
							}

							//if (this.objSqlConnection.GetType().Name.ToUpper() == "ORACLECONNECTION")
							//{
							//    if (current.Type == SqlDbType.Xml)
							//    {
							//        parameter.DbType = (DbType)OracleDbType.XmlType;
							//    }
							//}


							this.objSqlCommand.Parameters.Add(parameter);
						}
					}
				}

				#endregion

				//foreach (SQLParam p in param)
				//{
				//    DbParameter parameter = this.objSqlCommand.CreateParameter();
				//    parameter.ParameterName = p.Name;
				//    parameter.Value = p.Value ?? DBNull.Value;
				//    parameter.Direction = p.Direction;
				//    parameter.Size = p.Size;
				//    this.objSqlCommand.Parameters.Add(parameter);
				//}


			}
		}


		private DbType getDbType(SqlDbType sqlDbType)
		{
			DbType rv = DbType.String;

			if (sqlDbType == SqlDbType.BigInt)
			{
				rv = DbType.Int64;
			}
			else if (sqlDbType == SqlDbType.Structured)
			{
				rv = DbType.Object;
			}
			else if (sqlDbType == SqlDbType.Int)
			{
				rv = DbType.Int32;
			}
			else if (sqlDbType == SqlDbType.SmallInt)
			{
				rv = DbType.Int16;
			}
			else if (sqlDbType == SqlDbType.TinyInt)
			{
				rv = DbType.Int16;
			}
			else if (sqlDbType == SqlDbType.Char || sqlDbType == SqlDbType.NChar || sqlDbType == SqlDbType.NText ||
					 sqlDbType == SqlDbType.NVarChar || sqlDbType == SqlDbType.Text || sqlDbType == SqlDbType.VarChar)
			{
				rv = DbType.String;
			}
			else if (sqlDbType == SqlDbType.Float || sqlDbType == SqlDbType.Decimal)
			{
				rv = DbType.Decimal;
			}
			else if (sqlDbType == SqlDbType.Date || sqlDbType == SqlDbType.DateTime || sqlDbType == SqlDbType.SmallDateTime)
			{
				rv = DbType.DateTime;
			}
			else if (sqlDbType == SqlDbType.DateTime2)
			{
				rv = DbType.DateTime2;
			}


			else if (sqlDbType == SqlDbType.Binary)
			{
				rv = DbType.Binary;
			}
			else if (sqlDbType == SqlDbType.Bit)
			{
				rv = DbType.Byte;
			}
			else if (sqlDbType == SqlDbType.VarBinary)
			{
				rv = DbType.Binary;
			}

			else
			{
				rv = DbType.String;
			}

			return rv;
		}

		private void _makeSqlCommand(string SQL, SQLParam[] param)
		{
			//if ((!SQL.ToUpper().Contains("INSERT INTO") && (!SQL.ToUpper().Contains("UPDATE ") && (!SQL.ToUpper().Contains("DELETE ") && (!SQL.ToUpper().Contains("DROP ") && (!SQL.ToUpper().Contains("TRUNCATE ") && !SQL.ToUpper().Contains("ALTER ")))))) && !SQL.ToUpper().Contains("CREATE "))
			if ((!SQL.ToUpper().Contains("INSERT INTO") && ((!SQL.ToUpper().Contains("DELETE ") && (!SQL.ToUpper().Contains("DROP ") && (!SQL.ToUpper().Contains("TRUNCATE ") && !SQL.ToUpper().Contains("ALTER ")))))) && !SQL.ToUpper().Contains("CREATE "))
			{
				SQL = SQL.Replace("INPUT INTO", "INSERT INTO");
				SQL = SQL.Replace("DEL INTO", "DELETE");
				SQL = SQL.Replace("UPD INTO", "UPDATE");
				SQL = SQL.Replace("NEW INTO", "CREATE");
				SQL = SQL.Replace("ALT INTO", "ALTER");
				SQL = SQL.Replace("DRP INTO", "DROP");

				if (ReferenceEquals(this.objSqlConnection, null))
				{
					this.objSqlConnection = this.CreateConnection("ConnectionString");
				}
				if (ReferenceEquals(this.objSqlCommand, null))
				{
					this.objSqlCommand = this.objSqlConnection.CreateCommand();
				}
				this.objSqlCommand.CommandText = SQL.Trim();
				this.objSqlCommand.CommandType = (SQL.Trim().IndexOf(" ") > -1) ? CommandType.Text : CommandType.StoredProcedure;
				if (!ReferenceEquals(this.objSqlTransaction, null))
				{
					this.objSqlCommand.Transaction = this.objSqlTransaction;
				}
				this.objSqlCommand.Parameters.Clear();
				if (param != null)
				{
					int index = 0;
					while (true)
					{
						if (index >= param.Length)
						{
							break;
						}
						this.objSqlCommand.Parameters.Add(param[index].Value);
						this.objSqlCommand.Parameters[param[index].Name].Direction = param[index].Direction;
						index++;
					}
				}
			}
		}

		private void _setParams(List<DBParam> param)
		{
			using (List<DBParam>.Enumerator enumerator = param.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						break;
					}
					DBParam current = enumerator.Current;
					if ((current.Direction == ParameterDirection.InputOutput) || (current.Direction == ParameterDirection.Output))
					{
						current.Value = this.objSqlCommand.Parameters[current.Name].Value;
					}
				}
			}
		}

		private void _setParams(List<SQLParam> param)
		{
			using (List<SQLParam>.Enumerator enumerator = param.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						break;
					}
					SQLParam current = enumerator.Current;
					if ((current.Direction == ParameterDirection.InputOutput) || (current.Direction == ParameterDirection.Output))
					{
						current.Value = this.objSqlCommand.Parameters[current.Name].Value;
					}
				}
			}
		}
		private void _setParams_Ora(List<SQLParam> param)
		{
			using (List<SQLParam>.Enumerator enumerator = param.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						break;
					}
					SQLParam current = enumerator.Current;
					if ((current.Direction == ParameterDirection.InputOutput) || (current.Direction == ParameterDirection.Output))
					{
						current.Value = this.ora_comm.Parameters[current.Name].Value;
					}
				}
			}
		}

		private void _setParams(SQLParam[] param)
		{
			foreach (SQLParam param2 in param)
			{
				if ((param2.Direction == ParameterDirection.InputOutput) || (param2.Direction == ParameterDirection.Output))
				{
					param2.Value = this.objSqlCommand.Parameters[param2.Name].Value;
				}
			}
		}

		private DbConnection CreateConnection(string connectionStringName)
		{
			DbConnection connection2;
			try
			{
				DbConnection connection = this.GetDbFactory(connectionStringName).CreateConnection();
				connection.ConnectionString = this.ConnectionString;
				connection2 = connection;
			}
			catch (DbException)
			{
				throw new Exception("An exception has occured while creating the connection. Please check Connection String settings in the web.config file.");
			}
			return connection2;
		}

		private DbConnection CreateConnection(string connectionString, string provider)
		{
			DbConnection connection2;
			try
			{
				DbConnection connection = this.GetDbFactory(connectionString, provider).CreateConnection();
				connection.ConnectionString = connectionString;
				connection2 = connection;
			}
			catch (DbException)
			{
				throw new Exception("An exception has occured while creating the connection. Please check Connection String settings in the web.config file.");
			}
			return connection2;
		}

		private DbProviderFactory GetDbFactory(string connectionStringName)
		{
			DbProviderFactory factory;
			try
			{
				//factory = DbProviderFactories.GetFactory(ConfigurationManager.ConnectionStrings[connectionStringName].ProviderName);
				factory = DbProviderFactories.GetFactory("System.Data.SqlClient");

			}
			catch (DbException)
			{
				throw new Exception("An exception has occured while creating the database provider factory. Please check the ProviderName specified in the web.config file.");
			}
			return factory;
		}

		private DbProviderFactory GetDbFactory(string connectionString, string provider)
		{
			DbProviderFactory factory;
			try
			{
				//factory = DbProviderFactories.GetFactory(provider);

				if (provider == "System.Data.SqlClient")
				{
					DbProviderFactories.RegisterFactory(provider, SqlClientFactory.Instance);
				}
				if (provider == "Oracle.ManagedDataAccess.Client")
				{
					DbProviderFactories.RegisterFactory(provider, OracleClientFactory.Instance);
				}
				factory = DbProviderFactories.GetFactory(provider);


			}
			catch (DbException)
			{
				throw new Exception("An exception has occured while creating the database provider factory. Please check the ProviderName specified in the web.config file.");
			}
			return factory;

		}



		#endregion private method


		public void BeginTransaction()
		{
			this._checkConnection();
			this.objSqlTransaction = this.objSqlConnection.BeginTransaction();

			if (!ReferenceEquals(this.ora_con, null))
			{
				this._checkConnection_Ora();
				ora_transactrion = this.ora_con.BeginTransaction();
			}

			WriteProfiler("DB Transaction has begin");
		}

		public void Close()
		{
			this._close();
			WriteProfiler("DB connection has been closed");
			WriteProfiler("---");
		}

		public void CommitTransaction()
		{
			this.objSqlTransaction.Commit();
			this.objSqlConnection.Close();

			if (!ReferenceEquals(this.ora_transactrion, null))
			{
				this.ora_transactrion.Commit();
				this.ora_con.Close();
			}

			WriteProfiler("DB Transaction has Committed");
			WriteProfiler("---");
		}


		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				WriteProfiler("DB connection disposing");
				WriteProfiler("---");
			}
		}

		public void ExecuteNonQuery(string SQL)
		{
			WriteProfiler("Using ExecuteNonQuery");
			WriteProfiler(SQL);
			WriteProfiler("-");
			WriteProfiler("-");

			this._makeSqlCommand(SQL);
			this._executeNonQuery();
		}



		public int ExecuteNonQueryReturnNoOfRow(string SQL)
		{
			WriteProfiler("Using ExecuteNonQueryReturnNoOfRow");
			WriteProfiler(SQL);
			WriteProfiler("-");
			WriteProfiler("-");

			this._makeSqlCommand(SQL);
			return this._executeNonQueryReturnInt();
		}


		public object ExecuteScalar(string SQL)
		{
			WriteProfiler("Using ExecuteScalar");
			WriteProfiler(SQL);
			WriteProfiler("-");
			WriteProfiler("-");

			this._makeSqlCommand(SQL);
			object obj2 = null;
			obj2 = this._getScalarObject();
			if (ReferenceEquals(this.objSqlTransaction, null))
			{
				this._close();
			}
			return obj2;
		}





		public object ExecuteSqlReturnOutput(string SQL, List<SQLParam> param)
		{
			WriteProfiler("Using ExecuteSqlReturnOutput with SQLParam");
			WriteProfiler(SQL);
			string aText = getParameterInfoWithValue(param);
			WriteProfiler(aText);
			WriteProfiler("-");
			WriteProfiler("-");


			this._makeSqlCommand(SQL, param);
			this._executeNonQuery();
			this._setParams(param);
			return param;
		}


		~DbAgent()
		{
			this._close();
		}


		/* commented for no use in project
        public int ExecuteNonQuery(DbCommand SQL)
        {
            this.objSqlCommand = SQL;
            return this._executeNonQueryReturnInt();
        }

        public void ExecuteNonQuery(string SQL, SQLParam param)
        {
            SQLParam[] paramArray = new SQLParam[] { param };
            this._makeSqlCommand(SQL, paramArray);
            this._executeNonQuery();
            this._setParams(paramArray);
            param = paramArray[0];
        }

        public void ExecuteNonQuery(string SQL, List<SQLParam> param)
        {
            this._makeSqlCommand(SQL, param);
            this._executeNonQuery();
            this._setParams(param);
        }

        public void ExecuteNonQuery(string SQL, SQLParam[] param)
        {
            this._makeSqlCommand(SQL, param);
            this._executeNonQuery();
            this._setParams(param);
        }
        public object ExecuteScalar(DbCommand SQL)
        {
            object obj2 = null;
            obj2 = this._getScalarObject();
            if (ReferenceEquals(this.objSqlTransaction, null))
            {
                this._close();
            }
            return obj2;
        }
        public object ExecuteScalar(string SQL, List<SQLParam> param)
        {
            this._makeSqlCommand(SQL, param);
            object obj2 = null;
            obj2 = this._getScalarObject();
            if (ReferenceEquals(this.objSqlTransaction, null))
            {
                this._close();
            }
            return obj2;
        }
        public object ExecuteScalar(string SQL, SQLParam param)
        {
            SQLParam[] paramArray = new SQLParam[] { param };
            this._makeSqlCommand(SQL, paramArray);
            object obj2 = null;
            obj2 = this._getScalarObject();
            if (ReferenceEquals(this.objSqlTransaction, null))
            {
                this._close();
            }
            return obj2;
        }
        public object ExecuteScalar(string SQL, SQLParam[] param)
        {
            this._makeSqlCommand(SQL, param);
            object obj2 = null;
            obj2 = this._getScalarObject();
            if (ReferenceEquals(this.objSqlTransaction, null))
            {
                this._close();
            }
            return obj2;
        }
        public object ExecuteSqlReturnOutput(string SQL, List<DBParam> param)
        {
            this._makeSqlCommand(SQL, param);
            this._executeNonQuery();
            this._setParams(param);
            return param;
        }

        public DbDataReader GetDataReader(DbCommand SQL) =>
            this._getDataReader();

        public DbDataReader GetDataReader(string SQL)
        {
            this._makeSqlCommand(SQL);
            return this._getDataReader();
        }

        public DbDataReader GetDataReader(string SQL, SQLParam param)
        {
            SQLParam[] paramArray = new SQLParam[] { param };
            this._makeSqlCommand(SQL, paramArray);
            DbDataReader reader = this._getDataReader();
            this._setParams(paramArray);
            param = paramArray[0];
            return reader;
        }

        public DbDataReader GetDataReader(string SQL, List<SQLParam> param)
        {
            this._makeSqlCommand(SQL, param);
            DbDataReader reader = this._getDataReader();
            this._setParams(param);
            return reader;
        }

        public DbDataReader GetDataReader(string SQL, SQLParam[] param)
        {
            this._makeSqlCommand(SQL, param);
            DbDataReader reader = this._getDataReader();
            this._setParams(param);
            return reader;
        }

        public DataSet GetDataSet(DbCommand SQL)
        {
            DataSet dataSet = new DataSet();
            DbDataAdapter adapter = null;
            this._checkConnection();
            if (!ReferenceEquals(this.objSqlTransaction, null))
            {
                //adapter = DbProviderFactories.GetFactory(ConfigurationManager.ConnectionStrings[this.ConnectionStringName].ProviderName).CreateDataAdapter();
                adapter.SelectCommand = this.objSqlCommand;
                adapter.Fill(dataSet);
            }
            else
            {
                //adapter = DbProviderFactories.GetFactory(ConfigurationManager.ConnectionStrings[this.ConnectionStringName].ProviderName).CreateDataAdapter();
                adapter.SelectCommand = this.objSqlCommand;
                adapter.Fill(dataSet);
                this._close();
            }
            return dataSet;
        }

        public DataSet GetDataSet(string SQL)
        {
            this._makeSqlCommand(SQL);
            DataSet dataSet = new DataSet();
            DbDataAdapter adapter = null;
            this._checkConnection();
            if (!ReferenceEquals(this.objSqlTransaction, null))
            {
                //adapter = DbProviderFactories.GetFactory(ConfigurationManager.ConnectionStrings[this.ConnectionStringName].ProviderName).CreateDataAdapter();
                adapter.SelectCommand = this.objSqlCommand;
                adapter.Fill(dataSet);
            }
            else
            {
                //adapter = DbProviderFactories.GetFactory(ConfigurationManager.ConnectionStrings[this.ConnectionStringName].ProviderName).CreateDataAdapter();
                adapter.SelectCommand = this.objSqlCommand;
                adapter.Fill(dataSet);
                this._close();
            }
            return dataSet;
        }

        public DataSet GetDataSet(string SQL, SQLParam param)
        {
            SQLParam[] paramArray = new SQLParam[] { param };
            this._makeSqlCommand(SQL, paramArray);
            DataSet dataSet = new DataSet();
            DbDataAdapter adapter = null;
            this._checkConnection();
            if (!ReferenceEquals(this.objSqlTransaction, null))
            {
                //adapter = DbProviderFactories.GetFactory(ConfigurationManager.ConnectionStrings[this.ConnectionStringName].ProviderName).CreateDataAdapter();
                adapter.SelectCommand = this.objSqlCommand;
                adapter.Fill(dataSet);
            }
            else
            {
                //adapter = DbProviderFactories.GetFactory(ConfigurationManager.ConnectionStrings[this.ConnectionStringName].ProviderName).CreateDataAdapter();
                adapter.SelectCommand = this.objSqlCommand;
                adapter.Fill(dataSet);
                this._close();
            }
            return dataSet;
        }

        public DataSet GetDataSet(string SQL, List<SQLParam> param)
        {
            this._makeSqlCommand(SQL, param);
            DataSet dataSet = new DataSet();
            DbDataAdapter adapter = null;
            this._checkConnection();
            if (!ReferenceEquals(this.objSqlTransaction, null))
            {
                //adapter = DbProviderFactories.GetFactory(ConfigurationManager.ConnectionStrings[this.ConnectionStringName].ProviderName).CreateDataAdapter();
                adapter.SelectCommand = this.objSqlCommand;
                adapter.Fill(dataSet);
            }
            else
            {
                //adapter = DbProviderFactories.GetFactory(ConfigurationManager.ConnectionStrings[this.ConnectionStringName].ProviderName).CreateDataAdapter();
                adapter.SelectCommand = this.objSqlCommand;
                adapter.Fill(dataSet);
                this._close();
            }
            return dataSet;
        }

        public DataSet GetDataSet(string SQL, SQLParam[] param)
        {
            this._makeSqlCommand(SQL, param);
            DataSet dataSet = new DataSet();
            DbDataAdapter adapter = null;
            this._checkConnection();
            if (!ReferenceEquals(this.objSqlTransaction, null))
            {
                //adapter = DbProviderFactories.GetFactory(ConfigurationManager.ConnectionStrings[this.ConnectionStringName].ProviderName).CreateDataAdapter();
                adapter.SelectCommand = this.objSqlCommand;
                adapter.Fill(dataSet);
            }
            else
            {
                //adapter = DbProviderFactories.GetFactory(ConfigurationManager.ConnectionStrings[this.ConnectionStringName].ProviderName).CreateDataAdapter();
                adapter.SelectCommand = this.objSqlCommand;
                adapter.Fill(dataSet);
                this._close();
            }
            return dataSet;
        }

        public DataTable GetDataTable(DbCommand SQL)
        {
            DataTable table = new DataTable();
            DbDataReader reader = null;
            reader = this._getDataReader();
            if (reader.HasRows)
            {
                table.Load(reader);
                reader.Close();
            }
            else
            {
                reader.Close();
            }

            if (ReferenceEquals(this.objSqlTransaction, null))
            {
                this._close();
            }
            reader.Dispose();
            return table;
        }


        public DataTable GetDataTable(string SQL, SQLParam param)
        {
            SQLParam[] paramArray = new SQLParam[] { param };
            this._makeSqlCommand(SQL, paramArray);
            DataTable table = new DataTable();
            DbDataReader reader = null;
            reader = this._getDataReader();
            if (reader.HasRows)
            {
                table.Load(reader);
                reader.Close();
            }
            else
            {
                reader.Close();
            }

            if (ReferenceEquals(this.objSqlTransaction, null))
            {
                this._close();
            }
            reader.Dispose();
            return table;
        }
        public DataTable GetDataTable(string SQL, SQLParam[] param)
        {
            this._makeSqlCommand(SQL, param);
            DataTable table = new DataTable();
            DbDataReader reader = null;
            reader = this._getDataReader();
            if (reader.HasRows)
            {
                table.Load(reader);
                reader.Close();
            }
            else
            {
                reader.Close();
            }

            if (ReferenceEquals(this.objSqlTransaction, null))
            {
                this._close();
            }
            reader.Dispose();
            return table;
        }


        */





		public DataTable GetDataTable(string SQL)
		{
			WriteProfiler("Using GetDataTable");
			WriteProfiler(SQL);
			WriteProfiler("-");
			WriteProfiler("-");


			this._makeSqlCommand(SQL);
			DataTable table = new DataTable();
			DbDataReader reader = null;
			reader = this._getDataReader();
			if (reader.HasRows)
			{
				table.Load(reader);
				reader.Close();
			}
			else
			{
				reader.Close();
			}
			if (ReferenceEquals(this.objSqlTransaction, null))
			{
				this._close();
			}
			reader.Dispose();
			return table;
		}


		public DataTable GetDataTable(string SQL, List<SQLParam> param)
		{

			WriteProfiler("-----------------------");
			WriteProfiler("Using GetDataTable with SQLParam");
			WriteProfiler(SQL);
			string aText = getParameterInfoWithValue(param);
			WriteProfiler(aText);


			DataTable table = new DataTable();
			DbDataReader reader = null;

			if (this.objSqlConnection.GetType().Name.ToUpper() == "ORACLECONNECTION")
			{
				if (param.Any(r => r.Type == SqlDbType.Xml || r.Type == SqlDbType.Udt))
				{
					this._checkConnection_Ora();
					ora_comm.CommandText = SQL;
					ora_comm.CommandType = CommandType.StoredProcedure;
					ora_comm.Connection = ora_con;


					if (ora_comm.CommandType == CommandType.StoredProcedure)
					{
						string logText = $@"exec {SQL}({getAllParamValues(param)});";
						WriteProfiler(logText);
						WriteProfiler("-");
						WriteProfiler("-");
					}




					if (!ReferenceEquals(this.ora_transactrion, null))
					{
						ora_comm.Transaction = this.ora_transactrion;
					}

					//ora_comm.Parameters.Add("xml_document_i", OracleDbType.XmlType, XMLString, ParameterDirection.Input);

					bool flag = !ReferenceEquals(param, null);
					if (flag)
					{
						using (List<SQLParam>.Enumerator enumerator = param.GetEnumerator())
						{
							while (true)
							{
								flag = enumerator.MoveNext();
								if (!flag)
								{
									break;
								}
								SQLParam current = enumerator.Current;
								OracleParameter parameter = ora_comm.CreateParameter();

								parameter.ParameterName = current.Name;
								parameter.DbType = getDbType(current.Type);//this line activated at 09-11-2020 for solving an issue of DMC Update SP Execution
																		   //parameter.Value = current.Value ?? DBNull.Value;
								if (Convert.ToString(current.Value) == "NULL" ||
									Convert.ToString(current.Value).Length <= 0 || current.Value == null)
								{
									parameter.Value = DBNull.Value;
								}
								else
								{
									parameter.Value = current.Value;
								}
								parameter.Direction = current.Direction;
								if (parameter.Direction == ParameterDirection.Output ||
									parameter.Direction == ParameterDirection.InputOutput)
								{
									parameter.Size = 5000;
								}
								else
								{
									parameter.Size = current.Size;
								}

								if (current.Type == SqlDbType.Xml)
								{
									parameter.OracleDbType = OracleDbType.XmlType;
								}
								else if (current.Type == SqlDbType.Udt)
								{
									parameter.OracleDbType = OracleDbType.Clob;
								}


								ora_comm.Parameters.Add(parameter);
							}
						}
					}

					reader = (ReferenceEquals(this.ora_transactrion, null) ? ora_comm.ExecuteReader(CommandBehavior.CloseConnection) : ora_comm.ExecuteReader());


					//OracleDataReader rrr = (ReferenceEquals(this.ora_transactrion, null) ? ora_comm.ExecuteReader(CommandBehavior.CloseConnection): ora_comm.ExecuteReader());

					_setParams_Ora(param);
					if (reader.HasRows)
					{
						table.Load(reader);
						reader.Close();
					}
					else
					{
						reader.Close();
					}

					if (ReferenceEquals(this.ora_con, null))
					{
						this._close();
					}
					reader.Dispose();
				}
				else
				{
					this._makeSqlCommand(SQL, param);

					if (objSqlCommand.CommandType == CommandType.StoredProcedure)
					{
						string logText = $@"exec {SQL}({getAllParamValues(param)});";
						WriteProfiler(logText);
					}


					reader = this._getDataReader();
					_setParams(param);
					if (reader.HasRows)
					{
						table.Load(reader);
						reader.Close();
					}
					else
					{
						reader.Close();
					}

					if (ReferenceEquals(this.objSqlTransaction, null))
					{
						this._close();
					}
					reader.Dispose();
				}
			}
			else
			{
				this._makeSqlCommand(SQL, param);

				if (objSqlCommand.CommandType == CommandType.StoredProcedure)
				{
					string logText = $@"exec {SQL} {getAllParamValues(param)}";
					WriteProfiler(logText);
				}


				reader = this._getDataReader();
				_setParams(param);
				if (reader.HasRows)
				{
					table.Load(reader);
					reader.Close();
				}
				else
				{
					reader.Close();
				}

				if (ReferenceEquals(this.objSqlTransaction, null))
				{
					this._close();
				}
				reader.Dispose();
			}






			if (table != null && table.Rows.Count > 0 && table.Columns.Count > 0)
			{

			}
			else
			{

				foreach (SQLParam p in param)
				{
					if (p.Direction == ParameterDirection.InputOutput ||
						p.Direction == ParameterDirection.Output)
					{
						string colName = p.Name;
						if (colName.StartsWith("V_"))
						{
							colName = colName.Remove(0, 2);
						}
						else if (colName.StartsWith("@"))
						{
							colName = colName.Remove(0, 1);
						}
						table.Columns.Add(colName);
					}
				}

				DataRow dr = table.NewRow();

				foreach (SQLParam p in param)
				{
					if (p.Direction == ParameterDirection.InputOutput ||
						p.Direction == ParameterDirection.Output)
					{
						string colName = p.Name;
						if (colName.StartsWith("V_"))
						{
							colName = colName.Remove(0, 2);
						}
						else if (colName.StartsWith("@"))
						{
							colName = colName.Remove(0, 1);
						}
						dr[colName] = p.Value;
					}
				}

				table.Rows.Add(dr);

			}




			return table;
		}

		public DataTable GetDataTable_FromOutputVariable(string SQL, List<SQLParam> param)
		{


			WriteProfiler("Using GetDataTable_FromOutputVariable with SQLParam");
			WriteProfiler(SQL);
			string aText = getParameterInfoWithValue(param);
			WriteProfiler(aText);
			WriteProfiler("-");
			WriteProfiler("-");



			//return GetDataTable(SQL, param);

			DataTable table = new DataTable();
			DbDataReader reader = null;


			if (this.objSqlConnection.GetType().Name.ToUpper() == "ORACLECONNECTION")
			{
				if (param.Any(r => r.Type == SqlDbType.Xml || r.Type == SqlDbType.Udt))
				{
					this._checkConnection_Ora();
					ora_comm.CommandText = SQL;
					ora_comm.CommandType = CommandType.StoredProcedure;
					ora_comm.Connection = ora_con;


					if (ora_comm.CommandType == CommandType.StoredProcedure)
					{
						string logText = $@"exec {SQL}({getAllParamValues(param)});";
						WriteProfiler(logText);
					}



					if (!ReferenceEquals(this.ora_transactrion, null))
					{
						ora_comm.Transaction = this.ora_transactrion;
					}

					//ora_comm.Parameters.Add("xml_document_i", OracleDbType.XmlType, XMLString, ParameterDirection.Input);

					bool flag = !ReferenceEquals(param, null);
					if (flag)
					{
						using (List<SQLParam>.Enumerator enumerator = param.GetEnumerator())
						{
							while (true)
							{
								flag = enumerator.MoveNext();
								if (!flag)
								{
									break;
								}
								SQLParam current = enumerator.Current;
								OracleParameter parameter = ora_comm.CreateParameter();

								parameter.ParameterName = current.Name;
								parameter.DbType = getDbType(current.Type);//this line activated at 09-11-2020 for solving an issue of DMC Update SP Execution
																		   //parameter.Value = current.Value ?? DBNull.Value;
								if (Convert.ToString(current.Value) == "NULL" ||
									Convert.ToString(current.Value).Length <= 0 || current.Value == null)
								{
									parameter.Value = DBNull.Value;
								}
								else
								{
									parameter.Value = current.Value;
								}
								parameter.Direction = current.Direction;
								if (parameter.Direction == ParameterDirection.Output ||
									parameter.Direction == ParameterDirection.InputOutput)
								{
									parameter.Size = 5000;
								}
								else
								{
									parameter.Size = current.Size;
								}

								if (current.Type == SqlDbType.Xml)
								{
									parameter.OracleDbType = OracleDbType.XmlType;
								}
								else if (current.Type == SqlDbType.Udt)
								{
									parameter.OracleDbType = OracleDbType.Clob;
								}

								ora_comm.Parameters.Add(parameter);
							}
						}
					}

					reader = (ReferenceEquals(this.ora_transactrion, null) ? ora_comm.ExecuteReader(CommandBehavior.CloseConnection) : ora_comm.ExecuteReader());

					_setParams_Ora(param);
					if (reader.HasRows)
					{
						table.Load(reader);
						_setParams_Ora(param);
						reader.Close();
					}
					else
					{
						reader.Close();
					}

					if (ReferenceEquals(this.ora_con, null))
					{
						this._close();
					}
					reader.Dispose();
				}
				else
				{
					this._makeSqlCommand(SQL, param);

					if (objSqlCommand.CommandType == CommandType.StoredProcedure)
					{
						string logText = $@"exec {SQL}({getAllParamValues(param)});";
						WriteProfiler(logText);
					}

					reader = this._getDataReader();
					_setParams(param);

					if (reader.HasRows)
					{
						table.Load(reader);
						_setParams(param);
						reader.Close();
					}
					else
					{
						reader.Close();
					}

					if (ReferenceEquals(this.objSqlTransaction, null))
					{
						this._close();
					}
					reader.Dispose();

				}
			}
			else
			{
				this._makeSqlCommand(SQL, param);
				if (objSqlCommand.CommandType == CommandType.StoredProcedure)
				{
					string logText = $@"exec {SQL} {getAllParamValues(param)}";
					WriteProfiler(logText);
				}

				reader = this._getDataReader();
				_setParams(param);

				if (reader.HasRows)
				{
					table.Load(reader);
					_setParams(param);
					reader.Close();
				}
				else
				{
					reader.Close();
				}

				if (ReferenceEquals(this.objSqlTransaction, null))
				{
					this._close();
				}
				reader.Dispose();
			}










			table = new DataTable();

			foreach (SQLParam p in param)
			{
				if (p.Direction == ParameterDirection.InputOutput ||
					p.Direction == ParameterDirection.Output)
				{
					string colName = p.Name;
					if (colName.StartsWith("V_"))
					{
						colName = colName.Remove(0, 2);
					}
					else if (colName.StartsWith("@"))
					{
						colName = colName.Remove(0, 1);
					}
					table.Columns.Add(colName);
				}
			}

			DataRow dr = table.NewRow();

			foreach (SQLParam p in param)
			{
				if (p.Direction == ParameterDirection.InputOutput ||
					p.Direction == ParameterDirection.Output)
				{
					string colName = p.Name;
					if (colName.StartsWith("V_"))
					{
						colName = colName.Remove(0, 2);
					}
					else if (colName.StartsWith("@"))
					{
						colName = colName.Remove(0, 1);
					}
					dr[colName] = p.Value;
				}
			}

			table.Rows.Add(dr);




			return table;

		}



		public void RollBack()
		{

			WriteProfiler("DB Transaction Rollback");
			WriteProfiler("-");
			WriteProfiler("-");

			try
			{
				this.objSqlTransaction.Rollback();
				//this.objSqlConnection.Close();
				this._close();
			}
			catch (Exception ex)
			{

			}
		}





		public void ExecuteNonQuery_DB_Console(string SQL)
		{
			WriteProfiler("Using ExecuteNonQuery_DB_Console with SQLParam");
			WriteProfiler(SQL);
			WriteProfiler("-");

			this._makeSqlCommand_DB_Console(SQL);
			this._executeNonQuery_DB_Console();
		}
		private void _makeSqlCommand_DB_Console(string SQL)
		{
			if (ReferenceEquals(this.objSqlConnection, null))
			{
				this.objSqlConnection = this.CreateConnection("ConnectionString");
			}
			if (ReferenceEquals(this.objSqlCommand, null))
			{
				this.objSqlCommand = this.objSqlConnection.CreateCommand();
			}
			this.objSqlCommand.CommandText = SQL.Trim();
			this.objSqlCommand.CommandType = (SQL.Trim().IndexOf(" ") > -1) ? CommandType.Text : CommandType.StoredProcedure;
			if (!ReferenceEquals(this.objSqlTransaction, null))
			{
				this.objSqlCommand.Transaction = this.objSqlTransaction;
			}
			this.objSqlCommand.Parameters.Clear();
		}
		private void _executeNonQuery_DB_Console()
		{
			this._checkConnection();
			this.objSqlCommand.ExecuteNonQuery();
			if (ReferenceEquals(this.objSqlTransaction, null))
			{
				this.objSqlConnection.Close();
			}
		}

		public DataTable GetDataTable_DB_Console(string SQL)
		{
			WriteProfiler("Using _executeNonQuery_DB_Console with SQLParam");
			WriteProfiler(SQL);
			WriteProfiler("-");

			this._makeSqlCommand_DB_Console(SQL);
			DataTable table = new DataTable();
			DbDataReader reader = null;
			reader = this._getDataReader_DB_Console();
			if (reader.HasRows)
			{
				table.Load(reader);
				reader.Close();
			}
			else
			{
				reader.Close();
			}
			if (ReferenceEquals(this.objSqlTransaction, null))
			{
				this._close();
			}
			reader.Dispose();
			return table;
		}
		private DbDataReader _getDataReader_DB_Console()
		{
			this._checkConnection();
			return (ReferenceEquals(this.objSqlTransaction, null) ? this.objSqlCommand.ExecuteReader(CommandBehavior.CloseConnection) : this.objSqlCommand.ExecuteReader());
		}
		public int ExecuteNonQueryReturnNoOfRow_DB_Console(string SQL)
		{
			WriteProfiler("Using ExecuteNonQueryReturnNoOfRow_DB_Console with SQLParam");
			WriteProfiler(SQL);
			WriteProfiler("-");

			this._makeSqlCommand_DB_Console(SQL);
			return this._executeNonQueryReturnInt_DB_Console();
		}
		private int _executeNonQueryReturnInt_DB_Console()
		{
			this._checkConnection();
			int num = this.objSqlCommand.ExecuteNonQuery();
			if (ReferenceEquals(this.objSqlTransaction, null))
			{
				this.objSqlConnection.Close();
			}
			return num;
		}



		//Added at 15-Nov-2024

		private void WriteProfiler(string logStr)
		{
			try
			{
				string log = logStr;


    //            string sp_Name = "";

				//if(logStr.Length > 9)
				//{
				//	string SpName_Str = logStr.Substring(0, 9);
				//	if(SpName_Str.ToUpper().Contains("EXEC") || SpName_Str.Contains("DWSP") || SpName_Str.Contains("WSP") || SpName_Str.Contains("SP"))
				//	{
    //                    log = 
    //                }
				//}

				if (optionList != null && optionList.Count > 0 && optionList.Any(r => r.KeyName == "ActiveProfilerYN"))
				{
					string ActiveProfilerYN = optionList.FirstOrDefault(r => r.KeyName == "ActiveProfilerYN").KeyValue;
					if (!string.IsNullOrWhiteSpace(ActiveProfilerYN) && ActiveProfilerYN == "Y")
					{
						string userCode = "Sys";

						if (optionList.Any(r => r.KeyName == "profile_user_code"))
						{
							string a = optionList.FirstOrDefault(r => r.KeyName == "profile_user_code").KeyValue;
							if (string.IsNullOrWhiteSpace(a))
							{
								userCode = "Sys";
							}
							else
							{
								userCode = a;
							}
						}




						string filename = userCode + "_DB_Profile" + DateTime.Now.ToString("ddMMMyyyy") + ".log";
						string appPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
						string path = Path.Combine(appPath, "DB_Profile" + DateTime.Now.Year.ToString());

						if (!Directory.Exists(path))
						{
							Directory.CreateDirectory(path);
						}

						string fullPath = Path.Combine(path, filename);
						string logText = Environment.NewLine + DateTime.Now.ToString("dd HH:mm:ss.f") + "\t >> \t" + log;
                        File.AppendAllText(fullPath, logText);

					}
				}
			}
			catch (Exception ex)
			{

			}
		}

		private string getAllParamValues(List<SQLParam> param)
		{
			string rv = "";


			//BigInt = 0,//Binary = 1,//Bit = 2,//Char = 3,//DateTime = 4,//Decimal = 5,//Float = 6,//Image = 7,//Int = 8,//Money = 9,
			//NChar = 10,//NText = 11,
			//NVarChar = 12,//Real = 13,//UniqueIdentifier = 14,//SmallDateTime = 15,//SmallInt = 16,//SmallMoney = 17,//Text = 18,
			//Timestamp = 19,//TinyInt = 20,//VarBinary = 21,//VarChar = 22,//Variant = 23,//Xml = 25,//Udt = 29,//Structured = 30,
			//Date = 31,//Time = 32,//DateTime2 = 33,//DateTimeOffset = 34



			try
			{
				foreach (var a in param)
				{
					//exec aaaa_bid_test(12345);
					string valueStr = "";

					if (a.Type == SqlDbType.BigInt || a.Type == SqlDbType.Bit || a.Type == SqlDbType.Decimal || a.Type == SqlDbType.Float
						|| a.Type == SqlDbType.Int || a.Type == SqlDbType.Money || a.Type == SqlDbType.SmallInt || a.Type == SqlDbType.SmallMoney
						 || a.Type == SqlDbType.TinyInt)
					{
						valueStr = $@"{a.Value}";
					}
					else
					{
						valueStr = $@"'{a.Value}'";
					}


					if (string.IsNullOrWhiteSpace(rv))
					{
						rv = valueStr;
					}
					else
					{
						rv += $@",{valueStr}";
					}
				}
			}
			catch (Exception ex)
			{
				rv = "Error for generating full string of parameter list";
			}

			return rv;
		}

		private string getParameterInfoWithValue(List<SQLParam> param)
		{
			string rv = "";

			try
			{
				foreach (var a in param)
				{
					string fullText = $@"{a.Name}({a.Type}[{a.Size}]-{a.Direction}) >> {a.Value}";

					if (string.IsNullOrWhiteSpace(rv))
					{
						rv = fullText;
					}
					else
					{
						rv += fullText;
					}
				}
			}
			catch (Exception ex)
			{
				rv = "Error for generating full string of parameter list";
			}

			return rv;
		}

		public string Encrypt(string s)
		{
			if (String.IsNullOrEmpty(s))
			{
				return s;
			}
			else
			{
				var encoding = new UTF8Encoding();
				byte[] plain = encoding.GetBytes(s);
				byte[] secret = ProtectedData.Protect(plain, null, DataProtectionScope.CurrentUser);
				return Convert.ToBase64String(secret);
			}
		}
		public string Decrypt(string s)
		{
			if (String.IsNullOrEmpty(s))
			{
				return s;
			}
			else
			{
				byte[] secret = Convert.FromBase64String(s);
				byte[] plain = ProtectedData.Unprotect(secret, null, DataProtectionScope.CurrentUser);
				var encoding = new UTF8Encoding();
				return encoding.GetString(plain);
			}
		}


		public DataSet GetDataSet(string SQL)
		{
			DataSet ds = new DataSet();

			DbProviderFactory factory = SqlClientFactory.Instance;

			using (DbCommand cmd = objSqlConnection.CreateCommand())
			{
				cmd.CommandText = SQL;
				cmd.CommandType = CommandType.Text;

				using (DbDataAdapter adapter = factory.CreateDataAdapter())
				{
					adapter.SelectCommand = cmd;
					adapter.Fill(ds);
				}
			}

			return ds;
		}

	}
}

