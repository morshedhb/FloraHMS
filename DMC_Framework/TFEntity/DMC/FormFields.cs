using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
using System.Text.RegularExpressions;
using Microsoft.Blazor.WebMethod.Core;

namespace TFEntity.DMC
{
    [Serializable]
    public class FormFields
    {
        public string RID { get; set; }
        public string SystemFieldYN { get; set; }
        public string FormID { get; set; }
        public string DeveloperID { get; set; }
        public int FieldIndex { get; set; }
        public string FieldCaption { get; set; }
        public string FieldDataType { get; set; }
        public int FieldDataTypeLength { get; set; }
        public int LengthAfterDecimal { get; set; }
        public string enableYN { get; set; } = "Y";
        public string SessionValueToken { get; set; }
        public string CheckValueYN { get; set; } = "N";
        public string ColName { get; set; }
        public string VisibleYN { get; set; } = "Y";
        public string DefaultValues { get; set; }
        public string UniqueYN { get; set; } = "N";
        public string NullYN { get; set; } = "Y";
        public string FindYN { get; set; } = "N";
        public string AutoCompleteTable { get; set; }
        public string AutoCompleteColumn { get; set; }
        public string AutoCompleteMultiSelectYN { get; set; } = "N";
        public string AutoCompleteEnableFilterYN { get; set; } = "N";
        public string EncryptYN { get; set; } = "N";
        public string ShowReportYN { get; set; } = "Y";
        public string Ref_Field_YN { get; set; } = "N";
        public decimal SortOrder { get; set; } = 1;
        public int TabID { get; set; }
        public string AutoCompleteQuery { get; set; } = "";
        public string Change_Event_YN { get; set; } = "N";
        public string Update_Col_YN { get; set; } = "N";
        public string TBL_NAME { get; set; } = "";
        public string FieldCaption_Islamic { get; set; } = "";
        public string Find_Query { get; set; }
        public DateTime tSysDate { get; set; }
        public string Left_Right { get; set; }

        public string control_extention { get; set; }
        //private string _Control_Type { get; set; }//null = Textbox, DD = DropDown, TA = Text Area, GRID = Grid
        public string Control_Type { get; set; }
        //{
        //    get
        //    {
        //        return _Control_Type;
        //    }
        //    set
        //    {
        //        if (value != null)
        //        {
        //            if (value.Contains(">>"))
        //            {
        //                string[] valueTokens = value.Split(">>");
        //                _Control_Type = valueTokens[0];

        //                if (valueTokens.Length > 1)
        //                {
        //                    this.control_extention = valueTokens[1];
        //                }

        //            }
        //        }
        //        else
        //        {
        //            _Control_Type = value;
        //        }
        //    }
        //}
        public string btn_excelYN { get; set; } = "N";





        //extra 
        public string TabName { get; set; } = "";



        /*//bid09112021>>
         private string _FieldValue { get; set; }
         public string FieldValue
         {
             get
             {
                if (_FieldValue != null && _FieldValue.Contains("''"))
                {
                    return _FieldValue;
                }
                else if (_FieldValue != null && _FieldValue.Contains("'"))
                {
                    return _FieldValue.Replace("'", "''");
                }
                else
                {
                    return _FieldValue;
                }
             }
            set
            {
                _FieldValue = value;
            }
         }
        */




        /*
        private string _FieldValue { get; set; }
        public string FieldValue
        {
            get
            {
                //"INT", "DECIMAL", "NUMERIC", "NUMBER"
                if (_FieldValue != null && _FieldValue != "" && FieldDataType != null && FieldDataType != "")
                {
                    if (FieldDataType.ToUpper() == "INT" || FieldDataType.ToUpper() == "DECIMAL" || FieldDataType.ToUpper() == "NUMERIC" || FieldDataType.ToUpper() == "NUMBER")
                    {
                        return _FieldValue.Replace(",", "");
                    }
                    else
                    {
                        return _FieldValue;
                    }
                }
                else
                {
                    return _FieldValue;
                }
            }
            set
            {
                _FieldValue = value;
            }
        }

        */

        private string _FieldValue { get; set; }
        public string FieldValue// { get; set; }
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Control_Type))
                {
                    //do nothing
                }
                else if (Control_Type == "DD" && enableYN == "N")
                {
                    if (_FieldValue == "-1")
                    {
                        _FieldValue = "";
                    }
                }

                return _FieldValue;
            }
            set
            {
                _FieldValue = value;
            }
        }



        //public DateTime FieldDateValue { get; set; }

        //public string ExecuteLostFocusEvent_YN { get; set; } = "N";
        private DateTime _FieldDateValue { get; set; }
        private string dateValue { get; set; }
        public DateTime FieldDateValue
        {
            get
            {
                /*
                if (_FieldDateValue.ToLocalTime().Year < 1920)
                {
                    return _FieldDateValue;
                }
                else
                {
                    return _FieldDateValue.ToLocalTime();
                }
                */
                if (string.IsNullOrWhiteSpace(dateValue))
                {
                    new InspectSystemMethod().SystemDatetime();
                    return DateTime.MinValue;
                }
                else
                {
					//return Convert.ToDateTime(dateValue).ToLocalTime();
					return Convert.ToDateTime(dateValue);
				}

			}
            set
            {
                if (value.ToLocalTime().Year < 1920)
                {
                    dateValue = "";
                }
                else
                {

                    dateValue = value.ToLocalTime().ToString("dd-MMM-yyyy");
                    //dateValue = DateTime.ParseExact(value.ToString("dd-MMM-yyyy"), "dd/MM/yyyy", null).ToLocalTime().ToString("dd-MMM-yyyy");


                    //_FieldDateValue = value.ToLocalTime();// bid at 10-04-2023
                    ////FieldValue = value.ToLocalTime().ToString("dd-MMM-yyyy");// Bid Added 13-02-2022

                    //_FieldDateValue = Convert.ToDateTime(value.ToString("dd-MMM-yyyy")).ToLocalTime();//bid at 11-04-2023
                }
                //this.ExecuteLostFocusEvent_YN = "Y";
            }
        }


        //For FindYN { get; set; }
        public bool isFindPopupShowHide { get; set; } = true;
        public bool isAutoCompletePopupShowHide { get; set; } = true;
        public string DoubleClickedValue { get; set; } = "";
        public string AutoCompleteFindText { get; set; } = "";

        private string _FieldValue_Lable { get; set; } = "";
        public string FieldValue_Lable
        {
            get
            {
                return _FieldValue_Lable;
            }
            set
            {
                _FieldValue_Lable = value;

                //if(value != null && !string.IsNullOrWhiteSpace(value))
                //{
                //	FieldValue_Lable_List = new List<string>();
                //	if (!FieldValue_Lable_List.Any(r => r == value))
                //	{
                //		FieldValue_Lable_List.Add(value);
                //	}
                //}

            }
        }
        public List<string> FieldValue_Lable_List { get; set; }// = new List<string>();

        public string Full_Lable_Text
        {
            get
            {
                return getFull_Lable_Text();
            }
        }

        private string getFull_Lable_Text()
        {
            string rv = "";

            if (FieldValue_Lable_List != null && FieldValue_Lable_List.Count > 1)
            {
                foreach (string ss in FieldValue_Lable_List)
                {
                    if (string.IsNullOrWhiteSpace(rv))
                    {
                        if (string.IsNullOrWhiteSpace(ss))
                        {
                            rv = ss;
                        }
                        else
                        {
                            if (ss.ToUpper().Contains("PADDING"))
                            {
                                rv = ss;
                            }
                            else
                            {
                                rv = $@"<span style=""padding-left: 15px;"">{ss}</span>";
                            }
                        }
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(ss))
                        {
                            rv = $@"{rv}<br />{ss}";
                        }
                        else
                        {
                            if (ss.ToUpper().Contains("PADDING"))
                            {
                                rv = $@"{rv}<br />{ss}";
                            }
                            else
                            {
                                string s1 = $@"<span style=""padding-left: 15px;"">{ss}</span>";
                                rv = $@"{rv}<br />{s1}";
                            }
                        }
                    }
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(_FieldValue_Lable))
                {
                    rv = _FieldValue_Lable;
                }
                else
                {
                    if (_FieldValue_Lable.ToUpper().Contains("PADDING"))
                    {
                        rv = _FieldValue_Lable;
                    }
                    else
                    {
                        rv = $@"<span style=""padding-left: 15px;"">{_FieldValue_Lable}</span>";
                    }
                }

            }

            return rv;
        }

        public string FieldValue_Lable_Ref { get; set; } = "";





        public string ScreeningYN { get; set; } = "N";
        public DMC_SacntionScreening screening { get; set; } = new DMC_SacntionScreening();

        public string SyncBtnYN { get; set; } = "N";

        public bool spinnerShow { get; set; } = false;
        public string ClearValueWhileCopyYN { get; set; } = "N";
        public string SecondConnectionYN { get; set; } = "N";

        public string UploadBtnYN { get; set; } = "N";

        public string CoreFieldYN { get; set; } = "Y";
        public string tbl_col_name { get; set; } = "";

        public string for_ModifyYN { get; set; } = "";
        public string Modify_Module { get; set; } = "";
        public string old_value { get; set; } = "";
        public string validation_sp_name { get; set; } = "";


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
                        p.columnName = dc.ColumnName;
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
                        p.RID = this.RID;

						this.gridValueList.Add(p);
                    }
                }
            }
        }


        public string tab_col_no { get; set; }
        public List<TBL_COL_NAME_REMAP> tbl_col_name_remap_List { get; set; }
        public int MinLength { get; set; }
        //public bool ExecuteLostFocusEvent { get; set; }

        public string Field_File_Extention { get; set; }
        public string Selected_File_Extention { get; set; }
		//public string txt_file_content { get; set; } = "";
		public string Selected_File_Name { get; set; }
		public string getTextContent()
        {
            string rv = "";

            try
            {
                if (Control_Type == "UPLOAD" && Field_File_Extention != null && Field_File_Extention != "" && Field_File_Extention.Length > 0 && Field_File_Extention.ToLower().Contains("text"))
                {
                    if (FieldValue != null && FieldValue != "" && FieldValue.Length > 0)
                    {
                        rv = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(FieldValue));
                    }
                }
            }
            catch (Exception ex)
            {
                rv = "";
            }

            return rv;
        }

        public List<string> getTextLines()
        {
            List<string> rvList = new List<string>();

            try
            {
                string fullTextContect = getTextContent();
                if(fullTextContect != null && fullTextContect.Length > 0 )
                {
                    var result = Regex.Split(fullTextContect, "\r\n|\r|\n");
                    foreach (string s in result)
                    {
                        rvList.Add(s);
                    }
                }
            }
            catch (Exception ex)
            {
                rvList = new List<string>();
            }

            return rvList;
        }


        public string LossFocus_UserDefinePopup_ShowYN { get; set; } = "N";
		public ShowConfirmationDialogModal_Entity UserDefinePopupAttribute { get; set; } = new ShowConfirmationDialogModal_Entity();

        //Added at 04-11-2024
		public string ThreeDot_Button_ShowYN { get; set; } = "Y";

        public string Local_Customize_YN { get; set; } = "N";

	}
}
