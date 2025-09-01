using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFEntity.API;
using TFEntity.Common;
using TFEntity.DMC;
using FB_DB_Query;
using FBUtility;
using System.Xml.Linq;
using System.Security.Cryptography;
using Microsoft.SqlServer.Server;
using System.Reflection;
using System.IO;
using OfficeOpenXml.Utils;
using System.Runtime.CompilerServices;

namespace DB_Objects
{
	public static class Static_XML_Data
	{
		public static bool isReCache { get; set; } = false;


		#region static propertise 
		public static List<form_api_master> form_api_master_List { get; set; } = new List<form_api_master>();
		public static List<form_api_operation> form_api_operation_List { get; set; } = new List<form_api_operation>();
		public static List<Form_AutoFill_Parameters> Form_AutoFill_Parameters_List { get; set; } = new List<Form_AutoFill_Parameters>();
		public static List<form_command_reg> form_command_reg_List { get; set; } = new List<form_command_reg>();
		public static List<Form_DDFill_Parameters> Form_DDFill_Parameters_List { get; set; } = new List<Form_DDFill_Parameters>();
		public static List<Form_Developers> Form_Developers_List { get; set; } = new List<Form_Developers>();
		public static List<form_enquiry_tbl_reg> form_enquiry_tbl_reg_List { get; set; } = new List<form_enquiry_tbl_reg>();
		public static List<form_innerForms> form_innerForms_List { get; set; } = new List<form_innerForms>();
		public static List<Form_Local_Lang> Form_Local_Lang_List { get; set; } = new List<Form_Local_Lang>();
		public static List<Form_Meta_Info> Form_Meta_Info_List { get; set; } = new List<Form_Meta_Info>();
		public static List<Form_MetaData_Master> Form_MetaData_Master_List { get; set; } = new List<Form_MetaData_Master>();
		public static List<Form_Modify_Info> Form_Modify_Info_List { get; set; } = new List<Form_Modify_Info>();
		public static List<Form_Operation> Form_Operation_List { get; set; } = new List<Form_Operation>();
		public static List<Form_Operation_Sub_Job> Form_Operation_Sub_Job_List { get; set; } = new List<Form_Operation_Sub_Job>();
		public static List<Form_template> Form_template_List { get; set; } = new List<Form_template>();
		public static List<Form_Text_Replace> Form_Text_Replace_List { get; set; } = new List<Form_Text_Replace>();
		public static List<FormFields> FormFields_List { get; set; } = new List<FormFields>();
		public static List<FieldValues> FormFieldValues_List { get; set; } = new List<FieldValues>();
		public static List<FormMaster> FormMaster_List { get; set; } = new List<FormMaster>();
		public static List<FormPrimaryFields> FormPrimaryFields_List { get; set; } = new List<FormPrimaryFields>();
		public static List<FormTabs_Entity> FormTabs_List { get; set; } = new List<FormTabs_Entity>();
		public static List<FormTrigger> FormTrigger_List { get; set; } = new List<FormTrigger>();
		public static List<FormVoucherList> FormVoucherList_List { get; set; } = new List<FormVoucherList>();


		public static List<FX_Form_AutoFill_Parameters> FX_Form_AutoFill_Parameters_List { get; set; } = new List<FX_Form_AutoFill_Parameters>();
		public static List<FX_Form_Btn_Remap> FX_Form_Btn_Remap_List { get; set; } = new List<FX_Form_Btn_Remap>();
		public static List<FX_Form_DDFill_Parameters> FX_Form_DDFill_Parameters_List { get; set; } = new List<FX_Form_DDFill_Parameters>();
		public static List<FX_Form_Developers> FX_Form_Developers_List { get; set; } = new List<FX_Form_Developers>();
		public static List<FX_Form_Filter_Col_List> FX_Form_Filter_Col_List_List { get; set; } = new List<FX_Form_Filter_Col_List>();
		public static List<FX_Form_HelpText> FX_Form_HelpText_List { get; set; } = new List<FX_Form_HelpText>();
		public static List<FX_Form_LocalValues> FX_Form_LocalValues_List { get; set; } = new List<FX_Form_LocalValues>();
		public static List<FX_Form_Operation> FX_Form_Operation_List { get; set; } = new List<FX_Form_Operation>();
		public static List<FX_Form_Operation_Jobs> FX_Form_Operation_Jobs_List { get; set; } = new List<FX_Form_Operation_Jobs>();
		public static List<FX_Form_Partial_Save_Info> FX_Form_Partial_Save_Info_List { get; set; } = new List<FX_Form_Partial_Save_Info>();
		public static List<FX_Form_Reports> FX_Form_Reports_List { get; set; } = new List<FX_Form_Reports>();
		public static List<FX_Form_Screening_Log> FX_Form_Screening_Log_List { get; set; } = new List<FX_Form_Screening_Log>();
		public static List<FX_Form_TempFile_Name_RID> FX_Form_TempFile_Name_RID_List { get; set; } = new List<FX_Form_TempFile_Name_RID>();
		public static List<FX_form_workflow_master> FX_form_workflow_master_List { get; set; } = new List<FX_form_workflow_master>();
		public static List<FX_form_workflow_task> FX_form_workflow_task_List { get; set; } = new List<FX_form_workflow_task>();
		public static List<FX_FormFields> FX_FormFields_List { get; set; } = new List<FX_FormFields>();
		public static List<FX_FormFieldValues> FX_FormFieldValues_List { get; set; } = new List<FX_FormFieldValues>();
		public static List<FX_FormMstr> FX_FormMstr_List { get; set; } = new List<FX_FormMstr>();
		public static List<FX_FormPrimaryFields> FX_FormPrimaryFields_List { get; set; } = new List<FX_FormPrimaryFields>();
		public static List<FX_FormTabs> FX_FormTabs_List { get; set; } = new List<FX_FormTabs>();
		public static List<FX_FormTrigger> FX_FormTrigger_List { get; set; } = new List<FX_FormTrigger>();
		public static List<FX_FormVoucherList> FX_FormVoucherList_List { get; set; } = new List<FX_FormVoucherList>();
		public static List<FX_Common_parameter> FX_Common_parameter_List { get; set; } = new List<FX_Common_parameter>();


		#endregion


		private static XDocument getXMLDoc(string fileName)
		{
			XDocument xmlDoc = XDocument.Load($@"DataSourceXML/{fileName}");
			return xmlDoc;
		}
		private static DataTable getDt_FromXML(this string fileName)
		{
			DataTable rvDt = new DataTable();
			var path = Path.Combine(Directory.GetCurrentDirectory(), fileName);
			path = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, System.AppDomain.CurrentDomain.RelativeSearchPath ?? "");
			path = Path.Combine(path, $@"{fileName}.xml");

			// Read from disk
			DataSet ds = new DataSet();
			ds.ReadXml(path);

			rvDt = ds.Tables[0];
			return rvDt;
		}
		public static bool reGenerateXML(this string fileName, string query)
		{
			bool rv = true;
			try
			{
				DataSet dataSet = new DataSet();
				DataTable dt = query.getDataTable("SeegmaHMS");
				dt.TableName = fileName;


				var path = Path.Combine(Directory.GetCurrentDirectory(), fileName);
				path = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, System.AppDomain.CurrentDomain.RelativeSearchPath ?? "");
				path = Path.Combine(path, $@"{fileName}.xml");

				dataSet.Tables.Add(dt);
				// Save to disk
				dataSet.WriteXml(path);

				//// Read from disk
				//DataSet ds = new DataSet();
				//ds.ReadXml(path);
			}
			catch (Exception ex)
			{
				rv = false;
			}

			return rv;
		}

		public static bool refreshCached(this string tableName)
		{
			bool rv = false;
			try
			{
				/*
				// Grabbing the type that has the static generic method
				Type typeofClassWithGenericStaticMethod = typeof(ClassWithGenericStaticMethod);

				// Grabbing the specific static method
				MethodInfo methodInfo = typeofClassWithGenericStaticMethod.GetMethod("PrintName", System.Reflection.BindingFlags.Static | BindingFlags.Public);

				// Binding the method info to generic arguments
				Type[] genericArguments = new Type[] { typeof(Program) };
				MethodInfo genericMethodInfo = methodInfo.MakeGenericMethod(genericArguments);

				// Simply invoking the method and passing parameters
				// The null parameter is the object to call the method from. Since the method is
				// static, pass null.
				object returnValue = genericMethodInfo.Invoke(null, new object[] { "hello" });
				*/


				MethodInfo method = typeof(Static_XML_Data).GetMethod($@"doCache_{tableName}");
				if (method != null)
				{
					isReCache = true;
					method.Invoke(null, new object[] { tableName });
					isReCache = false;
					rv = true;
				}


				//Type.GetType("Static_XML_Data").GetMethod($@"doCache_{tableName}").Invoke(null, "");
				//Static_XML_Data.type.GetMethod("Method" + x).Invoke(this, null);

			}
			catch (Exception ex)
			{
				isReCache = false;
				rv = false;
			}
			return rv;
		}



		public static bool doCache_FormMstr(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}

				string sql = "";

				if (isReCache)
				{
					FormMaster_List = new List<FormMaster>();
				}

				if (FormMaster_List != null && FormMaster_List.Count > 0)
				{
					return true;
				}

				List<FormMaster> fMasterList = new List<FormMaster>();

				DataTable dt = "FormMstr".getDt_FromXML();
				if (dt.hasRow())
				{
					fMasterList = dt.ToConvetList<FormMaster>();
				}


				//XDocument xmlDoc = getXMLDoc("FormMstr.xml");
				//fMasterList = xmlDoc.Descendants("FormMstr").Select(d =>
				//	new FormMaster
				//	{
				//		RID = d.Element("RID").Value,
				//		ClientID = d.Element("ClientID").Value,
				//		FormID = d.Element("FormID").Value,
				//		DeveloperID = d.Element("DeveloperID").Value,
				//		Module = d.Element("Module").Value,
				//		FormName = d.Element("FormName").Value,
				//		sysdate = d.Element("sysdate").Value.toDateTime(),
				//		Status = d.Element("Status").Value.toInt32(),
				//		AppType = d.Element("AppType").Value,
				//		sortOrder = d.Element("sortOrder").Value.toInt32(),
				//		TblName = d.Element("TblName").Value,
				//		ChangeTableStructureYN = d.Element("ChangeTableStructureYN").Value,
				//		NumberOfColumns = d.Element("NumberOfColumns").Value.toInt32(),
				//		Voucher_Tab_Show_YN = d.Element("Voucher_Tab_Show_YN").Value,
				//		Logic_Class = d.Element("Logic_Class").Value,
				//		DLL_Path = d.Element("DLL_Path").Value,
				//		Load_Func_Name = d.Element("Load_Func_Name").Value,
				//		Validation_Func_Name = d.Element("Validation_Func_Name").Value,
				//		Save_Func_Name = d.Element("Save_Func_Name").Value,
				//		Update_Func_Name = d.Element("Update_Func_Name").Value,
				//		Del_Func_Name = d.Element("Del_Func_Name").Value,
				//		Find_Func_Name = d.Element("Find_Func_Name").Value,
				//		Lost_Focus_Func_Name = d.Element("Lost_Focus_Func_Name").Value,
				//		Command_Func_Name = d.Element("Command_Func_Name").Value,
				//		Save_Btn_VisibleYN = d.Element("Save_Btn_VisibleYN").Value,
				//		Update_Btn_VisibleYN = d.Element("Update_Btn_VisibleYN").Value,
				//		Delete_Btn_VisibleYN = d.Element("Delete_Btn_VisibleYN").Value,
				//		Voucher_Class = d.Element("Voucher_Class").Value,
				//		Voucher_DLL_Path = d.Element("Voucher_DLL_Path").Value,
				//		AuthorizeYN = d.Element("AuthorizeYN").Value,
				//		lc_type_code = d.Element("lc_type_code").Value,
				//		charge_voucher_opType = d.Element("charge_voucher_opType").Value,
				//		margin_voucher_opType = d.Element("margin_voucher_opType").Value,
				//		Copy_Btn_VisibleYN = d.Element("Copy_Btn_VisibleYN").Value,
				//		reportYN = d.Element("reportYN").Value,
				//		app_db_name = d.Element("app_db_name").Value
				//	}).ToList();

				if (fMasterList != null && fMasterList.Count > 0)
				{
					if (APPID == "GB")
					{
						FormMaster_List = fMasterList.Where(r => r.app_db_name.toUpper() != "SeegmaHMS").ToList();
					}
					else
					{
						FormMaster_List = fMasterList.Where(r => r.app_db_name.toUpper() != "FLORABANK_ONLINE").ToList();
					}
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				FormMaster_List = new List<FormMaster>();
				rv = false;
			}

			return rv;
		}
		public static FormMaster getFormMaster(this string FormID)
		{
			FormMaster fMaster = new FormMaster();

			if (FormID != null && FormMaster_List != null && FormMaster_List.Count > 0)
			{
				fMaster = FormMaster_List.FirstOrDefault(r => r.FormID == FormID);
			}

			return fMaster;
		}
		public static DataTable getFormMaster_dt(this string FormID)
		{
			DataTable dt = new DataTable();
			FormMaster fMaster = new FormMaster();

			if (FormID != null && FormMaster_List != null && FormMaster_List.Count > 0)
			{
				fMaster = FormMaster_List.FirstOrDefault(r => r.FormID == FormID);
				List<FormMaster> fList = new List<FormMaster>();
				fList.Add(fMaster);

				dt = fList.ToDataTable();
			}

			return dt;
		}

		public static bool doCache_FX_FormMstr(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}

				if (isReCache)
				{
					FX_FormMstr_List = new List<FX_FormMstr>();
				}

				string sql = "";

				if (FX_FormMstr_List != null && FX_FormMstr_List.Count > 0)
				{
					return true;
				}
				List<FX_FormMstr> FX_fMasterList = new List<FX_FormMstr>();

				DataTable dt = "FX_FormMstr".getDt_FromXML();
				if (dt.hasRow())
				{
					FX_fMasterList = dt.ToConvetList<FX_FormMstr>();
				}

				//XDocument xmlDoc = getXMLDoc("FX_FormMstr.xml");
				//FX_fMasterList = xmlDoc.Descendants("FX_FormMstr").Select(d =>
				//	new FX_FormMstr
				//	{
				//		RID = d.Element("RID").Value,
				//		ClientID = d.Element("ClientID").Value,
				//		FormID = d.Element("FormID").Value,
				//		DeveloperID = d.Element("DeveloperID").Value,
				//		Module = d.Element("Module").Value,
				//		FormName = d.Element("FormName").Value,
				//		sysdate = d.Element("sysdate").Value.toDateTime(),
				//		Status = d.Element("Status").Value.toInt32(),
				//		AppType = d.Element("AppType").Value,
				//		sortOrder = d.Element("sortOrder").Value.toInt32(),
				//		TblName = d.Element("TblName").Value,
				//		ChangeTableStructureYN = d.Element("ChangeTableStructureYN").Value,
				//		NumberOfColumns = d.Element("NumberOfColumns").Value.toInt32(),
				//		Voucher_Tab_Show_YN = d.Element("Voucher_Tab_Show_YN").Value,
				//		Logic_Class = d.Element("Logic_Class").Value,
				//		DLL_Path = d.Element("DLL_Path").Value,
				//		Load_Func_Name = d.Element("Load_Func_Name").Value,
				//		Validation_Func_Name = d.Element("Validation_Func_Name").Value,
				//		Save_Func_Name = d.Element("Save_Func_Name").Value,
				//		Update_Func_Name = d.Element("Update_Func_Name").Value,
				//		Del_Func_Name = d.Element("Del_Func_Name").Value,
				//		Find_Func_Name = d.Element("Find_Func_Name").Value,
				//		Lost_Focus_Func_Name = d.Element("Lost_Focus_Func_Name").Value,
				//		Command_Func_Name = d.Element("Command_Func_Name").Value,
				//		Save_Btn_VisibleYN = d.Element("Save_Btn_VisibleYN").Value,
				//		Update_Btn_VisibleYN = d.Element("Update_Btn_VisibleYN").Value,
				//		Delete_Btn_VisibleYN = d.Element("Delete_Btn_VisibleYN").Value,
				//		Voucher_Class = d.Element("Voucher_Class").Value,
				//		Voucher_DLL_Path = d.Element("Voucher_DLL_Path").Value,
				//		AuthorizeYN = d.Element("AuthorizeYN").Value,
				//		lc_type_code = d.Element("lc_type_code").Value,
				//		charge_voucher_opType = d.Element("charge_voucher_opType").Value,
				//		margin_voucher_opType = d.Element("margin_voucher_opType").Value,
				//		Copy_Btn_VisibleYN = d.Element("Copy_Btn_VisibleYN").Value,
				//		reportYN = d.Element("reportYN").Value,
				//		app_db_name = d.Element("app_db_name").Value
				//	}).ToList();




				if (FX_fMasterList != null && FX_fMasterList.Count > 0)
				{
					if (APPID == "GB")
					{
						FX_FormMstr_List = FX_fMasterList.Where(r => r.app_db_name.toUpper() != "SeegmaHMS").ToList();
					}
					else
					{
						FX_FormMstr_List = FX_fMasterList.Where(r => r.app_db_name.toUpper() != "FLORABANK_ONLINE").ToList();
					}
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				FX_FormMstr_List = new List<FX_FormMstr>();
				rv = false;
			}

			return rv;
		}
		public static FX_FormMstr getFX_FormMstr(this string FormID)
		{
			FX_FormMstr FX_fMaster = new FX_FormMstr();

			if (FormID != null && FX_FormMstr_List != null && FX_FormMstr_List.Count > 0)
			{
				FX_fMaster = FX_FormMstr_List.FirstOrDefault(r => r.FormID == FormID);
			}

			return FX_fMaster;
		}
		public static DataTable getFX_FormMstr_dt(this string FormID)
		{
			DataTable dt = new DataTable();
			FX_FormMstr fMaster = new FX_FormMstr();

			if (FormID != null && FX_FormMstr_List != null && FX_FormMstr_List.Count > 0)
			{
				fMaster = FX_FormMstr_List.FirstOrDefault(r => r.FormID == FormID);


				List<FX_FormMstr> fList = new List<FX_FormMstr>();
				fList.Add(fMaster);
				dt = fList.ToDataTable();
			}

			return dt;
		}


		//List<FX_Common_parameter> FX_Common_parameter_List
		public static bool doCache_FX_Common_parameter(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}

				if (isReCache)
				{
					FX_Common_parameter_List = new List<FX_Common_parameter>();
				}


				string sql = "";

				if (FX_Common_parameter_List != null && FX_Common_parameter_List.Count > 0)
				{
					return true;
				}
				List<FX_Common_parameter> allList = new List<FX_Common_parameter>();


				DataTable dt = "FX_Common_parameter".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<FX_Common_parameter>();
				}



				//XDocument xmlDoc = getXMLDoc("FX_Common_parameter.xml");
				//allList = xmlDoc.Descendants("FX_Common_parameter").Select(d =>
				//	new FX_Common_parameter
				//	{

				//		para_id = d.Element("para_id").Value,
				//		para_value = d.Element("para_value").Value,
				//		para_detail = d.Element("para_detail").Value,
				//		status = d.Element("status").Value.toInt32(),
				//		RID = d.Element("RID").Value.toInt32(),
				//		sysDate = d.Element("sysDate").Value.toDateTime(),
				//		para_group = d.Element("para_group").Value
				//	}).ToList();





				if (allList != null && allList.Count > 0)
				{
					FX_Common_parameter_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				FX_Common_parameter_List = new List<FX_Common_parameter>();
				rv = false;
			}

			return rv;
		}
		public static FX_Common_parameter getFX_Common_parameter(this string para_Id)
		{
			FX_Common_parameter rv = new FX_Common_parameter();

			if (para_Id != null && FX_Common_parameter_List != null && FX_Common_parameter_List.Count > 0)
			{
				rv = FX_Common_parameter_List.FirstOrDefault(r => r.para_id == para_Id);
			}

			return rv;
		}
		public static DataTable getFX_Common_parameter_dt(this string para_Id)
		{
			DataTable rvDt = new DataTable();

			if (para_Id != null && FX_Common_parameter_List != null && FX_Common_parameter_List.Count > 0)
			{
				rvDt = FX_Common_parameter_List.Where(r => r.para_id == para_Id).ToList().ToDataTable();
			}

			return rvDt;
		}



		//List<FX_Form_TempFile_Name_RID> FX_Form_TempFile_Name_RID_List
		public static bool doCache_FX_Form_TempFile_Name_RID(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					FX_Form_TempFile_Name_RID_List = new List<FX_Form_TempFile_Name_RID>();
				}
				string sql = "";

				if (FX_Form_TempFile_Name_RID_List != null && FX_Form_TempFile_Name_RID_List.Count > 0)
				{
					return true;
				}
				List<FX_Form_TempFile_Name_RID> allList = new List<FX_Form_TempFile_Name_RID>();

				DataTable dt = "FX_Form_TempFile_Name_RID".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<FX_Form_TempFile_Name_RID>();
				}


				//XDocument xmlDoc = getXMLDoc("FX_Form_TempFile_Name_RID.xml");
				//allList = xmlDoc.Descendants("FX_Form_TempFile_Name_RID").Select(d =>
				//	new FX_Form_TempFile_Name_RID
				//	{

				//		Form_Id = d.Element("Form_Id").Value,
				//		Temp_file_name_rid = d.Element("Temp_file_name_rid").Value
				//	}).ToList();




				if (allList != null && allList.Count > 0)
				{
					FX_Form_TempFile_Name_RID_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				FX_Form_TempFile_Name_RID_List = new List<FX_Form_TempFile_Name_RID>();
				rv = false;
			}

			return rv;
		}
		public static FX_Form_TempFile_Name_RID getFX_Form_TempFile_Name_RID(this string Form_Id)
		{
			FX_Form_TempFile_Name_RID rv = new FX_Form_TempFile_Name_RID();

			if (Form_Id != null && FX_Form_TempFile_Name_RID_List != null && FX_Form_TempFile_Name_RID_List.Count > 0)
			{
				rv = FX_Form_TempFile_Name_RID_List.FirstOrDefault(r => r.Form_Id == Form_Id);
			}

			return rv;
		}


		//List<Form_Meta_Info> Form_Meta_Info_List
		public static bool doCache_Form_Meta_Info(this string APPID)
		{




			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}

				if (isReCache)
				{
					Form_Meta_Info_List = new List<Form_Meta_Info>();
				}

				string sql = "";

				if (Form_Meta_Info_List != null && Form_Meta_Info_List.Count > 0)
				{
					return true;
				}
				List<Form_Meta_Info> allList = new List<Form_Meta_Info>();

				DataTable dt = "Form_Meta_Info".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<Form_Meta_Info>();
				}



				//XDocument xmlDoc = getXMLDoc("Form_Meta_Info.xml");
				//allList = xmlDoc.Descendants("Form_Meta_Info").Select(d =>
				//	new Form_Meta_Info
				//	{
				//		//para_id = d.Element("para_id").Value,

				//		Meta_ID = d.Element("Meta_ID").Value,
				//		Meta_Key = d.Element("Meta_Key").Value,
				//		Meta_Value = d.Element("Meta_Value").Value,
				//		Status = d.Element("Status").Value.toInt32(),
				//		tsys_date = d.Element("tsys_date").Value,
				//		Meta_Value_deatils = d.Element("Meta_Value_deatils").Value,
				//		Meta_Group = d.Element("Meta_Group").Value,
				//		meta_code = d.Element("meta_code").Value

				//	}).ToList();

				if (allList != null && allList.Count > 0)
				{
					Form_Meta_Info_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				Form_Meta_Info_List = new List<Form_Meta_Info>();
				rv = false;
			}

			return rv;
		}
		public static List<Form_Meta_Info> getAllMetaInfo_List(this string APPID)
		{
			return Form_Meta_Info_List;
		}
		public static Form_Meta_Info getForm_Meta_Info(this string meta_code)
		{
			Form_Meta_Info rv = new Form_Meta_Info();

			if (meta_code != null && Form_Meta_Info_List != null && Form_Meta_Info_List.Count > 0)
			{
				rv = Form_Meta_Info_List.FirstOrDefault(r => r.meta_code == meta_code);
			}

			return rv;
		}
		public static Form_Meta_Info getForm_Meta_Info(this string Meta_ID, string Meta_Key)
		{
			Form_Meta_Info rv = new Form_Meta_Info();

			if (!Meta_ID.isNullOrEmpty() && !Meta_Key.isNullOrEmpty() && Form_Meta_Info_List != null && Form_Meta_Info_List.Count > 0)
			{
				rv = Form_Meta_Info_List.FirstOrDefault(r => r.Meta_ID == Meta_ID && r.Meta_Key == Meta_Key);
			}

			return rv;
		}




		//List<form_innerForms> form_innerForms_List { get; set; }
		public static bool doCache_form_innerForms(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					form_innerForms_List = new List<form_innerForms>();
				}
				string sql = "";

				if (form_innerForms_List != null && form_innerForms_List.Count > 0)
				{
					return true;
				}
				List<form_innerForms> allList = new List<form_innerForms>();

				DataTable dt = "form_innerForms".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<form_innerForms>();
				}



				//XDocument xmlDoc = getXMLDoc("form_innerForms.xml");
				//allList = xmlDoc.Descendants("form_innerForms").Select(d =>
				//	new form_innerForms
				//	{
				//		screen_id = d.Element("screen_id").Value,
				//		ParentFormID = d.Element("ParentFormID").Value,
				//		ChildFormID = d.Element("ChildFormID").Value,
				//		Btn_Caption = d.Element("Btn_Caption").Value,
				//		Containing_Tab_Name = d.Element("Containing_Tab_Name").Value,
				//		InnerFormQueryString = d.Element("InnerFormQueryString").Value,
				//		ShowYN = d.Element("ShowYN").Value,
				//		app_id = d.Element("app_id").Value

				//	}).ToList();

				if (allList != null && allList.Count > 0)
				{
					form_innerForms_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				form_innerForms_List = new List<form_innerForms>();
				rv = false;
			}

			return rv;
		}
		public static List<form_innerForms> getform_innerForms(this string ParentFormID)
		{
			List<form_innerForms> rv = new List<form_innerForms>();

			if (ParentFormID != null && form_innerForms_List != null && form_innerForms_List.Any(r => r.ParentFormID == ParentFormID))
			{
				rv = form_innerForms_List.Where(r => r.ParentFormID == ParentFormID).ToList();
			}

			return rv;
		}






		//List<FormFields> FormFields_List { get; set; } = new List<FormFields>()
		public static bool doCache_FormFields(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					FormFields_List = new List<FormFields>();
				}
				string sql = "";

				if (FormFields_List != null && FormFields_List.Count > 0)
				{
					return true;
				}
				List<FormFields> allList = new List<FormFields>();


				DataTable dt = "FormFields".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<FormFields>();
				}




				//XDocument xmlDoc = getXMLDoc("FormFields.xml");
				//allList = xmlDoc.Descendants("FormFields").Select(d =>
				//	new FormFields
				//	{
				//		//screen_id = d.Element("screen_id").Value,
				//		RID = d.Element("RID").Value,
				//		FormID = d.Element("FormID").Value,
				//		FieldIndex = d.Element("FieldIndex").Value.toInt32(),
				//		DeveloperID = d.Element("DeveloperID").Value,
				//		FieldCaption = d.Element("FieldCaption").Value,
				//		FieldCaption_Islamic = d.Element("FieldCaption_Islamic").Value,
				//		FieldDataType = d.Element("FieldDataType").Value,
				//		FieldDataTypeLength = d.Element("FieldDataTypeLength").Value.toInt32(),
				//		LengthAfterDecimal = d.Element("LengthAfterDecimal").Value.toInt32(),
				//		enableYN = d.Element("enableYN").Value,
				//		SessionValueToken = d.Element("SessionValueToken").Value,
				//		CheckValueYN = d.Element("CheckValueYN").Value,
				//		ColName = d.Element("ColName").Value,
				//		VisibleYN = d.Element("VisibleYN").Value,
				//		DefaultValues = d.Element("DefaultValues").Value,
				//		UniqueYN = d.Element("UniqueYN").Value,
				//		NullYN = d.Element("NullYN").Value,
				//		FindYN = d.Element("FindYN").Value,
				//		AutoCompleteTable = d.Element("AutoCompleteTable").Value,
				//		AutoCompleteColumn = d.Element("AutoCompleteColumn").Value,
				//		AutoCompleteMultiSelectYN = d.Element("AutoCompleteMultiSelectYN").Value,
				//		AutoCompleteEnableFilterYN = d.Element("AutoCompleteEnableFilterYN").Value,
				//		EncryptYN = d.Element("EncryptYN").Value,
				//		ShowReportYN = d.Element("ShowReportYN").Value,
				//		Ref_Field_YN = d.Element("Ref_Field_YN").Value,
				//		SortOrder = d.Element("SortOrder").Value.toDecimal(2),
				//		TabID = d.Element("TabID").Value.toInt32(),
				//		AutoCompleteQuery = d.Element("AutoCompleteQuery").Value,
				//		Change_Event_YN = d.Element("Change_Event_YN").Value,
				//		Update_Col_YN = d.Element("Update_Col_YN").Value,
				//		TBL_NAME = d.Element("TBL_NAME").Value,
				//		Find_Query = d.Element("Find_Query").Value,
				//		tSysDate = d.Element("tSysDate").Value.toDateTime(),
				//		Left_Right = d.Element("Left_Right").Value,
				//		Control_Type = d.Element("Control_Type").Value,
				//		btn_excelYN = d.Element("btn_excelYN").Value,
				//		tbl_col_name = d.Element("tbl_col_name").Value

				//	}).ToList();

				if (allList != null && allList.Count > 0)
				{
					FormFields_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				FormFields_List = new List<FormFields>();
				rv = false;
			}

			return rv;
		}
		public static List<FormFields> getAllFieldList(this string FormID)
		{
			List<FormFields> rv = new List<FormFields>();

			if (FormID != null && FormID == "ALL")
			{
				rv = FormFields_List;
			}
			if (FormID != null && FormFields_List != null && FormFields_List.Any(r => r.FormID == FormID))
			{
				rv = FormFields_List.Where(r => r.FormID == FormID).ToList();
			}

			return rv;
		}
		public static FormFields getFormFields_byRID(this string RID)
		{
			FormFields rv = new FormFields();

			if (RID != null && FormFields_List != null && FormFields_List.Any(r => r.RID == RID))
			{
				rv = FormFields_List.FirstOrDefault(r => r.RID == RID);
			}

			return rv;
		}




		//List<FormTabs_Entity> FormTabs_List { get; set; }
		public static bool doCache_FormTabs(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					FormTabs_List = new List<FormTabs_Entity>();
				}
				string sql = "";

				if (FormTabs_List != null && FormTabs_List.Count > 0)
				{
					return true;
				}
				List<FormTabs_Entity> allList = new List<FormTabs_Entity>();


				DataTable dt = "FormTabs".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<FormTabs_Entity>();
				}




				//XDocument xmlDoc = getXMLDoc("FormTabs.xml");
				//allList = xmlDoc.Descendants("FormTabs").Select(d =>
				//	new FormTabs_Entity
				//	{
				//		//screen_id = d.Element("screen_id").Value,
				//		RID = d.Element("RID").Value,
				//		TabID = d.Element("TabID").Value.toInt32(),
				//		TabName = d.Element("TabName").Value,
				//		Status = d.Element("Status").Value.toInt32(),
				//		tSysDate = d.Element("tSysDate").Value.toDateTime(),
				//		tab_col_no = d.Element("tab_col_no").Value

				//	}).ToList();

				if (allList != null && allList.Count > 0)
				{
					FormTabs_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				FormTabs_List = new List<FormTabs_Entity>();
				rv = false;
			}

			return rv;
		}
		public static FormTabs_Entity getFormTabs(this int TabID)
		{
			FormTabs_Entity rv = new FormTabs_Entity();

			if (TabID != null && FormTabs_List != null && FormTabs_List.Any(r => r.TabID == TabID))
			{
				rv = FormTabs_List.FirstOrDefault(r => r.TabID == TabID);
			}

			return rv;
		}




		//public static List<FX_FormFields> FX_FormFields_List { get; set; } = new List<FX_FormFields>();
		public static bool doCache_FX_FormFields(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					FX_FormFields_List = new List<FX_FormFields>();
				}
				string sql = "";

				if (FX_FormFields_List != null && FX_FormFields_List.Count > 0)
				{
					return true;
				}
				List<FX_FormFields> allList = new List<FX_FormFields>();


				DataTable dt = "FX_FormFields".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<FX_FormFields>();
				}





				//XDocument xmlDoc = getXMLDoc("FX_FormFields.xml");
				//allList = xmlDoc.Descendants("FX_FormFields").Select(d =>
				//	new FX_FormFields
				//	{
				//		//screen_id = d.Element("screen_id").Value,
				//		RID = d.Element("RID").Value,
				//		FormID = d.Element("FormID").Value,
				//		FieldIndex = d.Element("FieldIndex").Value.toInt32(),
				//		DeveloperID = d.Element("DeveloperID").Value,
				//		FieldCaption = d.Element("FieldCaption").Value,
				//		FieldCaption_Islamic = d.Element("FieldCaption_Islamic").Value,
				//		FieldDataType = d.Element("FieldDataType").Value,
				//		FieldDataTypeLength = d.Element("FieldDataTypeLength").Value.toInt32(),
				//		LengthAfterDecimal = d.Element("LengthAfterDecimal").Value.toInt32(),
				//		enableYN = d.Element("enableYN").Value,
				//		SessionValueToken = d.Element("SessionValueToken").Value,
				//		CheckValueYN = d.Element("CheckValueYN").Value,
				//		ColName = d.Element("ColName").Value,
				//		VisibleYN = d.Element("VisibleYN").Value,
				//		DefaultValues = d.Element("DefaultValues").Value,
				//		UniqueYN = d.Element("UniqueYN").Value,
				//		NullYN = d.Element("NullYN").Value,
				//		FindYN = d.Element("FindYN").Value,
				//		AutoCompleteTable = d.Element("AutoCompleteTable").Value,
				//		AutoCompleteColumn = d.Element("AutoCompleteColumn").Value,
				//		AutoCompleteMultiSelectYN = d.Element("AutoCompleteMultiSelectYN").Value,
				//		AutoCompleteEnableFilterYN = d.Element("AutoCompleteEnableFilterYN").Value,
				//		EncryptYN = d.Element("EncryptYN").Value,
				//		ShowReportYN = d.Element("ShowReportYN").Value,
				//		Ref_Field_YN = d.Element("Ref_Field_YN").Value,
				//		SortOrder = d.Element("SortOrder").Value.toDecimal(2),
				//		TabID = d.Element("TabID").Value.toInt32(),
				//		AutoCompleteQuery = d.Element("AutoCompleteQuery").Value,
				//		Change_Event_YN = d.Element("Change_Event_YN").Value,
				//		Update_Col_YN = d.Element("Update_Col_YN").Value,
				//		TBL_NAME = d.Element("TBL_NAME").Value,
				//		Find_Query = d.Element("Find_Query").Value,
				//		tSysDate = d.Element("tSysDate").Value.toDateTime(),
				//		Left_Right = d.Element("Left_Right").Value,
				//		Control_Type = d.Element("Control_Type").Value,
				//		btn_excelYN = d.Element("btn_excelYN").Value,
				//		tbl_col_name = d.Element("tbl_col_name").Value

				//	}).ToList();

				if (allList != null && allList.Count > 0)
				{
					FX_FormFields_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				FX_FormFields_List = new List<FX_FormFields>();
				rv = false;
			}

			return rv;
		}
		public static List<FX_FormFields> getFX_FormFields(this string FormID)
		{
			List<FX_FormFields> rv = new List<FX_FormFields>();

			if (FormID != null && FX_FormFields_List != null && FX_FormFields_List.Any(r => r.FormID == FormID))
			{
				rv = FX_FormFields_List.Where(r => r.FormID == FormID).ToList();
			}

			return rv;
		}
		public static FX_FormFields getFX_FormFields_byRID(this string RID)
		{
			FX_FormFields rv = new FX_FormFields();

			if (RID != null && FX_FormFields_List != null && FX_FormFields_List.Any(r => r.RID == RID))
			{
				rv = FX_FormFields_List.FirstOrDefault(r => r.RID == RID);
			}

			return rv;
		}



		//public static List<FieldValues> FormFieldValues_List { get; set; } = new List<FieldValues>();

		public static bool doCache_FieldValues(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					FormFieldValues_List = new List<FieldValues>();
				}
				string sql = "";

				if (FormFieldValues_List != null && FormFieldValues_List.Count > 0)
				{
					return true;
				}
				List<FieldValues> allList = new List<FieldValues>();


				DataTable dt = "FormFieldValues".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<FieldValues>();
				}




				//XDocument xmlDoc = getXMLDoc("FormFieldValues.xml");
				//allList = xmlDoc.Descendants("FormFieldValues").Select(d =>
				//	new FieldValues
				//	{
				//		//screen_id = d.Element("screen_id").Value,

				//		RID = d.Element("RID").Value,
				//		FormID = d.Element("FormID").Value,
				//		ValueSource = d.Element("ValueSource").Value,
				//		Value_Type = d.Element("Value_Type").Value
				//		//tSysDate = d.Element("tSysDate").Value.toDateTime(),



				//	}).ToList();

				if (allList != null && allList.Count > 0)
				{
					FormFieldValues_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				FormFieldValues_List = new List<FieldValues>();
				rv = false;
			}

			return rv;
		}
		public static List<FieldValues> getFieldValues(this string FormID)
		{
			List<FieldValues> rvList = new List<FieldValues>();

			if (FormID != null && FormFieldValues_List != null && FormFieldValues_List.Any(r => r.FormID == FormID))
			{
				rvList = FormFieldValues_List.Where(r => r.FormID == FormID).ToList();
			}

			return rvList;
		}
		public static DataTable getFieldValues_dt_byRID(this string RID)
		{
			DataTable rvDt = new DataTable();
			if (RID != null && FormFieldValues_List != null && FormFieldValues_List.Any(r => r.RID == RID))
			{
				rvDt = FormFieldValues_List.Where(r => r.RID == RID).ToList().ToDataTable();
			}

			return rvDt;
		}



		//public static List<FX_FormFieldValues> FX_FormFieldValues_List { get; set; } = new List<FX_FormFieldValues>();
		public static bool doCache_FX_FormFieldValues(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					FX_FormFieldValues_List = new List<FX_FormFieldValues>();
				}
				string sql = "";

				if (FX_FormFieldValues_List != null && FX_FormFieldValues_List.Count > 0)
				{
					return true;
				}
				List<FX_FormFieldValues> allList = new List<FX_FormFieldValues>();


				DataTable dt = "FX_FormFieldValues".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<FX_FormFieldValues>();
				}




				//XDocument xmlDoc = getXMLDoc("FX_FormFieldValues.xml");
				//allList = xmlDoc.Descendants("FX_FormFieldValues").Select(d =>
				//	new FX_FormFieldValues
				//	{
				//		//screen_id = d.Element("screen_id").Value,

				//		RID = d.Element("RID").Value,
				//		FormID = d.Element("FormID").Value,
				//		ValueSource = d.Element("ValueSource").Value,
				//		Value_Type = d.Element("Value_Type").Value
				//		//tSysDate = d.Element("tSysDate").Value.toDateTime(),



				//	}).ToList();

				if (allList != null && allList.Count > 0)
				{
					FX_FormFieldValues_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				FX_FormFieldValues_List = new List<FX_FormFieldValues>();
				rv = false;
			}

			return rv;
		}
		public static List<FX_FormFieldValues> getFX_FormFieldValues(this string FormID)
		{
			List<FX_FormFieldValues> rvList = new List<FX_FormFieldValues>();

			if (FormID != null && FX_FormFieldValues_List != null && FX_FormFieldValues_List.Any(r => r.FormID == FormID))
			{
				rvList = FX_FormFieldValues_List.Where(r => r.FormID == FormID).ToList();
			}

			return rvList;
		}
		public static FX_FormFieldValues getFX_FormFieldValues_byRID(this string RID)
		{
			FX_FormFieldValues rv = new FX_FormFieldValues();

			if (RID != null && FX_FormFieldValues_List != null && FX_FormFieldValues_List.Any(r => r.RID == RID))
			{
				rv = FX_FormFieldValues_List.FirstOrDefault(r => r.RID == RID);
			}

			return rv;
		}
		public static DataTable getFX_FormFieldValues_dt_byRID(this string RID)
		{
			DataTable rvDt = new DataTable();

			if (RID != null && FX_FormFieldValues_List != null && FX_FormFieldValues_List.Any(r => r.RID == RID))
			{
				rvDt = FX_FormFieldValues_List.Where(r => r.RID == RID).ToList().ToDataTable();
			}

			return rvDt;
		}



		//public static List<Form_DDFill_Parameters> Form_DDFill_Parameters_List { get; set; } = new List<Form_DDFill_Parameters>();
		public static bool doCache_Form_DDFill_Parameters(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					Form_DDFill_Parameters_List = new List<Form_DDFill_Parameters>();
				}
				string sql = "";

				if (Form_DDFill_Parameters_List != null && Form_DDFill_Parameters_List.Count > 0)
				{
					return true;
				}
				List<Form_DDFill_Parameters> allList = new List<Form_DDFill_Parameters>();

				DataTable dt = "Form_DDFill_Parameters".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<Form_DDFill_Parameters>();
				}



				//XDocument xmlDoc = getXMLDoc("Form_DDFill_Parameters.xml");
				//allList = xmlDoc.Descendants("Form_DDFill_Parameters").Select(d =>
				//	new Form_DDFill_Parameters
				//	{
				//		//screen_id = d.Element("screen_id").Value,
				//		RID = d.Element("RID").Value,
				//		Parameter_Index = d.Element("Parameter_Index").Value.toInt32(),
				//		Value_Type = d.Element("Value_Type").Value,
				//		Value_Keyword = d.Element("Value_Keyword").Value,

				//	}).ToList();

				if (allList != null && allList.Count > 0)
				{
					Form_DDFill_Parameters_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				Form_DDFill_Parameters_List = new List<Form_DDFill_Parameters>();
				rv = false;
			}

			return rv;
		}
		public static List<Form_DDFill_Parameters> getForm_DDFill_Parameters(this string RID)
		{
			List<Form_DDFill_Parameters> rvList = new List<Form_DDFill_Parameters>();

			if (RID != null && Form_DDFill_Parameters_List != null && Form_DDFill_Parameters_List.Any(r => r.RID == RID))
			{
				rvList = Form_DDFill_Parameters_List.Where(r => r.RID == RID).ToList();
			}

			return rvList;
		}
		public static DataTable getForm_DDFill_Parameters_dt(this string RID)
		{
			DataTable Form_DDFill_Parameters = new DataTable();

			if (RID != null && Form_DDFill_Parameters_List != null && Form_DDFill_Parameters_List.Any(r => r.RID == RID))
			{
				Form_DDFill_Parameters = Form_DDFill_Parameters_List.Where(r => r.RID == RID).ToList().ToDataTable();
			}

			return Form_DDFill_Parameters;
		}


		//public static List<FX_Form_DDFill_Parameters> FX_Form_DDFill_Parameters_List { get; set; } = new List<FX_Form_DDFill_Parameters>();
		public static bool doCache_FX_Form_DDFill_Parameters(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					FX_Form_DDFill_Parameters_List = new List<FX_Form_DDFill_Parameters>();
				}
				string sql = "";

				if (FX_Form_DDFill_Parameters_List != null && FX_Form_DDFill_Parameters_List.Count > 0)
				{
					return true;
				}
				List<FX_Form_DDFill_Parameters> allList = new List<FX_Form_DDFill_Parameters>();


				DataTable dt = "FX_Form_DDFill_Parameters".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<FX_Form_DDFill_Parameters>();
				}


				if (allList != null && allList.Count > 0)
				{
					FX_Form_DDFill_Parameters_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				FX_Form_DDFill_Parameters_List = new List<FX_Form_DDFill_Parameters>();
				rv = false;
			}

			return rv;
		}
		public static DataTable getFX_Form_DDFill_Parameters(this string RID)
		{
			DataTable rvDt = new DataTable();
			List<FX_Form_DDFill_Parameters> rvList = new List<FX_Form_DDFill_Parameters>();

			if (RID != null && FX_Form_DDFill_Parameters_List != null && FX_Form_DDFill_Parameters_List.Any(r => r.RID == RID))
			{
				rvDt = FX_Form_DDFill_Parameters_List.Where(r => r.RID == RID).ToList().ToDataTable();
			}

			return rvDt;
		}



		//public static List<Form_Operation> Form_Operation_List { get; set; } = new List<Form_Operation>();
		public static bool doCache_Form_Operation(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					Form_Operation_List = new List<Form_Operation>();
				}
				string sql = "";

				if (Form_Operation_List != null && Form_Operation_List.Count > 0)
				{
					return true;
				}
				List<Form_Operation> allList = new List<Form_Operation>();


				DataTable dt = "Form_Operation".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<Form_Operation>();
				}




				//XDocument xmlDoc = getXMLDoc("Form_Operation.xml");
				//allList = xmlDoc.Descendants("Form_Operation").Select(d =>
				//	new Form_Operation
				//	{
				//		//screen_id = d.Element("screen_id").Value,
				//		FormID = d.Element("FormID").Value,
				//		FormOperation = d.Element("FormOperation").Value,
				//		sp_name = d.Element("sp_name").Value

				//	}).ToList();

				if (allList != null && allList.Count > 0)
				{
					Form_Operation_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				Form_Operation_List = new List<Form_Operation>();
				rv = false;
			}

			return rv;
		}
		public static List<Form_Operation> getForm_Operation(this string FormID)
		{
			List<Form_Operation> rvList = new List<Form_Operation>();

			if (FormID != null && Form_Operation_List != null && Form_Operation_List.Any(r => r.FormID == FormID))
			{
				rvList = Form_Operation_List.Where(r => r.FormID == FormID).ToList();
			}

			return rvList;
		}



		//public static List<FX_Form_Operation> FX_Form_Operation_List { get; set; } = new List<FX_Form_Operation>();
		public static bool doCache_FX_Form_Operation(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					FX_Form_Operation_List = new List<FX_Form_Operation>();
				}
				string sql = "";

				if (FX_Form_Operation_List != null && FX_Form_Operation_List.Count > 0)
				{
					return true;
				}
				List<FX_Form_Operation> allList = new List<FX_Form_Operation>();


				DataTable dt = "FX_Form_Operation".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<FX_Form_Operation>();
				}



				//XDocument xmlDoc = getXMLDoc("FX_Form_Operation.xml");
				//allList = xmlDoc.Descendants("FX_Form_Operation").Select(d =>
				//	new FX_Form_Operation
				//	{
				//		//screen_id = d.Element("screen_id").Value,
				//		FormID = d.Element("FormID").Value,
				//		FormOperation = d.Element("FormOperation").Value,
				//		sp_name = d.Element("sp_name").Value

				//	}).ToList();

				if (allList != null && allList.Count > 0)
				{
					FX_Form_Operation_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				FX_Form_Operation_List = new List<FX_Form_Operation>();
				rv = false;
			}

			return rv;
		}
		public static List<FX_Form_Operation> getFX_Form_Operation(this string FormID)
		{
			List<FX_Form_Operation> rvList = new List<FX_Form_Operation>();

			if (FormID != null && FX_Form_Operation_List != null && FX_Form_Operation_List.Any(r => r.FormID == FormID))
			{
				rvList = FX_Form_Operation_List.Where(r => r.FormID == FormID).ToList();
			}

			return rvList;
		}



		//public static List<FX_Form_LocalValues> FX_Form_LocalValues_List { get; set; } = new List<FX_Form_LocalValues>();
		public static bool doCache_FX_Form_LocalValues(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					FX_Form_LocalValues_List = new List<FX_Form_LocalValues>();
				}
				string sql = "";

				if (FX_Form_LocalValues_List != null && FX_Form_LocalValues_List.Count > 0)
				{
					return true;
				}
				List<FX_Form_LocalValues> allList = new List<FX_Form_LocalValues>();


				DataTable dt = "FX_Form_LocalValues".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<FX_Form_LocalValues>();
				}

				if (allList != null && allList.Count > 0)
				{
					FX_Form_LocalValues_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				FX_Form_LocalValues_List = new List<FX_Form_LocalValues>();
				rv = false;
			}

			return rv;
		}
		public static List<FX_Form_LocalValues> getFX_Form_LocalValues(this string formid)
		{
			List<FX_Form_LocalValues> rvList = new List<FX_Form_LocalValues>();

			if (formid != null && FX_Form_LocalValues_List != null && FX_Form_LocalValues_List.Any(r => r.formid == formid))
			{
				rvList = FX_Form_LocalValues_List.Where(r => r.formid == formid).ToList();
			}

			return rvList;
		}
		public static DataTable getFX_Form_LocalValues_dt(this string formid)
		{
			DataTable rvDt = new DataTable();
			if (formid != null && FX_Form_LocalValues_List != null && FX_Form_LocalValues_List.Any(r => r.formid == formid))
			{
				rvDt = FX_Form_LocalValues_List.Where(r => r.formid == formid).ToList().ToDataTable();
			}

			return rvDt;
		}


		//public static List<FX_Form_Operation_Jobs> FX_Form_Operation_Jobs_List { get; set; } = new List<FX_Form_Operation_Jobs>();
		public static bool doCache_FX_Form_Operation_Jobs(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					FX_Form_Operation_Jobs_List = new List<FX_Form_Operation_Jobs>();
				}
				string sql = "";

				if (FX_Form_Operation_Jobs_List != null && FX_Form_Operation_Jobs_List.Count > 0)
				{
					return true;
				}
				List<FX_Form_Operation_Jobs> allList = new List<FX_Form_Operation_Jobs>();


				DataTable dt = "FX_Form_Operation_Jobs".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<FX_Form_Operation_Jobs>();
				}

				if (allList != null && allList.Count > 0)
				{
					FX_Form_Operation_Jobs_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				FX_Form_Operation_Jobs_List = new List<FX_Form_Operation_Jobs>();
				rv = false;
			}

			return rv;
		}
		public static List<FX_Form_Operation_Jobs> getFX_Form_Operation_Jobs(this string FormID)
		{
			List<FX_Form_Operation_Jobs> rvList = new List<FX_Form_Operation_Jobs>();

			if (FormID != null && FX_Form_Operation_Jobs_List != null && FX_Form_Operation_Jobs_List.Any(r => r.FormID == FormID))
			{
				rvList = FX_Form_Operation_Jobs_List.Where(r => r.FormID == FormID).ToList();
			}

			return rvList;
		}
		public static DataTable getFX_Form_Operation_Jobs_dt(this string FormID)
		{
			DataTable rvDt = new DataTable();
			if (FormID != null && FX_Form_Operation_Jobs_List != null && FX_Form_Operation_Jobs_List.Any(r => r.FormID == FormID))
			{
				rvDt = FX_Form_Operation_Jobs_List.Where(r => r.FormID == FormID).ToList().ToDataTable();
			}

			return rvDt;
		}
		public static DataTable getFX_Form_Operation_Jobs_dt(this string FormID, string FormOperation)
		{
			DataTable rvDt = new DataTable();
			if (FormID != null && FX_Form_Operation_Jobs_List != null && FX_Form_Operation_Jobs_List.Any(r => r.FormID == FormID))
			{
				rvDt = FX_Form_Operation_Jobs_List.Where(r => r.FormID == FormID && r.FormOperation == FormOperation).ToList().ToDataTable();
			}

			return rvDt;
		}


		//public static List<Form_Operation_Sub_Job> Form_Operation_Sub_Job_List { get; set; } = new List<Form_Operation_Sub_Job>();
		public static bool doCache_Form_Operation_Sub_Job(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					Form_Operation_Sub_Job_List = new List<Form_Operation_Sub_Job>();
				}
				string sql = "";

				if (Form_Operation_Sub_Job_List != null && Form_Operation_Sub_Job_List.Count > 0)
				{
					return true;
				}
				List<Form_Operation_Sub_Job> allList = new List<Form_Operation_Sub_Job>();


				DataTable dt = "Form_Operation_Sub_Job".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<Form_Operation_Sub_Job>();
				}

				if (allList != null && allList.Count > 0)
				{
					Form_Operation_Sub_Job_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				Form_Operation_Sub_Job_List = new List<Form_Operation_Sub_Job>();
				rv = false;
			}

			return rv;
		}
		public static List<Form_Operation_Sub_Job> getForm_Operation_Sub_Job(this string FormID)
		{
			List<Form_Operation_Sub_Job> rvList = new List<Form_Operation_Sub_Job>();

			if (FormID != null && Form_Operation_Sub_Job_List != null && Form_Operation_Sub_Job_List.Any(r => r.FormID == FormID))
			{
				rvList = Form_Operation_Sub_Job_List.Where(r => r.FormID == FormID).ToList();
			}

			return rvList;
		}
		public static DataTable getForm_Operation_Sub_Job_dt(this string FormID)
		{
			DataTable rvDt = new DataTable();
			if (FormID != null && Form_Operation_Sub_Job_List != null && Form_Operation_Sub_Job_List.Any(r => r.FormID == FormID))
			{
				rvDt = Form_Operation_Sub_Job_List.Where(r => r.FormID == FormID).ToList().ToDataTable();
			}

			return rvDt;
		}
		public static DataTable getForm_Operation_Sub_Job_dt(this string FormID, string FormOperation)
		{
			DataTable rvDt = new DataTable();
			if (FormID != null && Form_Operation_Sub_Job_List != null && Form_Operation_Sub_Job_List.Any(r => r.FormID == FormID))
			{
				rvDt = Form_Operation_Sub_Job_List.Where(r => r.FormID == FormID && r.FormOperation == FormOperation).ToList().ToDataTable();
			}

			return rvDt;
		}




		//public static List<Form_Modify_Info> Form_Modify_Info_List { get; set; } = new List<Form_Modify_Info>();
		public static bool doCache_Form_Modify_Info(this string APPID)
		{
			bool rv = true;
			try
			{
				if (APPID.isNullOrEmpty())
				{
					rv = false;
				}
				if (isReCache)
				{
					Form_Modify_Info_List = new List<Form_Modify_Info>();
				}
				string sql = "";

				if (Form_Modify_Info_List != null && Form_Modify_Info_List.Count > 0)
				{
					return true;
				}
				List<Form_Modify_Info> allList = new List<Form_Modify_Info>();


				DataTable dt = "Form_Modify_Info".getDt_FromXML();
				if (dt.hasRow())
				{
					allList = dt.ToConvetList<Form_Modify_Info>();
				}




				if (allList != null && allList.Count > 0)
				{
					Form_Modify_Info_List = allList.DeepCopy();
				}
				else
				{
					rv = false;
				}

				rv = true;
			}
			catch (Exception ex)
			{
				Form_Modify_Info_List = new List<Form_Modify_Info>();
				rv = false;
			}

			return rv;
		}
		public static List<Form_Modify_Info> getForm_Modify_Info(this string FormID)
		{
			List<Form_Modify_Info> rvList = new List<Form_Modify_Info>();

			if (FormID != null && Form_Modify_Info_List != null && Form_Modify_Info_List.Any(r => r.FormID == FormID))
			{
				rvList = Form_Modify_Info_List.Where(r => r.FormID == FormID).ToList();
			}

			return rvList;
		}
		public static DataTable getForm_Modify_Info_dt(this string FormID)
		{
			DataTable rvDt = new DataTable();

			if (FormID != null && Form_Modify_Info_List != null && Form_Modify_Info_List.Any(r => r.FormID == FormID))
			{
				rvDt = Form_Modify_Info_List.Where(r => r.FormID == FormID).ToList().ToDataTable();
			}

			return rvDt;
		}




	}
}
