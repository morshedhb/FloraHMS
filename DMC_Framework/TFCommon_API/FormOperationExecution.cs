using FBUtility;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;
using TFEntity;
using TFEntity.DMC;
using TFEntity.DataService;
using TFEntity.DMC.Voucher;
using TF_Common_Logics;
using TFEntity.SessionEntity.Voucher;
using DB_Objects.SP;
using System.Net.Sockets;
using Microsoft.SqlServer.Server;
using System.Collections;
using Microsoft.AspNetCore.Http;
using TFDataService.Common;
using FB_DB_Query;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Reflection.Metadata;

namespace TFCommon_API
{
	public class FormOperationExecution
	{

		public string doSave(DMC_All_Class frm)
		{
			string rv = "";
			string opMethodName = "";


			if (frm.OperationName == "SAVE")
			{
				opMethodName = frm.fMaster.Save_Func_Name;
			}
			else if (frm.OperationName == "UPDATE")
			{
				opMethodName = frm.fMaster.Update_Func_Name;
			}
			else if (frm.OperationName == "DELETE")
			{
				opMethodName = frm.fMaster.Del_Func_Name;
			}
			else if (frm.OperationName == "UD_UI_BTN_CLICK")
			{
				opMethodName = frm.btn.buttonClickEvent;
			}
			else if (frm.OperationName == "DOCOPY")
			{
				opMethodName = frm.fMaster.CopyEvent;
			}


			//Save using FrontEnd Logics
			frm.fMaster.AddConsoleLog($@"Starting Custome Save Opertion.");


			/* Live Working Code commented at 22-07-2023 by Zaman
            AssemblyName assemblyName = new AssemblyName();

            if (File.Exists(frm.fMaster.DLL_Path))
            {
                assemblyName = AssemblyLoadContext.GetAssemblyName(frm.fMaster.DLL_Path);
            }
            else
            {
                Assembly currentAssem = Assembly.GetExecutingAssembly();
                string currntPath = currentAssem.Location;
                string dllPath = currntPath.Replace("TFCommon_API.dll", "");
                var path = Path.Combine(dllPath, frm.fMaster.DLL_Path);
                assemblyName = AssemblyLoadContext.GetAssemblyName(path);
            }
            //var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
            var assembly = Assembly.Load(assemblyName);
            var type = assembly.GetType(frm.fMaster.Logic_Class);
            object instance = Activator.CreateInstance(type);

            */





			string path = "";
			string codeBase = Assembly.GetExecutingAssembly().CodeBase;
			UriBuilder uri = new UriBuilder(codeBase);
			string currntPath = Uri.UnescapeDataString(uri.Path);
			currntPath = Path.GetDirectoryName(currntPath);


			string dllPath = currntPath.Replace("TFCommon_API.dll", "");
			path = Path.Combine(dllPath, frm.fMaster.DLL_Path);

			var asl = new AssemblyLoader();
			var asm = asl.LoadFromAssemblyPath(path);


			var type = asm.GetType(frm.fMaster.Logic_Class);
			if (type == null)
			{
				var allTypes = asm.GetSuccesfullyLoadedTypes();
				if (allTypes != null)
				{
					type = allTypes.FirstOrDefault(r => r.FullName == frm.fMaster.Logic_Class);
				}
			}
			object instance = Activator.CreateInstance(type);










			if (frm.OperationName == "DELETE")
			{
				MethodInfo method = type.GetMethod(opMethodName);
				rv = (string)method.Invoke(instance, new object[] { frm.fMaster, frm.Fields_List, frm.Edit_RID, frm.mSession });
			}
			else if (frm.OperationName == "UD_UI_BTN_CLICK")
			{
				MethodInfo method = type.GetMethod(opMethodName);
				rv = (string)method.Invoke(instance, new object[] { frm.btn, frm.fMaster, frm.Fields_List, frm.Edit_RID, frm.paramValuesList, frm.mSession });
			}
			else
			{
				MethodInfo method = type.GetMethod(opMethodName);
				//bid 08-01-2022 rv = (string)method.Invoke(instance, new object[] { FormID,fMaster, fParameters, mSession });

				rv = (string)method.Invoke(instance, new object[] { frm.FormID, frm.fMaster, frm.Fields_List, frm.Edit_RID, frm.ChargeVoucherInfo, frm.MarginVoucherInfo, frm.paramValuesList, frm.CommonVoucherInfo, frm.mSession });
			}

			frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rv}");



			return rv;

		}

		public List<string> doFind(DMC_All_Class frm)
		{
			List<string> rvList = new List<string>();
			string opMethodName = frm.fMaster.Find_Func_Name;

			frm.fMaster.AddConsoleLog($@"Starting Custome Save Opertion.");


			string path = "";
			string codeBase = Assembly.GetExecutingAssembly().CodeBase;
			UriBuilder uri = new UriBuilder(codeBase);
			string currntPath = Uri.UnescapeDataString(uri.Path);
			currntPath = Path.GetDirectoryName(currntPath);


			string dllPath = currntPath.Replace("TFCommon_API.dll", "");
			path = Path.Combine(dllPath, frm.fMaster.DLL_Path);

			var asl = new AssemblyLoader();
			var asm = asl.LoadFromAssemblyPath(path);


			var type = asm.GetType(frm.fMaster.Logic_Class);
			if (type == null)
			{
				var allTypes = asm.GetSuccesfullyLoadedTypes();
				if (allTypes != null)
				{
					type = allTypes.FirstOrDefault(r => r.FullName == frm.fMaster.Logic_Class);
				}
			}
			object instance = Activator.CreateInstance(type);


			//string findText, FormMaster fMaster, List<FormFields> fParameters, MySession mSession, List<FieldValues> ParamValuesList
			MethodInfo method = type.GetMethod(opMethodName);
			rvList = (List<string>)method.Invoke(instance, new object[] { frm.DoFind_Text, frm.fMaster, frm.Fields_List, frm.mSession, frm.paramValuesList });


			frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rvList}");



			return rvList;

		}

		public DataTable doAuth(DMC_All_Class frm)
		{
			DataTable rvDt = new DataTable();

			string APP_DB = "APP_DB".getSettingsValue();
			string DMC_DB = "DMC_DB".getSettingsValue();
			string LOG_DB = "LOG_DB".getSettingsValue();
			if (DMC_DB.isNullOrEmpty())
			{
				DMC_DB = "SeegmaHMS";
			}


			if (frm.fMaster.FormID == "ALL_AUTH")
			{
				string accountNo = frm.AuthorizeKey;
				string moudule = "";
				string SelectedFormId = "";


				DataRow[] drs = frm.fMaster.unAuthDt.Select($@"Accountno = '{accountNo}'");
				if (drs != null && drs.Length > 0)
				{
					moudule = drs[0]["Module"].toString();
					SelectedFormId = drs[0]["FormId"].toString();
				}


				string sql = $@"SELECT * FROM Form_Operation_Sub_Job WHERE FormID = '{SelectedFormId}' AND Function_Name = '{frm.dt.Rows[0]["Function_Name"].toString()}'";
				DataTable dt = new CommonDataService().ReturnDataTableBySQL(sql, DMC_DB);

				if (dt.hasRow())
				{



					string DBdllPath = dt.Rows[0]["DLL_Path"].toString();

					string path = "";
					string codeBase = Assembly.GetExecutingAssembly().CodeBase;
					UriBuilder uri = new UriBuilder(codeBase);
					string currntPath = Uri.UnescapeDataString(uri.Path);
					currntPath = Path.GetDirectoryName(currntPath);


					string dllPath = currntPath.Replace("TFCommon_API.dll", "");
					path = Path.Combine(dllPath, DBdllPath);

					var asl = new AssemblyLoader();
					var asm = asl.LoadFromAssemblyPath(path);


					var type = asm.GetType(dt.Rows[0]["Logic_Class"].toString());////asm.GetType(frm.fMaster.Logic_Class);
					if (type == null)
					{
						var allTypes = asm.GetSuccesfullyLoadedTypes();
						if (allTypes != null)
						{
							type = allTypes.FirstOrDefault(r => r.FullName == dt.Rows[0]["Logic_Class"].toString());
						}
					}
					object instance = Activator.CreateInstance(type);


					MethodInfo method = type.GetMethod(dt.Rows[0]["Function_Name"].toString());//type.GetMethod(fMaster.Save_Func_Name);

					FormMaster fMaster = new FormMaster();
					List<FormFields> fList = new List<FormFields>();

					sql = $@"SELECT * FROM FormMstr WHERE FormID='{SelectedFormId}'";
					dt = sql.getDataTable(DMC_DB);
					if (dt.hasRow())
					{
						fMaster = dt.ToConvetList<FormMaster>().FirstOrDefault();
                        fMaster.mSession = frm.fMaster.mSession;
					}

					sql = $@"SELECT * FROM FormFields WHERE FormID='{SelectedFormId}'";
					dt = sql.getDataTable(DMC_DB);
					if (dt.hasRow())
					{
						fList = dt.ToConvetList<FormFields>();

					}

					//rvDt = (DataTable)method.Invoke(instance, new object[] { frm.fMaster, frm.Fields_List, frm.fOperation, frm.AuthorizeKey, frm.mSession });

					rvDt = (DataTable)method.Invoke(instance, new object[] { fMaster, fList, frm.fOperation, frm.AuthorizeKey, frm.mSession });
				}




			}
			else
			{
				// for others as previous individual screen


				string DBdllPath = frm.dt.Rows[0]["DLL_Path"].toString();


				/* working code commented at 23-07-2023
                AssemblyName assemblyName = new AssemblyName();
                if (File.Exists(DBdllPath))
                {
                    assemblyName = AssemblyLoadContext.GetAssemblyName(DBdllPath);
                }
                else
                {
                    Assembly currentAssem = Assembly.GetExecutingAssembly();
                    string currntPath = currentAssem.Location;
                    string dllPath = currntPath.Replace("TFCommon_API.dll", "");
                    var path = Path.Combine(dllPath, DBdllPath);
                    assemblyName = AssemblyLoadContext.GetAssemblyName(path);
                }

                var assembly = Assembly.Load(assemblyName);
                var type = assembly.GetType(frm.dt.Rows[0]["Logic_Class"].toString());//assembly.GetType(fMaster.Logic_Class);
                object instance = Activator.CreateInstance(type);
                */

				string path = "";
				string codeBase = Assembly.GetExecutingAssembly().CodeBase;
				UriBuilder uri = new UriBuilder(codeBase);
				string currntPath = Uri.UnescapeDataString(uri.Path);
				currntPath = Path.GetDirectoryName(currntPath);


				string dllPath = currntPath.Replace("TFCommon_API.dll", "");
				path = Path.Combine(dllPath, DBdllPath);

				var asl = new AssemblyLoader();
				var asm = asl.LoadFromAssemblyPath(path);


				var type = asm.GetType(frm.dt.Rows[0]["Logic_Class"].toString());////asm.GetType(frm.fMaster.Logic_Class);
				if (type == null)
				{
					var allTypes = asm.GetSuccesfullyLoadedTypes();
					if (allTypes != null)
					{
						type = allTypes.FirstOrDefault(r => r.FullName == frm.dt.Rows[0]["Logic_Class"].toString());
					}
				}
				object instance = Activator.CreateInstance(type);





				MethodInfo method = type.GetMethod(frm.dt.Rows[0]["Function_Name"].toString());//type.GetMethod(fMaster.Save_Func_Name);


				rvDt = (DataTable)method.Invoke(instance, new object[] { frm.fMaster, frm.Fields_List, frm.fOperation, frm.AuthorizeKey, frm.mSession });
			}

			return rvDt;
		}


		public DMC_All_Class DoLossFocus(DMC_All_Class frm)
		{
			DMC_All_Class rv = new DMC_All_Class();


			//AssemblyName assemblyName = new AssemblyName();

			//if (File.Exists(frm.fMaster.DLL_Path))
			//{
			//	assemblyName = AssemblyLoadContext.GetAssemblyName(frm.fMaster.DLL_Path);
			//}
			//else
			//{
			//	Assembly currentAssem = Assembly.GetExecutingAssembly();
			//	string currntPath = currentAssem.Location;
			//	string dllPath = currntPath.Replace("TFCommon_API.dll", "");
			//	var path = Path.Combine(dllPath, frm.fMaster.DLL_Path);
			//	assemblyName = AssemblyLoadContext.GetAssemblyName(path);
			//}


			//var assembly = Assembly.Load(assemblyName);
			//var type = assembly.GetType(frm.fMaster.Logic_Class);
			//object instance = Activator.CreateInstance(type);

			string path = "";
			string codeBase = Assembly.GetExecutingAssembly().CodeBase;
			UriBuilder uri = new UriBuilder(codeBase);
			string currntPath = Uri.UnescapeDataString(uri.Path);
			currntPath = Path.GetDirectoryName(currntPath);


			string dllPath = currntPath.Replace("TFCommon_API.dll", "");
			path = Path.Combine(dllPath, frm.fMaster.DLL_Path);

			var asl = new AssemblyLoader();
			var asm = asl.LoadFromAssemblyPath(path);


			var type = asm.GetType(frm.fMaster.Logic_Class);
			if (type == null)
			{
				var allTypes = asm.GetSuccesfullyLoadedTypes();
				if (allTypes != null)
				{
					type = allTypes.FirstOrDefault(r => r.FullName == frm.fMaster.Logic_Class);
				}
			}
			object instance = Activator.CreateInstance(type);



			if (frm.OperationName == "FORMLOAD")
			{
				//fMaster, fParameters, paramValuesList, vCode, vMsg, mSession
				MethodInfo method = type.GetMethod(frm.fMaster.Load_Func_Name);
				rv = (DMC_All_Class)method.Invoke(instance, new object[] { frm.fMaster, frm.Fields_List, frm.paramValuesList, frm.vCode, frm.vMsg, frm.mSession });
			}
			else if (frm.OperationName == "LOSSFOCUS_SUBJOB")
			{
				//FormFields p, List<FormFields> fParameters, FormMaster fMaster, List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession
				MethodInfo method = type.GetMethod(frm.Function_Name);
				rv = (DMC_All_Class)method.Invoke(instance, new object[] { frm.Fields, frm.Fields_List, frm.fMaster, frm.paramValuesList, frm.vCode, frm.vMsg, frm.mSession });
			}
			else
			{
				MethodInfo method = type.GetMethod(frm.fMaster.Lost_Focus_Func_Name);
				//commented at 23-07-2023
				rv = (DMC_All_Class)method.Invoke(instance, new object[] { frm.Fields, frm.Fields_List, frm.fMaster, frm.paramValuesList, frm.vCode, frm.vMsg, frm.mSession });
				//frm = (DMC_All_Class)method.Invoke(instance, new object[] { frm.Fields, frm.Fields_List, frm.fMaster, frm.paramValuesList, frm.vCode, frm.vMsg, frm.mSession });
			}


			//return rv;//commented at 23-07-2023
			frm.vCode = rv.vCode;
			frm.vMsg = rv.vMsg;
			return frm;

		}

		public DMC_All_Class DoLossFocus_SubJob(DMC_All_Class frm)
		{
			DMC_All_Class rv = new DMC_All_Class();

			string path = "";
			string codeBase = Assembly.GetExecutingAssembly().CodeBase;
			UriBuilder uri = new UriBuilder(codeBase);
			string currntPath = Uri.UnescapeDataString(uri.Path);
			currntPath = Path.GetDirectoryName(currntPath);


			string dllPath = currntPath.Replace("TFCommon_API.dll", "");
			path = Path.Combine(dllPath, frm.DLL_Path);

			var asl = new AssemblyLoader();
			var asm = asl.LoadFromAssemblyPath(path);


			var type = asm.GetType(frm.Logic_Class);
			if (type == null)
			{
				var allTypes = asm.GetSuccesfullyLoadedTypes();
				if (allTypes != null)
				{
					type = allTypes.FirstOrDefault(r => r.FullName == frm.Logic_Class);
				}
			}
			object instance = Activator.CreateInstance(type);



			if (frm.OperationName == "LOSSFOCUS_SUBJOB")
			{
				//FormFields p, List<FormFields> fParameters, FormMaster fMaster, List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession
				MethodInfo method = type.GetMethod(frm.Function_Name);
				rv = (DMC_All_Class)method.Invoke(instance, new object[] { frm.Fields, frm.Fields_List, frm.fMaster, frm.paramValuesList, frm.vCode, frm.vMsg, frm.mSession });
			}


			frm.vCode = rv.vCode;
			frm.vMsg = rv.vMsg;
			return frm;

		}



		//Working Code Commented at 26-07-2023
		//public DMC_All_Class DoLossFocus(DMC_All_Class frm)
		//{
		//	DMC_All_Class rv = new DMC_All_Class();


		//	AssemblyName assemblyName = new AssemblyName();

		//	if (File.Exists(frm.fMaster.DLL_Path))
		//	{
		//		assemblyName = AssemblyLoadContext.GetAssemblyName(frm.fMaster.DLL_Path);
		//	}
		//	else
		//	{
		//		Assembly currentAssem = Assembly.GetExecutingAssembly();
		//		string currntPath = currentAssem.Location;
		//		string dllPath = currntPath.Replace("TFCommon_API.dll", "");
		//		var path = Path.Combine(dllPath, frm.fMaster.DLL_Path);
		//		assemblyName = AssemblyLoadContext.GetAssemblyName(path);
		//	}


		//	var assembly = Assembly.Load(assemblyName);
		//	var type = assembly.GetType(frm.fMaster.Logic_Class);
		//	object instance = Activator.CreateInstance(type);



		//	if(frm.OperationName == "FORMLOAD")
		//	{
		//		//fMaster, fParameters, paramValuesList, vCode, vMsg, mSession
		//		MethodInfo method = type.GetMethod(frm.fMaster.Load_Func_Name);
		//		frm = (DMC_All_Class)method.Invoke(instance, new object[] { frm.fMaster, frm.Fields_List, frm.paramValuesList, frm.vCode, frm.vMsg, frm.mSession });
		//	}
		//	else
		//	{
		//		MethodInfo method = type.GetMethod(frm.fMaster.Lost_Focus_Func_Name);
		//		//commented at 23-07-2023
		//		//rv = (DMC_All_Class)method.Invoke(instance, new object[] { frm.Fields, frm.Fields_List, frm.fMaster, frm.paramValuesList, frm.vCode, frm.vMsg, frm.mSession });
		//		frm = (DMC_All_Class)method.Invoke(instance, new object[] { frm.Fields, frm.Fields_List, frm.fMaster, frm.paramValuesList, frm.vCode, frm.vMsg, frm.mSession });
		//	}


		//	//return rv;//commented at 23-07-2023
		//	return frm;

		//}

		public DMC_All_Class doVoucher(DMC_All_Class frm)
		{
			//Liability_Voucher_Entity rv = new Liability_Voucher_Entity();
			string opMethodName = "";

			if (frm.OperationName == "GET_LIABILITY_VOUCHER_INFO")
			{
				opMethodName = "getLiabilityVoucherInfo";
			}
			else if (frm.OperationName == "GET_VOUCHER_REF_NO")
			{
				opMethodName = "getVoucherReferenceNumber";
			}

			frm.fMaster.AddConsoleLog($@"Starting Custome Save Opertion.");


			string path = "";
			string codeBase = Assembly.GetExecutingAssembly().CodeBase;
			UriBuilder uri = new UriBuilder(codeBase);
			string currntPath = Uri.UnescapeDataString(uri.Path);
			currntPath = Path.GetDirectoryName(currntPath);


			string dllPath = currntPath.Replace("TFCommon_API.dll", "");
			path = Path.Combine(dllPath, frm.fMaster.Voucher_DLL_Path);

			var asl = new AssemblyLoader();
			var asm = asl.LoadFromAssemblyPath(path);


			var type = asm.GetType(frm.fMaster.Voucher_Class);
			if (type == null)
			{
				var allTypes = asm.GetSuccesfullyLoadedTypes();
				if (allTypes != null)
				{
					type = allTypes.FirstOrDefault(r => r.FullName == frm.fMaster.Voucher_Class);
				}
			}
			object instance = Activator.CreateInstance(type);


			//fMaster, fParameters, ddSelectedValue

			if (frm.OperationName == "GET_LIABILITY_VOUCHER_INFO")
			{
				MethodInfo method = type.GetMethod(opMethodName);
				Liability_Voucher_Entity rv = (Liability_Voucher_Entity)method.Invoke(instance, new object[] { frm.fMaster, frm.Fields_List, frm.VoucherOperationType });
				frm.liability_Voucher = rv;
				frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rv}");
			}
			else if (frm.OperationName == "GET_VOUCHER_REF_NO")
			{
				MethodInfo method = type.GetMethod(opMethodName);
				Voucher_Common_Entity rv = (Voucher_Common_Entity)method.Invoke(instance, new object[] { frm.fMaster, frm.Fields_List, frm.VoucherOperationType });
				frm.voucher_Common_Info = rv;
				frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rv}");
			}




			return frm;

		}

		public DMC_All_Class doOtherEvent(DMC_All_Class frm)
		{
			//Liability_Voucher_Entity rv = new Liability_Voucher_Entity();
			string opMethodName = "";

			frm.fMaster.AddConsoleLog($@"Starting Custome Save Opertion.");


			string path = "";
			string codeBase = Assembly.GetExecutingAssembly().CodeBase;
			UriBuilder uri = new UriBuilder(codeBase);
			string currntPath = Uri.UnescapeDataString(uri.Path);
			currntPath = Path.GetDirectoryName(currntPath);


			string dllPath = currntPath.Replace("TFCommon_API.dll", "");
			path = Path.Combine(dllPath, frm.DLL_Path);

			var asl = new AssemblyLoader();
			var asm = asl.LoadFromAssemblyPath(path);


			var type = asm.GetType(frm.Logic_Class);
			if (type == null)
			{
				var allTypes = asm.GetSuccesfullyLoadedTypes();
				if (allTypes != null)
				{
					type = allTypes.FirstOrDefault(r => r.FullName == frm.Logic_Class);
				}
			}
			object instance = Activator.CreateInstance(type);


			//fMaster, fParameters, paramValuesList

			if (frm.OperationName.In("ADD_NEW_ROW"))
			{
				MethodInfo method = type.GetMethod(frm.Function_Name);
				string rv = (string)method.Invoke(instance, new object[] { frm.fMaster, frm.Fields_List, frm.paramValuesList });
				frm.RetrunMessageAfterSAVEOperation = rv;
				frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rv}");
			}
			else if (frm.OperationName.In("ADD_NEW_ROW_GRID_CONTROL"))
			{
				//field, fMaster, fParameters, paramValuesList
				MethodInfo method = type.GetMethod(frm.Function_Name);
				string rv = (string)method.Invoke(instance, new object[] { frm.Fields, frm.fMaster, frm.Fields_List, frm.paramValuesList });
				frm.RetrunMessageAfterSAVEOperation = rv;
				frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rv}");
			}
			else if (frm.OperationName.In("DO_LOSS_FOCUS_GRID"))
			{
				//gridCell, fParameters, fMaster, paramValuesList
				MethodInfo method = type.GetMethod(frm.Function_Name);
				string rv = (string)method.Invoke(instance, new object[] { frm.gridCell, frm.Fields_List, frm.fMaster, frm.paramValuesList });
				frm.RetrunMessageAfterSAVEOperation = rv;
				frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rv}");
			}
			else if (frm.OperationName.In("DO_LOSS_FOCUS_GRID_WITH_INPUT"))
			{
				//gridCell, fParameters, fMaster, paramValuesList
				MethodInfo method = type.GetMethod(frm.Function_Name);
				string rv = (string)method.Invoke(instance, new object[] { frm.gridCell, frm.Fields_List, frm.fMaster, frm.paramValuesList });
				frm.RetrunMessageAfterSAVEOperation = rv;
				frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rv}");
			}
			else if (frm.OperationName.In("DO_VALIDATE"))
			{
				//string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession
				MethodInfo method = type.GetMethod(frm.Function_Name);
				string rv = (string)method.Invoke(instance, new object[] { frm.FormID, frm.fMaster, frm.Fields_List, frm.Edit_RID, frm.mSession });
				frm.RetrunMessageAfterSAVEOperation = rv;
				frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rv}");
			}
			else if (frm.OperationName.In("FORM_TOOLBAR_OTHER_OPERATION"))
			{
				MethodInfo method = type.GetMethod(frm.Function_Name);
				string rv = (string)method.Invoke(instance, new object[] { frm.fMaster, frm.Fields_List, frm.paramValuesList, frm.mSession });
				frm.RetrunMessageAfterSAVEOperation = rv;
				frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rv}");
			}
			//else if (frm.OperationName.In("GET_AUTH_DETAIL_INFO"))
			//{
			//             //FormMaster fMaster, List<FormFields> fParameters, string AuthorizeKey, MySession mSession, DataTable unAuthDt
			//             MethodInfo method = type.GetMethod(frm.Function_Name);
			//	DataTable rv = (DataTable)method.Invoke(instance, new object[] { frm.fMaster, frm.Fields_List, frm.AuthorizeKey, frm.mSession, frm.unAuthDt });
			//	frm.rvDt = rv;
			//	frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rv}");
			//}
			else if (frm.OperationName.In("EXEC_OTHER_COMMAND"))
			{
                //string CommandName, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, List<Form_Operation> fOperation, string authorizeKey
                MethodInfo method = type.GetMethod(frm.Function_Name);
				string rv = (string)method.Invoke(instance, new object[] { frm.CommandName, frm.fMaster, frm.Fields_List, frm.paramValuesList, frm.fOperation, frm.AuthorizeKey });
				frm.RetrunMessageAfterSAVEOperation = rv;
				frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rv}");
			}
			else if (frm.OperationName.In("LISTBOX_SELECT_ITEM"))
			{
				//FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, List<FieldValues> ParamValuesList
				MethodInfo method = type.GetMethod(frm.Function_Name);
				string rv = (string)method.Invoke(instance, new object[] { frm.fMaster, frm.Fields_List,frm.Edit_RID, frm.paramValuesList});
				frm.RetrunMessageAfterSAVEOperation = rv;
				frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rv}");
			}
			else if (frm.OperationName.In("GRID_BTN_CLICK"))
			{
				//string CommandName, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, List<Form_Operation> fOperation, string authorizeKey
				MethodInfo method = type.GetMethod(frm.Function_Name);
				string rv = (string)method.Invoke(instance, new object[] { frm.fMaster, frm.Fields_List, frm.paramValuesList, frm.AuthorizeKey, frm.gridCell });
				frm.RetrunMessageAfterSAVEOperation = rv;
				frm.fMaster.AddConsoleLog($@"Ending Custome {frm.OperationName} Opertion with result as >> {rv}");
			}


			return frm;

		}



//        public async Task LoadDropDown(FormFields field, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList)
        public DMC_All_Class LoadDropDown(DMC_All_Class frm)
        {
            frm.fMaster.AddConsoleLog($@"Starting Execute Method Of Load Drop Down");
            try
            {
				string APP_DB = "APP_DB".getSettingsValue();
				string DMC_DB = "DMC_DB".getSettingsValue();
				string LOG_DB = "LOG_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}

				string app_db_name = "APP_DB".getSettingsValue();
                List<FormFields> allFields = frm.Fields_List.DeepCopy();


                List<FormFields> dd_Fields = frm.Fields_List.Where(r => r.Control_Type == "DD").OrderBy(o => o.SortOrder).ToList();
                if (dd_Fields != null && dd_Fields.Count > 0)
                {
                    foreach (FormFields field in dd_Fields)
                    {
                        //List<FieldValues> rvList = new List<FieldValues>();

                        List<FieldValues> TemprvList = new List<FieldValues>();
                        DataTable dt1 = new DataTable();
                        string sql = "";
                        DataTable dt = new DataTable();
                        string LocalDev_YN = "N";


                        sql = $@"SELECT * FROM FX_FormFieldValues WHERE RID = '{field.RID}'";
                        //DataTable dt_Local = dataService.getDataTable_Ext(sql, "SeegmaHMS");

                        frm.fMaster.AddConsoleLog("executing Query as");
                        frm.fMaster.AddConsoleLog(sql.DoEncrypt_Log());
						DataTable dt_Local = new CommonDataService().ReturnDataTableBySQL(sql, DMC_DB);
                        frm.fMaster.AddConsoleLog("Query execute Successfully");

                        if (dt_Local.hasRow())
                        {
                            //For Local Dev
                            dt = dt_Local;
                            LocalDev_YN = "Y";
                        }
                        else
                        {
                            sql = $@"SELECT * FROM FormFieldValues WHERE RID = '{field.RID}'";
                            //DataTable dt_Core = dataService.getDataTable(sql);

                            frm.fMaster.AddConsoleLog("executing Query as");
                            frm.fMaster.AddConsoleLog(sql.DoEncrypt_Log());
                            DataTable dt_Core = new CommonDataService().ReturnDataTableBySQL(sql, DMC_DB);
                            frm.fMaster.AddConsoleLog("Query execute Successfully");


                            dt = dt_Core;
                            LocalDev_YN = "N";
                        }

                        if (dt.hasRow())
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                string RID = dr["RID"].toString();
                                string sqlForValue = dr["ValueSource"].toString();
                                string Value_Type = dr["Value_Type"].toString();

                                if (RID == field.RID)
                                {
                                    frm.paramValuesList.RemoveAll(x => x.RID == RID);

                                    if (Value_Type == "STATIC")
                                    {
                                        dt1 = new DataTable();

                                        Dictionary<string, object> pDic = new Dictionary<string, object>();
                                        pDic.Add("@RowData", sqlForValue);
                                        pDic.Add("@Delimeter1", "~");
                                        pDic.Add("@Delimeter2", "#");

                                        dt1 = pDic.InnerSplitString();

                                        foreach (DataColumn dc in dt1.Columns)
                                        {
                                            if (dc.ColumnName == "Col1")
                                            {
                                                dc.ColumnName = "DataText";
                                            }

                                            if (dc.ColumnName == "Col2")
                                            {
                                                dc.ColumnName = "DataValue";
                                            }
                                        }

                                    }
                                    else
                                    {
                                        dt1 = new DataTable();

                                        if (sqlForValue.Contains("{0}"))
                                        {
                                            #region for SP

                                            //List<FormFields> allFields = wsp_getFormParameters4InputList(fMaster, fMaster.mSession);//commented at 04-12-2023
                                            //List<FormFields> allFields = frm.Fields_List.DeepCopy();//commented and declared as global

                                            string QuerySource = sqlForValue;
                                            string pSql = "";
                                            DataTable dt_dd = new DataTable();

                                            if (LocalDev_YN == "Y")
                                            {
                                                pSql = string.Format(@"select * from FX_Form_DDFill_Parameters where RID = '{0}'", RID);
                                                frm.fMaster.AddConsoleLog("executing Query as");
                                                frm.fMaster.AddConsoleLog(pSql.DoEncrypt_Log());
                                                dt_dd = new CommonDataService().ReturnDataTableBySQL(pSql, DMC_DB);
                                                frm.fMaster.AddConsoleLog("Query execute Successfully");
                                            }
                                            else
                                            {
                                                pSql = string.Format(@"select * from wv_Form_DDFill_Parameters where RID = '{0}'", RID);
                                                frm.fMaster.AddConsoleLog("executing Query as");
                                                frm.fMaster.AddConsoleLog(pSql.DoEncrypt_Log());
                                                dt_dd = new CommonDataService().ReturnDataTableBySQL(pSql, DMC_DB);
                                                frm.fMaster.AddConsoleLog("Query execute Successfully");
                                            }

                                            List<Form_DDFill_Parameters> ddFilList = new List<Form_DDFill_Parameters>();

                                            ddFilList = dt_dd.ToConvetList<Form_DDFill_Parameters>();


                                            string[] values = new string[15];
                                            int i = 0;
                                            sql = "";
                                            foreach (Form_DDFill_Parameters ddf in ddFilList)
                                            {
                                                if (ddf.Value_Type == "SESSION")
                                                {
                                                    ddf.Value = frm.fMaster.mSession.getSessionValueByToken(frm.fMaster.mSession, ddf.Value_Keyword);
                                                }
                                                if (ddf.Value_Type == "STATIC")
                                                {
                                                    ddf.Value = ddf.Value_Keyword;
                                                }


                                                if (ddf.Value_Type == "FIELD")
                                                {
                                                    FormFields first = null;
                                                    if (frm.Fields_List.Any(r => r.RID == ddf.Value_Keyword)) //if field is visible
                                                    {
                                                        foreach (var r in frm.Fields_List)
                                                        {
                                                            if (r.RID == ddf.Value_Keyword)
                                                            {
                                                                first = r;
                                                                break;
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        foreach (var r in allFields)
                                                        {
                                                            if (r.RID == ddf.Value_Keyword)
                                                            {
                                                                first = r;
                                                                break;
                                                            }
                                                        }
                                                    }



                                                    if (first.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
                                                    {
                                                        ddf.Value = first.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
                                                    }
                                                    else
                                                    {
                                                        ddf.Value = first.FieldValue;
                                                    }
                                                }

                                                if (ddf.Value.isNullOrEmpty())
                                                {
                                                    values[i] = "";
                                                }
                                                else
                                                {
                                                    values[i] = ddf.Value;
                                                }

                                                i += 1;

                                            }


                                            #region Prepare SQL


                                            if (ddFilList.Count == 1)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 2)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 3)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 4)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 5)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 6)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 7)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 8)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 9)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 10)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 11)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 12)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 13)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 14)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"));
                                            }
                                            if (ddFilList.Count == 15)
                                            {
                                                sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"), values[14].Replace(",", "^"));
                                            }


                                            #endregion


                                            frm.fMaster.AddConsoleLog("executing Query as");
                                            frm.fMaster.AddConsoleLog(sql.DoEncrypt_Log());
                                            //dt1 = sql.getDataTable();
                                            dt1 = new CommonDataService().ReturnDataTableBySQL(sql, app_db_name);
                                            frm.fMaster.AddConsoleLog("Query execute Successfully");


                                            #endregion

                                        }
                                        else
                                        {
                                            frm.fMaster.AddConsoleLog("executing Query as");
                                            frm.fMaster.AddConsoleLog(sqlForValue.DoEncrypt_Log());
                                            //dt1 = getDataTable_Ext(sqlForValue);
                                            dt1 = new CommonDataService().ReturnDataTableBySQL(sqlForValue, app_db_name);
                                            frm.fMaster.AddConsoleLog("Query execute Successfully");
                                        }
                                    }


                                    TemprvList = dt1.ToConvetList<FieldValues>();
                                    foreach (var p in TemprvList)
                                    {
                                        p.RID = RID;
                                        p.ValueSource = sqlForValue;
                                    }

                                    frm.paramValuesList.AddRange(TemprvList);
                                    break;
                                }
                            }

                            var a = frm.Fields_List.FirstOrDefault(r => r.RID == field.RID);
                            if (a != null)
                            {
                                frm.Fields_List.FirstOrDefault(r => r.RID == field.RID).Control_Type = "DD";
                            }
                            field.Control_Type = "DD";
                        }
                    }
                }



            }
            catch (Exception ex)
            {
                QueryExecution.InsertError2DB("", ex.Message, "DMC Service LoadDropDown Method");
                frm.fMaster.AddConsoleLog($@"LoadDropDown Error: {ex.Message}.");
            }

            frm.fMaster.AddConsoleLog($@"Successfully Execute Method Of Load Drop Down");


			return frm;
        }





    }
}
