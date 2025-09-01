using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class DMC_FindToolbarModalEntity
    {
        public string RID { get; set; } = "";
        public string HeadText { get; set; } = "";
        //public string AliasText { get; set; } = "";
        public string colName { get; set; } = "";
        public string tableName { get; set; } = "";
        public string InputedValue { get; set; } = "";
        public string col_datatype { get; set; } = "";
        public string LogicalOperator { get; set; } = "";
        public List<Form_Meta_Info> FindValueColList { get; set; }
        public bool isSelected { get; set; } = false;
        public int Order { get; set; } = 1;
		public bool IsDragOver { get; set; }

	}

    [Serializable]
    public class Form_Meta_Info
    {
        public string Meta_ID { get; set; }
        public string Meta_Key { get; set; }
        public string Meta_Value { get; set; }
        public int Status { get; set; }
        public string tsys_date { get; set; }
        public string Meta_Value_deatils { get; set; }
        public string Meta_Group { get; set; }
        public string meta_code { get; set; }

    }



}
