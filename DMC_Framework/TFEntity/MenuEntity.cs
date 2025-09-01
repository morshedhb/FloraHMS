using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity
{
    [Serializable]
    public class MenuEntity
    {
        //public string MenuID { get; set; }
        //public string ParentID { get; set; }
        //public string ModuleCode { get; set; }
        //public string MenuName { get; set; }
        //public int SortOrder { get; set; }
        //public string ToolTip { get; set; }
        //public string florabank_ID { get; set; }
        //public string NavigateUrl { get; set; }
        //public string MenuNameIslamic { get; set; }
        //public string IslamicYN { get; set; }
        //public string ToolTipIslamic { get; set; }
        //public int Status { get; set; }


        public string MenuID { get; set; }
        public string ParentId { get; set; }
        public string ModuleCode { get; set; }
        public string MenuName { get; set; }
        public string SortOrder { get; set; }
        public string ToolTip { get; set; }
        public string Florabank_ID { get; set; }
        public string NavigateUrl { get; set; }
        public string MenuNameIslamic { get; set; }
        public string IslamicYN { get; set; }
        public string ToolTipIslamic { get; set; }
        public string IsPermitted { get; set; }
        public string IsAddPermitted { get; set; }
        public string IsEditPermitted { get; set; }
        public string IsDeletePermitted { get; set; }
        public int Status { get; set; }
        public string FormID { get; set; }
        public string BLAZOR_URL { get; set; } = "";

        public bool checkedYN { get; set; } = false;



    }
}
