using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TFEntity.Common;

namespace TFEntity.DMC
{
	[Serializable]
	public class FormSettings
	{
		public int user_code { get; set; }
		public string formid { get; set; }
		public string findText { get; set; }
		public string ShowExecutionLogYN { get; set; } = "N";
		public string ActiveScreen { get; set; } = "Default Screen";
		public string tabId { get; set; }
		public List<MenuEntity> permittedMenu { get; set; }
		public List<OpendScreenEntity> opendScreenList { get; set; } = new List<OpendScreenEntity>();


		//Added by zaman at 24-04-2024
		public string DMC_DB { get; set; }
		public string APP_DB { get; set; }

		public string IslamicYN { get; set; } = "N";
		public List<Form_Text_Replace_Entity> TextReplaceList { get; set; } = new List<Form_Text_Replace_Entity>();

		public string getText(string text)
		{
			string rv = text;

			try
			{
				if (IslamicYN == "Y")
				{
					if (TextReplaceList != null && TextReplaceList.Count > 0)
					{
						foreach (var a in TextReplaceList)
						{
							if (a.pattern_type == "TEXT")//pattern_type could be TEXT or REGX or others
							{


								string pattern = $@"\b{a.pattern_text}\b";
								string replace = a.replace_with;
								rv = Regex.Replace(rv, pattern, replace, RegexOptions.IgnoreCase);





								//if (rv.Contains(a.pattern_text))
								//{
								//	rv = rv.Replace(a.pattern_text, a.replace_with);
								//}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{

			}

			return rv;
		}

		public List<IconClassEntity> iconList { get; set; } = new List<IconClassEntity>();

		public void AddIconInfo(IconClassEntity icon)
		{
			try
			{
				if (iconList != null && iconList.Any(r => r.command_name == icon.command_name))
				{
					//doNothing
				}
				else
				{
					iconList.Add(icon);
				}
			}
			catch (Exception ex)
			{

			}
		}

		/* for DMC Licencing
		public string app_licence_key { get; set; } = "";
		public string app_namespace_name { get; set; } = "";
		public bool isValidLicence(string licence)
		{
			bool rv = true;
			try
			{
				if (!string.IsNullOrEmpty(licence))
				{
					rv = true;
					//if (licence == "a")
					//{
					//	rv = true;
					//}
				}

			}
			catch (Exception ex)
			{
				rv = false;
			}

			return rv;
		}

		*/



		//Added at 30-Sep-2024
		public List<KeyValue_Entity> inProcSessionValueList { get; set; } = new List<KeyValue_Entity>();

		public void AddToInProcSession(string key, object value)
		{
			if (string.IsNullOrEmpty(key)) return;

			if (inProcSessionValueList != null && inProcSessionValueList.Any(r => r.sKey == key))
			{
				inProcSessionValueList.FirstOrDefault(r => r.sKey.Equals(key)).oValue = value;
				return;
			}
			else
			{
				KeyValue_Entity k = new KeyValue_Entity();
				k.sKey = key;
				k.oValue = value;
				inProcSessionValueList.Add(k);
			}
		}

		public object GetInProcSessionValue(string key)
		{
			object rv = new object();
			if (inProcSessionValueList != null && inProcSessionValueList.Any(r => r.sKey == key))
			{
				rv = inProcSessionValueList.FirstOrDefault(r => r.sKey.Equals(key)).oValue;
			}

			return rv;
		}
		public string GetInProcSessionValue_String(string key)
		{
			string rv = "";
			if (inProcSessionValueList != null && inProcSessionValueList.Any(r => r.sKey == key))
			{
				rv = inProcSessionValueList.FirstOrDefault(r => r.sKey.Equals(key)).sValue;
			}

			return rv;
		}



		public void RemoveFormInProcSession(string key)
		{
			if (inProcSessionValueList != null && inProcSessionValueList.Any(r => r.sKey == key))
			{
				var k = inProcSessionValueList.FirstOrDefault(r => r.sKey == key);
				inProcSessionValueList.Remove(k);
			}
		}

		private string _ActiveProfilerYN { get; set; } = "N";
		private int ActiveSeconds { get; set; } = 0;
		public string ActiveProfilerYN
		{
			get
			{

				if (ActiveSeconds > 600)
				{
					_ActiveProfilerYN = "N";
					return _ActiveProfilerYN;
				}

				if (inProcSessionValueList != null && inProcSessionValueList.Count > 0 && inProcSessionValueList.Any(r => r.sKey == "ActiveProfilerYN"))
				{
					string ActiveProfilerYN = inProcSessionValueList.FirstOrDefault(r => r.sKey == "ActiveProfilerYN").sValue;
					if (!string.IsNullOrWhiteSpace(ActiveProfilerYN) && ActiveProfilerYN == "Y")
					{
						_ActiveProfilerYN = "Y";
					}
					else
					{
						_ActiveProfilerYN = "N";
					}
				}
				else
				{
					_ActiveProfilerYN = "N";
				}

				return _ActiveProfilerYN;
			}
			set
			{
				_ActiveProfilerYN = value;
			}
		}


		//Added at 02-02-2025


		//private string _PrimaryApiServerYN { get; set; } = "Y";
		//public string PrimaryApiServerYN
		//{
		//	get
		//	{
		//		return _PrimaryApiServerYN;
		//	}
		//	set
		//	{
		//		_PrimaryApiServerYN = value;
		//	}
		//}

		//private DateTime ApiServerStatusMsg_ActiveTime { get; set; }
		//private string _ApiServerStatusMsg { get; set; } = "";
		//public string ApiServerStatusMsg
		//{
		//	get
		//	{
		//		if (PrimaryApiServerYN == "Y")
		//		{
		//			if ((DateTime.Now - ApiServerStatusMsg_ActiveTime).TotalSeconds <= 180)
		//			{
		//				return _ApiServerStatusMsg;
		//			}
		//			else
		//			{
		//				_ApiServerStatusMsg = "";
		//				return _ApiServerStatusMsg;
		//			}
		//		}
		//		else
		//		{
		//			return _ApiServerStatusMsg;
		//		}
		//	}
		//	set
		//	{
		//		_ApiServerStatusMsg = value;
		//		ApiServerStatusMsg_ActiveTime = DateTime.Now;
		//	}
		//}

	}


	[Serializable]
	public class OpendScreenEntity
	{
		public string FormId { get; set; }
		public DateTime ScreenOpenTime { get; set; }
		public int DMC_Service_Execute_No { get; set; } = 0;
		public string HibridUI_YN { get; set; }
		public string InnerFormYN { get; set; }
	}

	[Serializable]
	public class IconClassEntity
	{
		public string icon_Id { get; set; }
		public string icon_name { get; set; }
		public string icon_class { get; set; }
		public string icon_style_css { get; set; }
		public string command_name { get; set; }
		public string icon_tooltip { get; set; }

	}

}
