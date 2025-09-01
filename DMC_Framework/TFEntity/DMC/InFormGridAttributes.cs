using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class InFormGridAttributes
	{
		/// <summary>
		/// att_id >> Accepted Attributes ID is   CELL_STYLE,COL_CAPTION
		/// </summary>
		public string att_id { get; set; } // Accepted Attributes ID is   CELL_STYLE,COL_CAPTION
        public string att_value { get; set; }
		public string colName { get; set; }//Grid Column Name
		public int row_id { get; set; }// Grid Row Number start form 0




		private string _colCaption { get; set; } = "";
		public string colCaption
		{
			get
			{
				if(string.IsNullOrWhiteSpace(_colCaption))
				{
					return this.colName;
				}
				else
				{
					return _colCaption;
				}
			}
			set
			{
				_colCaption = value;
			}
		}


		public InFormGridAttributes()
		{

		}
		public InFormGridAttributes(string _att_id, string _colName, string _att_value)
		{
			this.att_id = _att_id;
			this.att_value = _att_value;
			this.colName = _colName;
		}
		public InFormGridAttributes(string _att_id, string _colName, string _att_value, string _columnCaption)
		{
			this.att_id = _att_id;
			this.att_value = _att_value;
			this.colName = _colName;
			this.colCaption = _columnCaption;
		}
	}
}
