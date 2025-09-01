using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC.Hub
{
	public class ConnectedUserList
	{
		//public event EventHandler<PropertyChangedEventArgs> PropertyChanged;





		public List<ConnectedUser> Users { get; set; } = new();

		public List<UserMessageEntity> msg_List { get; set; } = new();

		public List<ServerInfo> ServerList = new List<ServerInfo>();


		//private List<ConnectedUser> _Users { get; set; } = new();
		//public List<ConnectedUser> Users
		//{
		//    get
		//    {
		//        return _Users;
		//    }
		//    set
		//    {
		//        _Users = value;

		//        if (value != null)
		//        {
		//            PropertyChangedEventArgs e = new PropertyChangedEventArgs();
		//            e.eventName = "User Added";
		//            e.eventValue = value;

		//            PropertyChanged(this, e);
		//        }
		//    }
		//}


		public int count()
		{
			if (Users != null)
			{
				return Users.Count;
			}
			else
			{
				return 0;
			}
		}

		public string getAvailableServer()
		{
			string rv = "";

			if (ServerList != null && ServerList.Count > 0)
			{
				rv = ServerList.OrderBy(e => e.connection_count).FirstOrDefault()?.server_name ?? "";
			}

			return rv;
		}



		//public class PropertyChangedEventArgs : EventArgs
		//{
		//    public string eventName { get; set; } = "";
		//    public object eventValue { get; set; } = new object();
		//}



		//public void add(ConnectedUser u)
		//{
		//    if (u != null & Users.Any(r => r.user_code == u.user_code))
		//    {
		//        ConnectedUser u1 = Users.FirstOrDefault(r => r.user_code == u.user_code);

		//        u1.currentScreen = u.currentScreen;
		//        u1.ActivityList = u.ActivityList;

		//        if (u1.currentScreen != u.currentScreen)
		//        {
		//            PropertyChangedEventArgs e = new PropertyChangedEventArgs();
		//            e.eventName = "Current Screen Changed";
		//            e.eventValue = u;

		//            PropertyChanged(this, e);
		//        }
		//        if (u1.ActivityList.Count != u.ActivityList.Count)
		//        {
		//            PropertyChangedEventArgs e = new PropertyChangedEventArgs();
		//            e.eventName = "New User Activity Added";
		//            e.eventValue = u;
		//        }

		//    }
		//    else
		//    {
		//        Users.Add(u);

		//        PropertyChangedEventArgs e = new PropertyChangedEventArgs();
		//        e.eventName = "New User Added";
		//        e.eventValue = u;

		//    }
		//}

		//public void remove(ConnectedUser u)
		//{
		//    Users.Remove(u);

		//    PropertyChangedEventArgs e = new PropertyChangedEventArgs();
		//    e.eventName = "User Removed";
		//    e.eventValue = u;

		//}


		//public void changeCurrentScreen(ConnectedUser u)
		//{
		//    Users.FirstOrDefault(r => r.user_code == u.user_code).currentScreen = u.currentScreen;

		//    PropertyChangedEventArgs e = new PropertyChangedEventArgs();
		//    e.eventName = "Current Screen Changed";
		//    e.eventValue = u;

		//    PropertyChanged(this, e);
		//}

		//public void AddUserActivity(ConnectedUser u, string activityString)
		//{
		//    Users.FirstOrDefault(r => r.user_code == u.user_code).ActivityList.Add(activityString);

		//    PropertyChangedEventArgs e = new PropertyChangedEventArgs();
		//    e.eventName = "New Activity Added";
		//    e.eventValue = u;

		//    PropertyChanged(this, e);
		//}






		/*   Application variables added by zaman at 14-02-2025   */

		private string _PrimaryApiServerYN { get; set; } = "Y";
		public string PrimaryApiServerYN
		{
			get
			{
				return _PrimaryApiServerYN;
			}
			set
			{
				_PrimaryApiServerYN = value;
			}
		}

		private DateTime ApiServerStatusMsg_ActiveTime { get; set; }
		private string _ApiServerStatusMsg { get; set; } = "";
		public string ApiServerStatusMsg
		{
			get
			{
				if (PrimaryApiServerYN == "Y")
				{
					if ((DateTime.Now - ApiServerStatusMsg_ActiveTime).TotalSeconds <= 180)
					{
						return _ApiServerStatusMsg;
					}
					else
					{
						_ApiServerStatusMsg = "";
						return _ApiServerStatusMsg;
					}
				}
				else
				{
					return _ApiServerStatusMsg;
				}
			}
			set
			{
				_ApiServerStatusMsg = value;
				ApiServerStatusMsg_ActiveTime = DateTime.Now;
			}
		}


		public string TF_CommonApiUrl { get; set; } = "";
		public string dmcApiUrl { get; set; } = "";
		public string TF_2ndConApiUrl { get; set; } = "";
		public string FloraCommon { get; set; } = "";
		public string FloraBankPublic { get; set; } = "";
		public string FBLogApiUrl { get; set; } = "";
		public string DbAgentApiUrl { get; set; } = "";


		private string _ActiveProfilerYN { get; set; } = "N";
		private DateTime _ProfilerStartTime { get; set; }
		public string ActiveProfilerYN
		{
			get
			{
				if ((DateTime.Now - _ProfilerStartTime).TotalSeconds > 600)
				{
					_ActiveProfilerYN = "N";
					return _ActiveProfilerYN;
				}
				return _ActiveProfilerYN;
			}
			set
			{
				_ActiveProfilerYN = value;
				_ProfilerStartTime = DateTime.Now;
			}
		}
		public int Profiler_UserCode { get; set; } = 0;

	}

}
