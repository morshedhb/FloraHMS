using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFEntity.Common;

namespace TFEntity.DMC
{
	[Serializable]
	public class ShowConfirmationDialogModal_Entity
	{
		public string DMC_QUESTION { get; set; } = "Are you sure ?";
		public string DMC_MODAL_TITLE { get; set; } = "Confirmtaion ?";
		public string DMC_COMPONENT_NAME { get; set; } = "";
		public string Show_Yes_Btn_YN { get; set; } = "Y";
		public string Show_Yes_Btn_Caption { get; set; } = "YES";
		public string Show_No_Btn_YN { get; set; } = "Y";
		public string Show_No_Btn_Caption { get; set; } = "NO";

		public List<KeyValue_Entity> paramList { get; set; } = new List<KeyValue_Entity>();


		public void addParam(string key, object value)
		{
			if (string.IsNullOrEmpty(key)) return;

			if(paramList != null && paramList.Any(r=>r.sKey == key))
			{
				paramList.FirstOrDefault(r=>r.sKey.Equals(key)).oValue = value;
				return;
			}
			else
			{
				KeyValue_Entity k = new KeyValue_Entity();
				k.sKey = key;
				k.oValue = value;
				paramList.Add(k);
			}
		}



	}
}
