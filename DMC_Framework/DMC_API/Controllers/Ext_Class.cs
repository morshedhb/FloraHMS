using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using TFDataService.Common;
using TFEntity.DataService;
using TFEntity.DMC;

namespace DMC_API.Controllers
{
	public class Ext_Class
	{
		public FormSettings formSettings { get; set; } = new FormSettings();

		public Ext_Class() { }

		public Ext_Class(FormSettings _formSettings)
		{
			formSettings = _formSettings;

		}
		public DataTable GetDataTable_SQL(string query, string app_db_name)
		{
			DataTable dt = new DataTable();

			try
			{
				CommonDataService cd = new CommonDataService(formSettings);
				dt = cd.ReturnDataTableBySQL(query, app_db_name);
			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB(query, ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = query;
				err.error_msg = ex.Message;
				err.remarks = "GetDataTable_SQL of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				throw ex;
			}

			dt.TableName = "rvDT";
			return dt;
		}

		public DataTable GetDataTable(string spName, Dictionary<string, object> param, string app_db_name)
		{
			DataTable dt = new DataTable();

			try
			{
				dt = new CommonDataService(formSettings).GetDataTable(spName, param, app_db_name);
			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB(spName, ex.Message, "");
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = spName;
				err.error_msg = ex.Message;
				err.remarks = "GetDataTable of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				throw ex;
			}

			dt.TableName = "ReturnDT";
			return dt;
		}

		public int GetInt_SQL(string query, string app_db_name)
		{
			int rv = 0;
			try
			{
				CommonDataService cd = new CommonDataService(formSettings);
				rv = cd.ReturnIntBySQL(query, app_db_name);
			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB(query, ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = query;
				err.error_msg = ex.Message;
				err.remarks = "GetInt_SQL of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				throw ex;
			}
			return rv;
		}
		public object GetScalerUrl_Ext(string query, string app_db_name)
		{
			object rv = new object();
			try
			{
				CommonDataService cd = new CommonDataService(formSettings);
				rv = cd.ReturnObjectBySQL(query, app_db_name);
			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB(query, ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = query;
				err.error_msg = ex.Message;
				err.remarks = "GetScalerUrl_Ext of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				throw ex;
			}
			return rv;
		}


	}
}
