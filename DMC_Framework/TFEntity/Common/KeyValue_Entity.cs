using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.Common
{
    [Serializable]
    public class KeyValue_Entity
    {
        public string sKey { get; set; }
        public object oValue { get; set; }

        private string _sValue { get; set; }
		public string sValue
        {

            get
            {
                if(_sValue != null)
                {
					return _sValue;
				}
                else
                {
                    return Convert.ToString(oValue);
                }
			}
            set
            {
                _sValue = value;
                oValue = value;

            }

        }




    }
}
