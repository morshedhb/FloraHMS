using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class DMC_ViewBag
	{
		public string View_Name { get; set; }
		public object valueObject { get; set; }	
		public string valueString { get; set; }	

	}
}
