using System;
using System.IO;
using System.Web;
using System.Xml;
using System.Net;
using System.Linq;
using System.Data;
using System.Text;
using System.Drawing;
using System.Net.Http;
using System.Threading;
using mrsiteprice.Model;
using System.Diagnostics;
using System.Drawing.Text;
using System.Globalization;
using System.IO.Compression;
using System.Threading.Tasks;
using mrsiteprice.DataAccess;
using System.Xml.Serialization;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace mrsiteprice.UtillityLibrary
{
    public class CommanUtilities
    {
        public static bool ContainsUnicodeCharacter(string input)
        {
            const int MaxAnsiCode = 255;
            return input.Any(c => c > MaxAnsiCode);
        }

        public static async Task<string> GetFinalRedirectedUrl(string WithProtocolUrl)
        {
            try
            {
                WithProtocolUrl = AddProtocol(WithProtocolUrl);
                HttpClient client = new HttpClient();
                HttpResponseMessage response = await client.GetAsync(WithProtocolUrl);
                response.EnsureSuccessStatusCode();
                string responseUri = response.RequestMessage.RequestUri.ToString();
                Uri _uri = new Uri(responseUri);
                return RemoveProtocol(_uri.Host);
            }
            catch
            {
                return RemoveProtocol(WithProtocolUrl);
            }
        }

        public static String AddProtocol(String domain)
        {
            return "http://" + domain;
        }

        public static String RemoveProtocol(String domain)
        {
            return Regex.Replace(domain, @"^(?:http(?:s)?://)?(?:www(?:[0-9]+)?\.)?", String.Empty, RegexOptions.IgnoreCase);
        }

        private bool ValidationControl(String domain)
        {
            if (String.IsNullOrEmpty(domain))
                throw new ArgumentNullException();

            // for url validation
            if (!Uri.IsWellFormedUriString(domain, UriKind.RelativeOrAbsolute))
                throw new Exception();

            // another validation method -- using optional
            if (!IsValidUrl(domain))
                throw new Exception();

            return true;
        }

        public static bool IsValidUrl(string url)
        {
            return Regex.IsMatch(url, @"(http|https)://([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?");
        }

        public static String GetIPFromHostName(String hostName)
        {
            string IPAddress = String.Empty;
            IPHostEntry NameToIpAddress;
            NameToIpAddress = Dns.GetHostEntry(hostName);
            foreach (IPAddress Address in NameToIpAddress.AddressList)
            {
                IPAddress = Address.ToString();
            }
            return IPAddress;
        }

        public static String ObjectToXml(object obj)
        {
            if (obj != null)
            {
                var settings = new XmlWriterSettings
                {
                    Indent = true,
                    OmitXmlDeclaration = false,
                    Encoding = Encoding.GetEncoding("UTF-16")
                };
                var namespaces = new XmlSerializerNamespaces();
                namespaces.Add(String.Empty, String.Empty);
                var serializer = new XmlSerializer(obj.GetType());
                using (var stringWriter = new StringWriter())
                {
                    using (var xmlWriter = XmlWriter.Create(stringWriter, settings))
                    {
                        serializer.Serialize(xmlWriter, obj, namespaces);
                    }
                    return stringWriter.ToString();
                }
            }
            else
            {
                return null;
            }
        }

        public static string DownloadString(string link)
        {
            WebClient wc = null;
            try
            {
                wc = new WebClient();
                wc.Headers.Add("User-Agent", "Mozilla/5.0 (Windows; U; Windows NT 6.1; en-GB; rv:1.9.2.12) Gecko/20101026 Firefox/3.6.12");
                wc.Headers.Add("Accept", "*/*");
                wc.Headers.Add("Accept-Language", "en-gb,en;q=0.5");
                wc.Headers.Add("Accept-Charset", "utf-8;q=0.7,*;q=0.7");
                wc.Headers.Add("Accept-Encoding", "gzip,deflate");               
                wc.Encoding = Encoding.UTF8;
                byte[] b = wc.DownloadData(link);

                MemoryStream output = new MemoryStream();
                using (GZipStream g = new GZipStream(new MemoryStream(b), CompressionMode.Decompress))
                {
                    g.CopyTo(output);
                }

                return Encoding.UTF8.GetString(output.ToArray());
            }
            catch
            {
                System.Net.WebClient c = new System.Net.WebClient();
                String data = c.DownloadString(link);
                return data;
            }
            finally
            {
                if (wc != null)
                {
                    wc.Dispose();
                }
            }
        }

        public static String GetWebSiteHtml(String Url)
        {
            System.Net.WebClient c = new System.Net.WebClient();
            String data = c.DownloadString(Url);
            return data;
        }

        public static String ToUrlSlug(String value)
        {
            value = value.ToLowerInvariant();
            var bytes = Encoding.GetEncoding("Cyrillic").GetBytes(value);
            value = Encoding.ASCII.GetString(bytes);
            value = Regex.Replace(value, @"\s", "-", RegexOptions.Compiled);
            value = Regex.Replace(value, @"[^\w\s\p{Pd}]", "", RegexOptions.Compiled);
            value = value.Trim('-', '_');
            value = Regex.Replace(value, @"([-_]){2,}", "$1", RegexOptions.Compiled);
            return value;
        }

        public static byte[] ConvertTextToImage(String txt, String fontname, int fontsize, Color bgcolor, Color fcolor, int width, int Height)
        {
            txt = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txt);
            Bitmap objBmpImage = new Bitmap(1, 1);
            var stream = new MemoryStream();
            int intWidth = 0; int intHeight = 0;
            Brush brush = new SolidBrush(Color.Black);
            FontFamily family = new FontFamily("Cambria");
            Font objFont = new Font(family, 50.0f, FontStyle.Bold | FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            Graphics objGraphics = Graphics.FromImage(objBmpImage);
            intWidth = (int)objGraphics.MeasureString(txt, objFont).Width + 10;
            intHeight = (int)objGraphics.MeasureString(txt, objFont).Height + 10;
            objBmpImage = new Bitmap(objBmpImage, new Size(intWidth, intHeight));
            objGraphics = Graphics.FromImage(objBmpImage);
            objGraphics.Clear(System.Drawing.ColorTranslator.FromHtml("#FF7F27"));
            objGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighSpeed;
            objGraphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixel;
            objGraphics.DrawString(txt, objFont, brush, 1, 1);
            objGraphics.Flush();
            objBmpImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            return stream.ToArray();
        }

        public static int CountChars(String value)
        {
            int result = 0;
            bool lastWasSpace = false;
            foreach (char c in value)
            {
                if (char.IsWhiteSpace(c))
                {
                    if (lastWasSpace == false)
                    {
                        result++;
                    }
                    lastWasSpace = true;
                }
                else
                {
                    result++;
                    lastWasSpace = false;
                }
            }
            return result;
        }

        public static int CountNonSpaceChars(String value)
        {
            int result = 0;
            foreach (char c in value)
            {
                if (!char.IsWhiteSpace(c))
                {
                    result++;
                }
            }
            return result;
        }

        public static string GetVisitor(string UserHostAddress)
        {
            string strIPAddress = string.Empty;
            string strVisitorCountry = string.Empty;
            strIPAddress = UserHostAddress;
            IVisitorsGeographicalLocation _objLocation;
            _objLocation = new ClsVisitorsGeographicalLocation();
            DataTable _objDataTable = _objLocation.GetLocation(strIPAddress);
            if (_objDataTable != null)
            {
                if (_objDataTable.Rows.Count > 0)
                {
                    strVisitorCountry =
                                "IP: "
                                + strIPAddress
                                + ", TIMESTAMP: "
                                + Convert.ToString(System.DateTime.Now)
                                + ", CITY: "
                                + Convert.ToString(_objDataTable.Rows[0]["City"]).ToUpper()
                                + ", COUNTRY: "
                                + Convert.ToString(_objDataTable.Rows[0]["CountryName"]).ToUpper()
                                + ", COUNTRY CODE: "
                                + Convert.ToString(_objDataTable.Rows[0]["CountryCode"]).ToUpper();
                }
                else
                {
                    strVisitorCountry = null;
                }
            }
            return strVisitorCountry;
        }

        public static string ExecuteCommand(string Command)
        {
            string result = "";
            try
            {
                ProcessStartInfo ProcessInfo;
                Process Process;

                ProcessInfo = new ProcessStartInfo("cmd.exe", "/K " + Command);
                ProcessInfo.CreateNoWindow = true;
                ProcessInfo.UseShellExecute = false;
                ProcessInfo.RedirectStandardOutput = true;
                Process = Process.Start(ProcessInfo);
                result = Process.StandardOutput.ReadToEnd();
            }
            catch { }
            return result;
        }

        public static byte[] DoWhile(string filePath)
        {
            byte[] bytes = new byte[0];
            bool fail = true;
            while (fail)
            {
                try
                {
                    using (FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {
                        bytes = new byte[file.Length];
                        file.Read(bytes, 0, (int)file.Length);
                    }
                    fail = false;
                }
                catch
                {
                    Thread.Sleep(500);
                }
            }
            System.IO.File.Delete(filePath);
            return bytes;
        }

        public static string GetCurrentSubDomain()
        {
            string host = HttpContext.Current.Request.Url.Host;
            if (host.Split('.').Length > 2)
            {
                int index = host.IndexOf(".");
                if (host.Substring(0, index) == "www")
                {
                    return "";
                }
                else
                {
                    return host.Substring(0, index).ToLower().Trim();
                }
            }
            return "";
        }

        public static string GetSubDomainUrl(string domain)
        {
            return "http://" + domain.Replace(".", "") + ".mrsiteprice.com";
        }
    }
}

public interface IVisitorsGeographicalLocation
{
    DataTable GetLocation(string strIPAddress);
}

public class ClsVisitorsGeographicalLocation : IVisitorsGeographicalLocation
{
    public DataTable GetLocation(string strIPAddress)
    {
        WebRequest _objWebRequest = WebRequest.Create("http://www.freegeoip.net/xml/" + strIPAddress);
        WebProxy _objWebProxy = new WebProxy("http://www.freegeoip.net/xml/" + strIPAddress, true);
        _objWebRequest.Proxy = _objWebProxy;
        _objWebRequest.Timeout = 2000;
        try
        {
            WebResponse _objWebResponse = _objWebRequest.GetResponse();
            XmlTextReader _objXmlTextReader = new XmlTextReader(_objWebResponse.GetResponseStream());
            DataSet _objDataSet = new DataSet();
            _objDataSet.ReadXml(_objXmlTextReader);
            return _objDataSet.Tables[0];
        }
        catch
        {
            return null;
        }
    }
}