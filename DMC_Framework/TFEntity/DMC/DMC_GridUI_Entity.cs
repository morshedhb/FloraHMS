using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
    [Serializable]
    public class DMC_GridUI_Entity
    {
        public int rowid { get; set; }
        public string? columnName { get; set; } = null;

        public string _value { get; set; }
        public string value {
            get
            {
                return this._value;
            }
            set
            {
                this._value = value;
            }
        }

        private DateTime _date_value { get; set; }
        public DateTime date_value
        {
            get
            {
                if (_date_value.ToLocalTime().Year < 1920)
                {
                    return _date_value;
                }
                else
                {
                    return _date_value.ToLocalTime();
                }

            }
            set
            {
                if (value.ToLocalTime().Year < 1920)
                {
                    //this.value = "";
                }
                else
                {
                    _date_value = value.ToLocalTime();
                    this.value = value.ToLocalTime().ToString("dd-MMM-yyyy");
                }
            }
        }
        public bool spinnerShow { get; set; } = false;
        public bool isSelected { get; set; } = false;

        public string RID { get; set; } //Only used in GridControl. This is Main Field's RID

        public string inputValueYN { get; set; }


		//Added 21-10-2024
		public string UserDefinePopup_ShowYN { get; set; } = "N";
		public ShowConfirmationDialogModal_Entity UserDefinePopupAttribute { get; set; } = new ShowConfirmationDialogModal_Entity();

        public string GridCellRID { get; set; }

	}
}
