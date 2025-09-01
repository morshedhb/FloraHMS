using System;
using System.Collections.Generic;
using System.Text;
using TFEntity.DMC;

namespace TFEntity.DataService
{
    [Serializable]
    public class SpExecute_Entity
    {
        public string sp_name { get; set; }
        public Dictionary<string,object> pDic { get; set; }
        public string app_db_name { get; set; } = "";
        

        //for DB profiler
        public string session_id { get; set; }
        public int user_id { get; set; }
		public FormSettings formSettings { get; set; }


    }
}
