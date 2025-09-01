using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.Common
{
	[Serializable]
	public class DB_Profiler_Entity
	{
		public string ActiveProfilerYN { get; set; } = "N";
		public string profile_user_code { get; set; } = "Sys";
		public DB_Profiler_Entity() { }

		public DB_Profiler_Entity(int userCode)
		{
			ActiveProfilerYN = "Y";
			profile_user_code = Convert.ToString(userCode);
		}
	}
}
