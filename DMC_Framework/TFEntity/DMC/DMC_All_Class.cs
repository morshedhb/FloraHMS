using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using TFEntity.DMC.Voucher;

namespace TFEntity.DMC
{
    [Serializable]
    public class DMC_All_Class
    {

        //public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
        //    string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)


        public string FormID { get; set; } = "";
        public FormMaster fMaster { get; set; }
        public List<FormFields> Fields_List { get; set; }
        public string Edit_RID { get; set; } = "";
        public string ChargeVoucherInfo { get; set; } = "";
        public string MarginVoucherInfo { get; set; } = "";
        public List<FieldValues> paramValuesList { get; set; }
        public string CommonVoucherInfo { get; set; } = "";
        public MySession mSession { get; set; }

        public string OperationName { get; set; } = "SAVE";
        public string AuthorizeKey { get; set; } = "";
        public List<Form_Operation> fOperation { get; set; }

        public DataTable dt { get; set; } = new DataTable();


        public FormFields Fields { get; set; } = new FormFields();
        public string vCode { get; set; }
        public string vMsg { get; set; }
        //public DataTable rvDt { get; set; }


        public string RetrunMessageAfterSAVEOperation { get; set; } = "";// this message will be with till(~) signe for specially save and update opration
        
        public object otherObject { get; set; }

        public DMC_Button_Entity btn { get; set; }// for user define UI button events only.



        public string DLL_Path { get; set; }
        public string Logic_Class { get; set; }
        public string Function_Name { get; set; }




		public string DoFind_Text { get; set; }
		public List<string> DoFind_ReturnMessageList { get; set; }


		public string VoucherOperationType { get; set; }
        public Liability_Voucher_Entity liability_Voucher { get; set; }
        public Voucher_Common_Entity voucher_Common_Info { get; set; }

        public DMC_GridUI_Entity gridCell { get; set; }

        public DataTable Auth_rvDt { get; set; } = new DataTable();

        public string CommandName { get; set; } // for EXEC_OTHER_COMMAND execution


        //#region for Authorize detail info
        ////public DataTable AuthInfoSubJobDt { get; set; }
        //public DataTable unAuthDt { get; set; }
        ////public DataRow UnAuth_SelectedRow { get; set; }


        //#endregion



    }
}
