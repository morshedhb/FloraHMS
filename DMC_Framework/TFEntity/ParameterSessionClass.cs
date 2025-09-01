using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using TFEntity.AppSettings;
using TFEntity.General;
using TFEntity.popup;
using TFEntity.PAD;
using TFEntity.SessionEntity;
using TFEntity.SessionEntity.Voucher;
using TFEntity.Voucher;

namespace TFEntity
{
    //public class ParameterSessionClass
    public class ParameterSessionClass
    {
        public string ClientID { get; set; }
        public bool isSwiftCompliance { get; set; }
        public string DatabaseType { get; set; }
        public DateTime ServerDate { get; set; }
        //public DataTable UserMenuDT { get; set; }
        public Users CurrentUser { get; set; }
        public GeneralInfo generalInfo { get; set; }
        public Voucher_SessionEntity VoucherSessionEntity { get; set; }
        public LiabilityVoucher_SessionEntity LiabilityVoucherSessionEntity { get; set; }
        public Object ExtraObject { get; set; }
        public ApplicationSettings appSettings { get; set; }

        public TFMonthlyReturn_SessionEntity TFReturn_Session { get; set; }


        public ABP_SessionEntity abp { get; set; }
        public LiabilityVoucher_ControlSessionEntity LiabilityControl_Session { get; set; }


    }
}
