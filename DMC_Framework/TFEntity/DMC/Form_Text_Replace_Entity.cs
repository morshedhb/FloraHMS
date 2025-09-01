using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class Form_Text_Replace_Entity
	{
		public string tRowId { get; set; }
		public string pattern_type { get; set; } = "TEXT";
		public string pattern_text { get; set; }
		public string replace_with { get; set; }

	}
}
