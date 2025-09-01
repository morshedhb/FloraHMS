using FB_DB_Query;
using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFEntity.DataService;
using TFEntity.DMC;
using TFEntity;
using System.Security.Cryptography;
using System.Collections;
using System.Data.SqlClient;

namespace Patient_Registration_Logics
{
	public class Registration_Service
	{

		public dynamic ValueChanged(FormFields p, List<FormFields> fList, FormMaster fMaster,
			List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
		{
			DMC_All_Class rv = new DMC_All_Class();
			string sql = "";
			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity();
			DataTable dt = new DataTable();

			#region Registration Type

			if (p.FormID == "PAREG01")
			{
				if ((p.RID == "PAREG0178" && p.FieldValue == "1462") || (p.RID == "PAREG0154") )
				{
					var a = fMaster.TabList.FirstOrDefault(r => r.TabID == 1009);
					if(a != null)
					{
						fMaster.TabList.FirstOrDefault(r => r.TabID == 1009).Visible_YN = "Y";
					}

					var target1 = fList.FirstOrDefault(x => x.RID == "PAREG0154");
					if (target1 != null)
					{
						target1.VisibleYN = "Y";
						target1.TabID = 1001;
                    }

					var target2 = fList.FirstOrDefault(x => x.RID == "PAREG0184");
					if (target2 != null)
					{
						target2.VisibleYN = "Y";
						target2.TabID = 1001;
					}

					var target3 = fList.FirstOrDefault(x => x.RID == "PAREG0185");
					if (target3 != null)
					{
						target3.VisibleYN = "Y";
						target3.TabID = 1001;
					}

					var target4 = fList.FirstOrDefault(x => x.RID == "PAREG0187");
					if (target4 != null)
					{
						target4.VisibleYN = "Y";
						target4.TabID = 1001;
					}

					var target5 = fList.FirstOrDefault(x => x.RID == "PAREG0188");
					if (target5 != null)
					{
						target5.VisibleYN = "Y";
						target5.TabID = 1001;
					}

				}
				else
				{
					var a = fMaster.TabList.FirstOrDefault(r => r.TabID == 1009);
					if (a != null)
					{
						fMaster.TabList.FirstOrDefault(r => r.TabID == 1009).Visible_YN = "N";
					}

					var target1 = fList.FirstOrDefault(x => x.RID == "PAREG0154");
					if (target1 != null)
					{
						target1.VisibleYN = "N";
						target1.FieldValue = "";
                        target1.FieldValue_Lable = "";
                    }

					var target2 = fList.FirstOrDefault(x => x.RID == "PAREG0184");
					if (target2 != null)
					{
						target2.VisibleYN = "N";
						target2.FieldValue = "-1";
                    }

					var target3 = fList.FirstOrDefault(x => x.RID == "PAREG0185");
					if (target3 != null)
					{
						target3.VisibleYN = "N";
						target3.FieldValue = "";
                    }

					var target4 = fList.FirstOrDefault(x => x.RID == "PAREG0187");
					if (target4 != null)
					{
						target4.VisibleYN = "N";
						target4.FieldValue = "";
                    }

					var target5 = fList.FirstOrDefault(x => x.RID == "PAREG0188");
					if (target5 != null)
					{
						target5.VisibleYN = "N";
						target5.FieldValue = "";
                    }
				}

			}


			#endregion

			rv.Fields = p;
			rv.Fields_List = fList;
			rv.paramValuesList = ParamValuesList;
			rv.fMaster = fMaster;
			rv.vCode = vCode;
			rv.vMsg = vMsg;

			return rv;

		}


		#region Loss focus Event Method example

		//public dynamic ValueChanged(FormFields p, List<FormFields> fList, FormMaster fMaster,
		//   List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
		//{
		//	DMC_All_Class rv = new DMC_All_Class();
		//	string sql = "";
		//	string apiUrl = "";
		//	SpExecute_Entity pObj = new SpExecute_Entity();
		//	DataTable dt = new DataTable();

		//	#region Customer Name

		//	if (p.FieldIndex == 23)
		//	{
		//		//Your logics
		//	}


		//	#endregion






		//	rv.Fields = p;
		//	rv.Fields_List = fList;
		//	rv.paramValuesList = ParamValuesList;
		//	rv.fMaster = fMaster;
		//	rv.vCode = vCode;
		//	rv.vMsg = vMsg;

		//	return rv;

		//}


		#endregion



		public dynamic Form_OnLoad(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, string vCode, string vMsg, MySession mSession)
		{
			DMC_All_Class rv = new DMC_All_Class();
			string sql = "";
			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity();
			DataTable dt = new DataTable();

			FormFields p = new FormFields();
			// Do here form load event logics





			var a = fMaster.TabList.FirstOrDefault(r => r.TabID == 1009);
			if (a != null)
			{
				fMaster.TabList.FirstOrDefault(r => r.TabID == 1009).Visible_YN = "N";
			}






            //Retryn Area
            //rv.Fields = p;
            rv.Fields_List = fParameters;
			rv.paramValuesList = paramValuesList;
			rv.fMaster = fMaster;
			rv.vCode = vCode;
			rv.vMsg = vMsg;

			return rv;
		}




	}
}
