using System;
using System.Collections.Generic;
using System.Text;
using TFEntity.API;
using TFEntity.Common;
using TFEntity.DMC;

namespace TFDataService
{
    public static class GlobalVariables
    {
        public static string conStringName { set; get; }
        public static string conString { set; get; }
        public static string conProvider { set; get; }

        public static string conStringReport { set; get; }
        public static string conProviderReport { set; get; }

        public static string dbUser { get; set; }
        public static string dbPass { get; set; }



        public static string conStringName_TF_2ndCon { set; get; }
        public static string conString_TF_2ndCon { set; get; }
        public static string conProvider_TF_2ndCon { set; get; }

        public static string dbUser_TF_2ndCon { get; set; }
        public static string dbPass_TF_2ndCon { get; set; }

        public static string app_db_name { get; set; } = "";



        // Added by Zaman at 30-11-2023
        public static List<dbconstring> conString_List { get; set; } = new List<dbconstring>();

        public static List<cSharp_SPName> cSharp_SPName_List { get; set; }





        //for DMC XML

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
		public static List<FormFields> fParameter_List { get; set; } = new List<FormFields>();
		public static List<FieldValues> FormFieldValues_List { get; set; } = new List<FieldValues>();
        public static List<FormMaster> fMaster_List { get; set; } = new List<FormMaster>();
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

	}

	// Added by Zaman at 30-11-2023
	public class dbconstring
    {
        public string dbName { get; set; }
        public string fullConString { get; set; }
        public string dbProvider { get; set; }

    }

    public class cSharp_SPName
    {
        public string spName { get; set; }
        public string dbName { get; set; }
    }


}
