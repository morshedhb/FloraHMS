using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using FBUtility;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TFDataService.Common;
using TFEntity;
using TFEntity.DataService;

namespace DMC_API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class DMCOthersController : ControllerBase
	{



		//[HttpPost("[action]")]
		//public DataTable GetDt([FromBody] SpExecute_Entity pObj)
		//{
		//	DataTable dt = new DataTable();

		//	string query = pObj.sp_name;

		//	try
		//	{
		//		dt = new CommonDataService().ReturnDataTableBySQL(query, pObj.app_db_name);

		//	}
		//	catch (Exception ex)
		//	{
		//		app_error_log_entity err = new app_error_log_entity();
		//		err.query_text = pObj.sp_name;
		//		err.error_msg = ex.Message;
		//		err.remarks = "GetDt method of TF common controller";
		//		new CommonDataService().InsertError2DB(err);

		//		dt = new DataTable();
		//		dt.Columns.Add("ErrorCode");
		//		dt.Columns.Add("ErrorMessage");
		//		DataRow dr = dt.NewRow();
		//		dr["ErrorCode"] = "-1";
		//		dr["ErrorMessage"] = ex.Message;
		//		dt.Rows.Add(dr);
		//	}

		//	dt.TableName = "ReturnDT";
		//	return dt;
		//}




	}
}
