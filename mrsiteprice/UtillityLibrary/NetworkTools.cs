using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Division42.NetworkTools.Whois;
using Division42.NetworkTools.PortScan;
using Division42.NetworkTools.TraceRoute;
using Division42.NetworkTools.IcmpPing;
using System.Threading.Tasks;
using System.Threading;
using System.Net;
using mrsiteprice.DataAccess;

namespace mrsiteprice.Website.UtillityLibrary
{
    public class NetworkTools
    {
        public List<string> Ping(string domainName)
        {
            try
            {
                IPingManager pingManager = new PingManager(domainName, TimeSpan.FromSeconds(2));
                List<string> lstResult = new List<string>();
                pingManager.PingResult += (sender, e) =>
                {
                    String responseString;
                    if (e.Success)
                    {
                        responseString = String.Format(
                            "Reply from {0}: bytes={1} time={2}ms TTL={3}", e.Reply.Address,
                            e.Reply.Buffer.Length, e.Reply.RoundtripTime, e.Reply.Options.Ttl);
                    }
                    else
                    {
                        responseString = e.LastException.InnerException.Message;
                    }
                    lstResult.Add(responseString);
                };
                lstResult.Add(string.Format("Pinging {0}...", domainName));
                pingManager.Start();
                Thread.Sleep(5000);
                pingManager.Stop();
                return lstResult;
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "NetworkTools Ping");
                return new List<string>();
            }
        }

        public List<string> TraceRoute(string domainName)
        {
            try
            {
                TraceRouteManager traceRouteManager = new TraceRouteManager();
                List<string> lstResult = new List<string>();
                traceRouteManager.TraceRouteNodeFound += (sender, e) =>
                {
                    lstResult.Add(e.Detail.ToString());
                };
                traceRouteManager.TraceRouteComplete += (sender, e) =>
                {
                    lstResult.Add("Trace complete.");
                };
                lstResult.Add(string.Format("Tracing route to {0}:", domainName));
                lstResult.Add(TraceRouteHopDetail.FormattedTextHeader);
                Task<IEnumerable<TraceRouteHopDetail>> traceEntries = traceRouteManager.ExecuteTraceRoute(domainName);
                traceEntries.Wait();
                return lstResult;
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "NetworkTools TraceRoute");
                return new List<string>();
            }
        }

        public List<string> PortScan(string domainName)
        {
            try
            {
                PortScanManager portScanManager = new PortScanManager(domainName);
                List<string> lstResult = new List<string>();
                portScanManager.PortScanResult += (sender, e) =>
                {
                    lstResult.Add(string.Format("Found port {0} ({1})", e.Port, e.PortType));
                };
                lstResult.Add(string.Format("Scanning ports on {0}", domainName));
                portScanManager.Start(1, 200, PortTypes.Tcp);
                Task.WaitAll(portScanManager.Tasks.ToArray());
                lstResult.Add("Port scan complete.");
                return lstResult;
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "NetworkTools PortScan");
                return new List<string>();
            }
        }

        public string WhoisDetails(string domainName)
        {
            try
            {
                WhoisManager whoisManager = new WhoisManager();
                String result = whoisManager.ExecuteWhoisForDomain("=" + domainName);
                IEnumerable<string> whoisServers = whoisManager.FindWhoisServerInOutput(result);
                string actualResult = string.Empty;
                if (whoisServers != null && whoisServers.Count() > 0)
                {
                    actualResult = whoisManager.ExecuteWhoisForDomain(domainName, whoisServers.First());
                }
                return actualResult;
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB("", "", ex, "NetworkTools WhoisDetails");
                return "";
            }
        }
    }
}