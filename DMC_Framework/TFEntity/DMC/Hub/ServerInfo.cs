using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC.Hub
{
	public class ServerInfo
	{
		public string server_name { get; set; }
		public string server_ip { get; set; }
		public int connection_count { get; set; } = 0;
	}
}
