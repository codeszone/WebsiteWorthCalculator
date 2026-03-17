using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNet.SignalR;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace mrsiteprice.Website.Hubs
{
    public class ProgressHub : Hub
    {
        public static void SendMessage(string msg, string connId)
        {            
            var hubContext = GlobalHost.ConnectionManager.GetHubContext<ProgressHub>();
            hubContext.Clients.Client(connId).sendMessage(string.Format(msg), connId);
        }

        public static void SendMessage(string msg, int count, int progressCount, string connId)
        {
            var hubContext = GlobalHost.ConnectionManager.GetHubContext<ProgressHub>();
            hubContext.Clients.Client(connId).sendMessage(string.Format(msg + " {0}% of {1}%", progressCount, count), connId);
        }
    }
}