using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC.Hub
{
	public class ConnectedUser
	{
		//public event EventHandler<ConnectedUserPropertyChangedEventArgs> PropertyChanged;

		//public class ConnectedUserPropertyChangedEventArgs : EventArgs
		//{
		//    public string eventName { get; set; } = "";
		//    public object eventValue { get; set; } = new object();
		//}


		public string user_guid { get; set; } = Guid.NewGuid().ToString();
		public int user_code { get; set; } = 0;
		public string user_name { get; set; }
		public List<string> ActivityList { get; set; } = new List<string>();
		public string currentScreen { get; set; }
		public string Assign_Server { get; set; }
		public void addActivity(string activity)
		{
			if (ActivityList != null && ActivityList.Count == 100)
			{
				ActivityList.RemoveAt(0);
				this.ActivityList.Add(activity);
			}
			else
			{
				this.ActivityList.Add(activity);
			}
		}
		public string ShowAuditLogTab_YN { get; set; } = "N";
		public string ConsoleUsers_YN { get; set; } = "N";
		public FormSettings formSettings { get; set; } = new FormSettings();

	}
}
