using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using TFDataService.Common;
using TFEntity.DataService;

namespace TFCommon_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FloraCommonController : ControllerBase
    {
        [HttpPost("[action]")]
        public DataTable GetDt([FromBody] SpExecute_Entity pObj)
        {
            DataTable dt = new DataTable();

            string query = pObj.sp_name;

            try
            {
                dt = new CommonDataService().ReturnDataTableBySQL(query, pObj.app_db_name);

            }
            catch (Exception ex)
            {
                //new CommonDataService().InsertError2DB(pObj.sp_name, ex.Message, pObj.app_db_name);
                app_error_log_entity err = new app_error_log_entity();
                err.query_text = pObj.sp_name;
                err.error_msg = ex.Message;
                err.remarks = "GetDt of FloraCommon controller";
                new CommonDataService().InsertError2DB(err);


                throw ex;
            }

            dt.TableName = "ReturnDT";
            return dt;
        }


    }
}
