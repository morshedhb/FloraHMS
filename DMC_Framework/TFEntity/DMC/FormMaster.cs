using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Linq;

namespace TFEntity.DMC
{
	[Serializable]
	public class FormMaster
	{
		public string RID { get; set; }
		public string ClientID { get; set; } = "";
		public string FormID { get; set; } = "";
		public string DeveloperID { get; set; }
		public string Module { get; set; }
		public string FormName { get; set; }
		public DateTime sysdate { get; set; }
		public int Status { get; set; }
		public string AppType { get; set; }
		public int sortOrder { get; set; }
		public string TblName { get; set; }
		public string ChangeTableStructureYN { get; set; }
		public int NumberOfColumns { get; set; }
		public string Voucher_Tab_Show_YN { get; set; }
		public string Logic_Class { get; set; }
		public string DLL_Path { get; set; }
		public string Load_Func_Name { get; set; }
		public string Validation_Func_Name { get; set; }
		public string Save_Func_Name { get; set; }
		public string Update_Func_Name { get; set; }
		public string Del_Func_Name { get; set; }
		public string Find_Func_Name { get; set; }
		public string Lost_Focus_Func_Name { get; set; }
		public string Command_Func_Name { get; set; }

		public string Save_Btn_VisibleYN { get; set; }
		public string Update_Btn_VisibleYN { get; set; }
		public string Delete_Btn_VisibleYN { get; set; }
		public string Voucher_Class { get; set; }
		public string Voucher_DLL_Path { get; set; }
		public string AuthorizeYN { get; set; } = "N";
		public string lc_type_code { get; set; }
		public string charge_voucher_opType { get; set; }
		public string margin_voucher_opType { get; set; }
		public string Copy_Btn_VisibleYN { get; set; } = "N";
		public string reportYN { get; set; } = "N";




		//extra
		//public int controlsInEachTab { get; set; } = 100;
		public string Ref_Field_Value { get; set; } = "";
		//public List<string> TabList { get; set; }//commented at 14Jul2024 and implement using new "FormTabs_Entity" class

		public string showSaveIcon { get; set; } = "Y";
		public string showUpdateIcon { get; set; } = "Y";

		public string QueryString { get; set; } = "";

		public MySession mSession { get; set; } //= new MySession();

		public DateTime ConsoleActiveDateTime { get; set; } //= DateTime.MinValue;
		public string ActiveConsoleYN
		{
			get
			{
				if (Convert.ToString(ConsoleActiveDateTime).Length < 8 || ConsoleActiveDateTime == DateTime.MinValue)
				{
					return "N";
				}
				else
				{
					TimeSpan duration = DateTime.Now - ConsoleActiveDateTime;
					if (duration.Minutes <= 20)
					{
						return "Y";
					}
					else
					{
						return "N";
					}
				}
			}
			set
			{
				if (value == "Y")
				{
					ConsoleActiveDateTime = DateTime.Now;
				}
				else
				{
					ConsoleActiveDateTime = DateTime.MinValue;
				}
			}
		}

		//public List<string> ConsoleMsgList { get; set; } = new List<string>();
		public List<DMC_Console_Massage> ConsoleMsgList { get; set; } = new List<DMC_Console_Massage>();

		public void AddConsoleLog(string msg)
		{
			if (ActiveConsoleYN == "Y")
			{
				DMC_Console_Massage m = new DMC_Console_Massage();
				m.msg = msg;
				m.msg_Datetime = DateTime.Now;

				if (ConsoleMsgList == null || ConsoleMsgList.Count <= 0)
				{
					ConsoleMsgList = new List<DMC_Console_Massage>();
				}

				ConsoleMsgList.Add(m);
			}
			else
			{
				ConsoleMsgList = new List<DMC_Console_Massage>();
			}
		}

		public string ExtentionFormYN { get; set; } = "N";


		private string _ShowFindYN { get; set; } = "Y";

		public string ShowFindYN
		{
			get
			{
				if (AuthorizeYN == "Y" || reportYN == "Y")
				{
					return "N";
				}
				else
				{
					return _ShowFindYN;

				}
			}
			set
			{
				_ShowFindYN = value;

			}

		}

		public List<InFormGrid> ShowGridInfo { get; set; } = new List<InFormGrid>();

		public string ShowHoldButtonYN { get; set; } = "N";

		//This Message will use globally for showing error/success message
		/*
         * 1 = Success
         * 2= warning
         * 0 = validation message
         * -1 = error message
         */

		public string vCode { get; set; } = "";
		public string vMsg { get; set; } = "";

		public string Export_XML_YN { get; set; } = "N";
		public string Export_XML_SP_Name { get; set; } = "";

		public string Export_TXT_YN { get; set; } = "N";
		public string Export_TXT_SP_Name { get; set; } = "";

		public string Export_CSV_YN { get; set; } = "N";
		public string Export_CSV_SP_Name { get; set; } = "";

		public string SecondConnectionYN { get; set; } = "N";

		public bool ShowSpinnerDiv { get; set; } = false;
		public string app_db_name { get; set; } = "";


		public string showModifyApplyIcon_YN { get; set; } = "N";
		public string showModifyIcon_YN { get; set; } = "N";
		public string IslamicYN { get; set; } = "N";

		private string _FormName_Islamic { get; set; }
		public string FormName_Islamic
		{
			get
			{
				return this._FormName_Islamic;
			}
			set
			{
				_FormName_Islamic = value;
				if (this.IslamicYN == "Y" && !string.IsNullOrWhiteSpace(value))
				{
					this.FormName = value;
				}
			}
		}




		public List<DMC_GridUI_Entity> gridValueList { get; set; } = new List<DMC_GridUI_Entity>();
		public DataTable gridFieldSource { get; set; }

		public string SelectCheckBox_YN { get; set; } = "Y";
		public string ShowAddRowYN { get; set; } = "Y";

		public void resetGridUI()
		{
			gridValueList = new List<DMC_GridUI_Entity>();
			if (gridFieldSource != null && gridFieldSource.Rows.Count > 0 && gridFieldSource.Columns.Count > 0)
			{
				for (int i = 0; i < gridFieldSource.Rows.Count; i++)
				{
					foreach (DataColumn dc in gridFieldSource.Columns)
					{
						DMC_GridUI_Entity p = new DMC_GridUI_Entity();
						p.rowid = i;
						p.columnName = dc.ColumnName.ToUpper();
						if (dc.DataType == typeof(DateTime))
						{
							if (!string.IsNullOrWhiteSpace(Convert.ToString(gridFieldSource.Rows[i][dc])))
							{
								p.date_value = Convert.ToDateTime(gridFieldSource.Rows[i][dc]);
							}
						}
						else
						{
							p.value = Convert.ToString(gridFieldSource.Rows[i][dc]);
						}
						this.gridValueList.Add(p);
					}
				}
			}
		}

		public void resetBlankGridUI(List<FormFields> fParameters, List<FieldValues> paramValuesList)
		{
			DataTable dt = new DataTable();
			foreach (FormFields f in fParameters.Where(x => x.VisibleYN == "Y").ToList().OrderBy(r => r.SortOrder))
			{
				string dtColName = this.IslamicYN == "Y" ? f.FieldCaption_Islamic : f.FieldCaption;
				dtColName = dtColName.ToUpper();

				if (In(f.FieldDataType.ToUpper(), "DATETIME", "DATE", "TIMESTAMP"))
				{
					dt.Columns.Add(dtColName, typeof(DateTime));
				}
				else if (In(f.FieldDataType.ToUpper(), "INT", "INTEGER"))
				{
					dt.Columns.Add(dtColName, typeof(int));
				}
				else if (In(f.FieldDataType.ToUpper(), "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
				{
					dt.Columns.Add(dtColName, typeof(decimal));
				}
				else
				{
					dt.Columns.Add(dtColName, typeof(string));
				}
			}

			DataRow dr = dt.NewRow();
			dt.Rows.Add(dr);
			this.gridFieldSource = dt;
			this.resetGridUI();
		}


		bool In<T>(T item, params T[] items)
		{
			if (items == null)
			//throw new ArgumentNullException("items");
			{
				return false;
			}

			return items.Contains(item);
		}




		public void ClearMessage()
		{
			this.vCode = "";
			this.vMsg = "";
		}

		public string CopyEvent { get; set; }

		public string selectedTab { get; set; } = "";

		//public string Modify_Module { get; set; } = "";
		//public string ModifyRef_Col_Value { get; set; } = "";

		public string selectedOtherOperationType { get; set; }


		private string _language { get; set; }
		public string language
		{
			get
			{
				if (string.IsNullOrWhiteSpace(_language))
				{
					_language = "en";
				}
				return _language;
			}
			set
			{
				_language = value;
			}
		}


		public DataTable InnerFormDT { get; set; }


		public InFormGrid SelectedGridInfo { get; set; } = new InFormGrid();//currently using for SAVE/UPDATE Actions


		public List<DMC_ViewBag> FormViewBag { get; set; } = new List<DMC_ViewBag>();

		public void addToViewBag(string View_Name, string valueObject, string valueString)
		{
			if (FormViewBag != null && FormViewBag.Any(r => r.View_Name == View_Name))
			{
				FormViewBag.SingleOrDefault(r => r.View_Name == View_Name).valueObject = valueObject;
				FormViewBag.SingleOrDefault(r => r.View_Name == View_Name).valueString = valueString;
			}
			else
			{
				DMC_ViewBag v = new DMC_ViewBag();
				v.View_Name = View_Name;
				v.valueObject = valueObject;
				v.valueString = valueString;
				FormViewBag.Add(v);
			}
		}

		public void removeFromViewBag(string View_Name)
		{
			if (FormViewBag != null && FormViewBag.Any(r => r.View_Name == View_Name))
			{
				var itemToRemove = FormViewBag.Single(r => r.View_Name == View_Name);
				if(itemToRemove != null)
				{
					FormViewBag.Remove(itemToRemove);
				}
			}

		}


		public string FindTextBox_EnableYN { get; set; } = "Y";


		public FormSettings formSettings { get; set; }

		public IList<FormLoadExecutionLog> FormLoadLogList = new List<FormLoadExecutionLog>();

		public void Log(string message)
		{
			try
			{
				if (formSettings.ShowExecutionLogYN == "Y")
				{
					if (FormLoadLogList != null)
					{
						this.FormLoadLogList.Add(new FormLoadExecutionLog { Date = DateTime.Now, Text = message });
					}
				}
			}
			catch (Exception ex)
			{

			}
		}


		public string ConsoleWithDataYN { get; set; } = "N";

		public DataTable unAuthDt { get; set; } = new DataTable();

		public string hasLocalValue_YN { get; set; } = "N";

		public string hasDoFind_LocalJobs_YN { get; set; } = "N";
		public string hasDoFind_SubJobs_YN { get; set; } = "N";
		public string hasModifyField_YN { get; set; } = "N";



		/// <summary>
		/// preview entry screen inside authorize screen
		/// </summary>
		public string EntryFormID { get; set; } = "";

		/// <summary>
		/// entry screen's query string for preview inside authorize screeen
		/// </summary>
		public string EntryFormQueryString { get; set; } = "";

		/// <summary>
		/// Show specific account information in page load event. Normally AuthorizeKey will be the value.
		/// </summary>
		public string EntryFormDoFindText { get; set; }

		/// <summary>
		/// reloading entry form inside authorize screen
		/// </summary>
		public string ReloadEntryFormYN { get; set; } = "N";

		public bool showAuthrizeBtn { get; set; } = true;
		public bool showUnAuthrizeBtn { get; set; } = true;

		public string Edit_RID { get; set; } = "";

		public string DownloadAsTextYN { get; set; } = "N";
		public string TXT_STR { get; set; } = "";
		public string Assign_Server_Name { get; set; } = "";
		public string Assign_Server_ip { get; set; } = "";


		#region ListBox
		public string ListBox_showYN { get; set; } = "N";
		public string ListBox_position { get; set; } = "Left";// Left or Right;
		public string ShowEmptyListBox_YN { get; set; } = "N";
		public string ListBox_FontSize { get; set; } = "13px";



		public List<string> ListBoxItemList { get; set; } = new List<string>();
		public DataTable ListBoxDataSource { get; set; } = new DataTable();
		public void doListBoxDataBind(DataTable dt)
		{
			ListBoxItemList = new List<string>();
			ListBoxDataSource = dt;
			doListBoxDataBind();
		}
		public void doListBoxDataBind()
		{
			if (ListBoxDataSource != null && ListBoxDataSource.Columns.Count > 0 && ListBoxDataSource.Rows.Count > 0)
			{
				foreach (DataRow dr in ListBoxDataSource.Rows)
				{
					ListBoxItemList.Add(Convert.ToString(dr[0]));
				}
			}
		}

		private string _ListBox_SelectedItem { get; set; } = "";
		public string ListBox_SelectedItem
		{
			get
			{
				if (_ListBox_SelectedItem != null && _ListBox_SelectedItem != "")
				{
					return _ListBox_SelectedItem;
				}
				else
				{
					return null;
				}
			}
			set
			{
				if (ListBox_showYN == "Y" && ListBoxItemList != null && ListBoxItemList.Count > 0)
				{
					_ListBox_SelectedItem = value;
				}

			}
		}
		//public string ListBox_SelectedItem { get; set; } = "";

		#endregion


		public string Clear_Btn_VisibleYN { get; set; } = "Y";
		public List<FormTabs_Entity> TabList { get; set; } = new List<FormTabs_Entity>();
		public string Validate_Btn_VisibleYN { get; set; } = "N";

		public string UserDefinePopup_ShowYN { get; set; } = "N";
		public ShowConfirmationDialogModal_Entity UserDefinePopupAttribute { get; set; } = new ShowConfirmationDialogModal_Entity();


		//Added by zaman at 11-04-2025
		public List<AuthorizeFormTabEntity> AuthFormTabList { get; set; } = new List<AuthorizeFormTabEntity>();

	}

	[Serializable]
	public class FormLoadExecutionLog
	{
		public DateTime Date { get; set; }
		public string Text { get; set; }
	}


	[Serializable]
	public class AuthorizeFormTabEntity
	{
		public string Tab_Name { get; set; }
		public string TabShowYN { get; set; } = "Y";
		//public string Tab_Form_Id { get; set; } = "";
		//public string Tab_Form_QueryString { get; set; } = "";

		public List<DataTable> gridDtList { get; set; } = new List<DataTable>();

	}

}
