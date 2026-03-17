using System;
using System.Threading.Tasks;
using mrsiteprice.DataAccess;
using mrsiteprice.UtillityLibrary.Screenshoot;
using mrsiteprice.Website.UtillityLibrary;
using System.Collections.Generic;
using System.Web;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using System.Diagnostics;

namespace mrsiteprice.UtillityLibrary
{
    public class MultiTaskProcess
    {
        //private readonly string PhantomJSDirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "Phantomjs");
        //private readonly string CutyCaptDirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "CutyCapt");  
        private readonly string FinalImgDirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshoot", DateTime.Now.ToString("yyyy-MM"));
        private readonly string PhantomJSDirPath = "C:\\SiteSeoScreenShot\\Phantomjs";
        private readonly string CutyCaptDirPath = "C:\\SiteSeoScreenShot\\CutyCapt";
        private readonly string IECaptDirPath = "C:\\SiteSeoScreenShot\\IECapt";
        private readonly string ConvertHTMLtoImageDirPath = "C:\\SiteSeoScreenShot\\ConvertHTMLtoImage";

        private string IP_Address = string.Empty;
        private string Exep_Url = string.Empty;
        public string WithProtocolUrl { get; set; }
        public string WithOutProtocolUrl { get; set; }
        public string docHtml = "";
        public MultiTaskProcess(string ip_Address, string exep_Url)
        {
            IP_Address = ip_Address;
            Exep_Url = exep_Url;
        }
        protected String GetHtml()
        {
            Thread thread = new Thread(new ThreadStart(GetHtmlWorker));
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            return docHtml;
        }
        protected void GetHtmlWorker()
        {
            using (WebBrowser browser = new WebBrowser())
            {
                browser.ScriptErrorsSuppressed = true;
                browser.Navigate(WithProtocolUrl);
                while (browser.ReadyState != WebBrowserReadyState.Complete)
                    System.Windows.Forms.Application.DoEvents();
                docHtml = browser.DocumentText;
            }
        }
        public MetaTagFromHtml CheckHtmlIsAccordingOpenDNS()
        {
            string html;
            try
            {
                html = CommanUtilities.DownloadString(WithProtocolUrl);
                MetaTagFromHtml _MetaTags = new MetaTagFromHtml(html, WithProtocolUrl, "Normal");
                return _MetaTags;
            }
            catch
            {
                try
                {
                    html = GetHtml();
                    MetaTagFromHtml _MetaTags = new MetaTagFromHtml(html, WithProtocolUrl, "Web Browser");
                    return _MetaTags;
                }
                catch
                {
                    html = CommanUtilities.ExecuteCommand(string.Format("cd {0} & phantomjs readhtml.js {1}", PhantomJSDirPath, WithProtocolUrl));
                    MetaTagFromHtml _MetaTags = new MetaTagFromHtml(html, WithProtocolUrl, "Phantom js");
                    return _MetaTags;
                }
            }
        }
        public String FinalImagePathForSave()
        {
            return Path.Combine(DateTime.Now.ToString("yyyy-MM"), String.Format(@"website-{0}-screenshoot-taken-by-{1}.png", CommanUtilities.ToUrlSlug(WithOutProtocolUrl).ToLower(), CommanUtilities.ToUrlSlug(mrsiteprice.Constants.Application.ShortName).ToLower()));
        }
        public async Task<bool> PhantomJSAsync()
        {
            return await Task.Run(() =>
            {
                bool result = false;
                try
                {
                    string domainUrl = CommanUtilities.AddProtocol("www." + WithOutProtocolUrl);
                    string ImageName = String.Format(@"website-{0}-screenshoot-taken-by-{1}.png", CommanUtilities.ToUrlSlug(WithOutProtocolUrl).ToLower(), CommanUtilities.ToUrlSlug(mrsiteprice.Constants.Application.ShortName).ToLower());
                    using (var process = new Process())
                    {
                        
                        process.StartInfo.FileName = "cmd.exe";
                        process.StartInfo.Arguments = "/K " + string.Format("cd {0} & phantomjs phantomimage.js {1} {2} --ignore-ssl-errors", PhantomJSDirPath, domainUrl, ImageName);
                        process.StartInfo.UseShellExecute = false;
                        process.StartInfo.RedirectStandardError = true;
                        process.StartInfo.RedirectStandardOutput = true;
                        process.StartInfo.CreateNoWindow = true;
                        process.OutputDataReceived += OnProcessDataReceived;
                        process.ErrorDataReceived += OnProcessDataReceived;
                        process.EnableRaisingEvents = true;
                        process.Start();
                        try
                        {
                            int ProcessID = process.Id;
                            string ProcessName = process.ProcessName;
                            SeoMainService _SeoMainService = new SeoMainService();
                            _SeoMainService.SaveProcess(ProcessID, ProcessName, WithOutProtocolUrl);
                        }
                        catch
                        {
                        }
                        process.BeginOutputReadLine();
                        process.BeginErrorReadLine();
                        //process.WaitForExit();
                        result = process.WaitForExit(Convert.ToInt32(TimeSpan.FromSeconds(60).TotalMilliseconds));
                        if (!result)
                        {
                            Trace.WriteLine("PhantomJSAsync process timed out; exiting");
                            process.Kill();
                        }
                        process.OutputDataReceived -= OnProcessDataReceived;
                        process.ErrorDataReceived -= OnProcessDataReceived;
                    }
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess PhantomJSAsync");
                }
                finally
                {
                    //FinallyCreateImageSync();
                }
                return result;
            });
        }
        public async Task<bool> CutyCaptAsync()
        {
            return await Task.Run(() =>
            {
                bool result = false;
                try
                {
                    string domainUrl = CommanUtilities.AddProtocol("www." + WithOutProtocolUrl);
                    string ImageName = String.Format(@"website-{0}-screenshoot-taken-by-{1}.png", CommanUtilities.ToUrlSlug(WithOutProtocolUrl).ToLower(), CommanUtilities.ToUrlSlug(mrsiteprice.Constants.Application.ShortName).ToLower());
                    using (var process = new Process())
                    {
                        process.StartInfo.WorkingDirectory = CutyCaptDirPath;
                        process.StartInfo.FileName = Path.Combine(CutyCaptDirPath, "CutyCapt.exe");
                        process.StartInfo.Arguments = string.Format(" --url={0} --out={1} --min-width=1366 --min-height=768 --delay=5000 --out-format=png --js-can-open-windows=off --js-can-access-clipboard=off --private-browsing=on --user-agent=\"Mozilla/5.0 (Windows; U; Windows NT 5.1; en-GB; rv:1.9.2.18) Gecko/20110614 Firefox/3.6.18\"", domainUrl, Path.Combine(CutyCaptDirPath, ImageName));
                        process.StartInfo.UseShellExecute = false;
                        process.StartInfo.RedirectStandardError = true;
                        process.StartInfo.RedirectStandardOutput = true;
                        process.StartInfo.CreateNoWindow = true;
                        process.OutputDataReceived += OnProcessDataReceived;
                        process.ErrorDataReceived += OnProcessDataReceived;
                        process.EnableRaisingEvents = true;
                        process.Start();
                        try
                        {
                            int ProcessID = process.Id;
                            string ProcessName = process.ProcessName;
                            SeoMainService _SeoMainService = new SeoMainService();
                            _SeoMainService.SaveProcess(ProcessID, ProcessName, WithOutProtocolUrl);
                        }
                        catch
                        {
                        }
                        process.BeginOutputReadLine();
                        process.BeginErrorReadLine();
                        //process.WaitForExit();
                        result = process.WaitForExit(Convert.ToInt32(TimeSpan.FromSeconds(60).TotalMilliseconds));
                        if (!result)
                        {
                            Trace.WriteLine("CutyCaptAsync process timed out; exiting");
                            process.Kill();
                        }
                        process.OutputDataReceived -= OnProcessDataReceived;
                        process.ErrorDataReceived -= OnProcessDataReceived;
                    }
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess CutyCaptAsync");
                }
                finally
                {
                    //FinallyCreateImageSync();
                }
                return result;
            });
        }
        public async Task<bool> IECaptAsync()
        {
            return await Task.Run(() =>
            {
                bool result = false;
                try
                {
                    string domainUrl = CommanUtilities.AddProtocol("www." + WithOutProtocolUrl);
                    string ImageName = String.Format(@"website-{0}-screenshoot-taken-by-{1}.png", CommanUtilities.ToUrlSlug(WithOutProtocolUrl).ToLower(), CommanUtilities.ToUrlSlug(mrsiteprice.Constants.Application.ShortName).ToLower());
                    using (var process = new Process())
                    {
                        try
                        {
                            int ProcessID = process.Id;
                            string ProcessName = process.ProcessName;
                            SeoMainService _SeoMainService = new SeoMainService();
                            _SeoMainService.SaveProcess(ProcessID, ProcessName, WithOutProtocolUrl);
                        }
                        catch
                        {
                        }
                        process.StartInfo.WorkingDirectory = IECaptDirPath;
                        process.StartInfo.FileName = Path.Combine(IECaptDirPath, "IECapt.exe");
                        process.StartInfo.Arguments = String.Format(" --url={0} --out={1} --min-width=1366 --silent", domainUrl, Path.Combine(IECaptDirPath, ImageName));
                        process.StartInfo.UseShellExecute = false;
                        process.StartInfo.RedirectStandardError = true;
                        process.StartInfo.RedirectStandardOutput = true;
                        process.StartInfo.CreateNoWindow = true;
                        process.OutputDataReceived += OnProcessDataReceived;
                        process.ErrorDataReceived += OnProcessDataReceived;
                        process.EnableRaisingEvents = true;
                        process.Start();
                        try
                        {
                            int ProcessID = process.Id;
                            string ProcessName = process.ProcessName;
                            SeoMainService _SeoMainService = new SeoMainService();
                            _SeoMainService.SaveProcess(ProcessID, ProcessName, WithOutProtocolUrl);
                        }
                        catch
                        {
                        }
                        process.BeginOutputReadLine();
                        process.BeginErrorReadLine();
                        result = process.WaitForExit(Convert.ToInt32(TimeSpan.FromSeconds(60).TotalMilliseconds));
                        if (!result)
                        {
                            Trace.WriteLine("IECaptAsync process timed out; exiting");
                            process.Kill();
                        }
                        process.OutputDataReceived -= OnProcessDataReceived;
                        process.ErrorDataReceived -= OnProcessDataReceived;
                    }
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess CutyCaptAsync");
                }
                finally
                {
                    //FinallyCreateImageSync();
                }
                return result;
            });
        }
        public async Task<bool> ConvertHTMLtoImageAsync()
        {
            return await Task.Run(() =>
            {
                bool result = false;
                try
                {
                    string domainUrl = CommanUtilities.AddProtocol("www." + WithOutProtocolUrl);
                    string ImageName = String.Format(@"website-{0}-screenshoot-taken-by-{1}.png", CommanUtilities.ToUrlSlug(WithOutProtocolUrl).ToLower(), CommanUtilities.ToUrlSlug(mrsiteprice.Constants.Application.ShortName).ToLower());
                    using (var process = new Process())
                    {                        
                        process.StartInfo.WorkingDirectory = ConvertHTMLtoImageDirPath;
                        process.StartInfo.FileName = Path.Combine(ConvertHTMLtoImageDirPath, "ConvertHTMLtoImage.exe");
                        process.StartInfo.Arguments = String.Format(" /url {0} /dir {1} /name {2} /width 1366 /height 768 /format png /quality 100 /bwidth 1366	/bheight 768", domainUrl, ConvertHTMLtoImageDirPath, ImageName);
                        process.StartInfo.UseShellExecute = false;
                        process.StartInfo.RedirectStandardError = true;
                        process.StartInfo.RedirectStandardOutput = true;
                        process.StartInfo.CreateNoWindow = true;
                        process.OutputDataReceived += OnProcessDataReceived;
                        process.ErrorDataReceived += OnProcessDataReceived;
                        process.EnableRaisingEvents = true;                        
                        process.Start();
                        try
                        {
                            int ProcessID = process.Id;
                            string ProcessName = process.ProcessName;
                            SeoMainService _SeoMainService = new SeoMainService();
                            _SeoMainService.SaveProcess(ProcessID, ProcessName, WithOutProtocolUrl);
                        }
                        catch
                        {
                        }
                        process.BeginOutputReadLine();
                        process.BeginErrorReadLine();
                        process.WaitForExit();
                        process.OutputDataReceived -= OnProcessDataReceived;
                        process.ErrorDataReceived -= OnProcessDataReceived;
                    }
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess CutyCaptAsync");
                }
                finally
                {
                    //FinallyCreateImageSync();
                }
                return result;
            });
        }
        public async Task<bool> WebBrowserAsync()
        {
            return await Task.Run(() =>
            {
                bool result = false;
                try
                {
                    string domainUrl = CommanUtilities.AddProtocol("www." + WithOutProtocolUrl);
                    string ImageName = String.Format(@"website-{0}-screenshoot-taken-by-{1}.png", CommanUtilities.ToUrlSlug(WithOutProtocolUrl).ToLower(), CommanUtilities.ToUrlSlug(mrsiteprice.Constants.Application.ShortName).ToLower());
                    System.Drawing.Image image = mrsiteprice.UtillityLibrary.Screenshoot.Screenshot.Take(domainUrl);
                    MemoryStream mStream = new MemoryStream();
                    image.Save(mStream, image.RawFormat);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess CutyCaptAsync");
                }
                finally
                {
                    //FinallyCreateImageSync();
                }
                return result;
            });
        }
        public async Task<bool> FinallyCreateImageAsync()
        {
            return await Task.Run(() =>
            {
                bool IsNoImage = true;
                try
                {
                    GenerateThumbnail _GenerateThumbnail = new GenerateThumbnail();
                    string domainUrl = CommanUtilities.AddProtocol("www." + WithOutProtocolUrl);
                    string FinalImgName = String.Format(@"website-{0}-screenshoot-taken-by-{1}.png", CommanUtilities.ToUrlSlug(WithOutProtocolUrl).ToLower(), CommanUtilities.ToUrlSlug(mrsiteprice.Constants.Application.ShortName).ToLower());
                    string FinalImgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshoot", DateTime.Now.ToString("yyyy-MM"), FinalImgName);
                    string PhantomJSImgPath = Path.Combine(PhantomJSDirPath, FinalImgName);
                    string CutyCaptImgPath = Path.Combine(CutyCaptDirPath, FinalImgName);
                    string IECaptImgPath = Path.Combine(IECaptDirPath, FinalImgName);
                    string ConvertHTMLtoImageImgPath = Path.Combine(ConvertHTMLtoImageDirPath, FinalImgName);

                    if (!Directory.Exists(FinalImgDirPath))
                    {
                        Directory.CreateDirectory(FinalImgDirPath);
                    }

                    byte[] PhantomJSImgBytes = null; byte[] CutyCaptImgBytes = null; byte[] IECaptImgBytes = null; byte[] ConvertHTMLtoImageImgBytes = null;
                    int PhantomJSImgSize = 0; int CutyCaptImgSize = 0; int IECaptImgSize = 0; int ConvertHTMLtoImageImgSize = 0;

                    if (File.Exists(PhantomJSImgPath))
                    {
                        PhantomJSImgBytes = DoWhile(PhantomJSImgPath);
                        PhantomJSImgSize = PhantomJSImgBytes.Length / 1024;
                    }
                    if (File.Exists(CutyCaptImgPath))
                    {
                        CutyCaptImgBytes = DoWhile(CutyCaptImgPath);
                        CutyCaptImgSize = CutyCaptImgBytes.Length / 1024;
                    }
                    if (File.Exists(IECaptImgPath))
                    {
                        IECaptImgBytes = DoWhile(IECaptImgPath);
                        IECaptImgSize = IECaptImgBytes.Length / 1024;
                    }
                    if (File.Exists(ConvertHTMLtoImageImgPath))
                    {
                        ConvertHTMLtoImageImgBytes = DoWhile(ConvertHTMLtoImageImgPath);
                        ConvertHTMLtoImageImgSize = ConvertHTMLtoImageImgBytes.Length / 1024;
                    }
                    if (PhantomJSImgSize < 11)
                    {
                        PhantomJSImgSize = 0;
                    }
                    if (CutyCaptImgSize < 11)
                    {
                        CutyCaptImgSize = 0;
                    }
                    if (IECaptImgSize < 11)
                    {
                        IECaptImgSize = 0;
                    }
                    if (ConvertHTMLtoImageImgSize < 11)
                    {
                        ConvertHTMLtoImageImgSize = 0;
                    }
                    if (PhantomJSImgSize == 0 && CutyCaptImgSize == 0 && IECaptImgSize == 0)
                    {
                        if (ConvertHTMLtoImageImgSize > 0)
                        {
                            try
                            {
                                _GenerateThumbnail.BytesImageStyleCreate(domainUrl, FinalImgPath, ConvertHTMLtoImageImgBytes);
                                IsNoImage = false;
                            }
                            catch
                            {

                            }
                        }
                        else
                        {
                            try
                            {
                                if (!File.Exists(Path.Combine(FinalImgDirPath, FinalImgName)))
                                {
                                    _GenerateThumbnail.NAImageStyleCreate(domainUrl, FinalImgPath);
                                }
                            }
                            catch
                            {

                            }
                        }
                    }
                    else
                    {
                        if (PhantomJSImgSize >= CutyCaptImgSize && PhantomJSImgSize >= IECaptImgSize)
                        {
                            try
                            {
                                _GenerateThumbnail.BytesImageStyleCreate(domainUrl, FinalImgPath, PhantomJSImgBytes);
                                IsNoImage = false;
                            }
                            catch
                            {

                            }
                        }
                        else if (CutyCaptImgSize >= PhantomJSImgSize && CutyCaptImgSize >= IECaptImgSize)
                        {
                            try
                            {
                                _GenerateThumbnail.BytesImageStyleCreate(domainUrl, FinalImgPath, CutyCaptImgBytes);
                                IsNoImage = false;
                            }
                            catch
                            {

                            }
                        }
                        else if (IECaptImgSize >= PhantomJSImgSize && IECaptImgSize >= CutyCaptImgSize)
                        {
                            try
                            {
                                _GenerateThumbnail.BytesImageStyleCreate(domainUrl, FinalImgPath, IECaptImgBytes);
                                IsNoImage = false;
                            }
                            catch
                            {

                            }
                        }
                        else
                        {
                            if (ConvertHTMLtoImageImgSize > 0)
                            {
                                try
                                {
                                    _GenerateThumbnail.BytesImageStyleCreate(domainUrl, FinalImgPath, ConvertHTMLtoImageImgBytes);
                                    IsNoImage = false;
                                }
                                catch
                                {

                                }
                            }
                            else
                            {
                                try
                                {
                                    if (!File.Exists(Path.Combine(FinalImgDirPath, FinalImgName)))
                                    {
                                        _GenerateThumbnail.NAImageStyleCreate(domainUrl, FinalImgPath);
                                    }
                                }
                                catch
                                {

                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess FinallyCreateImageAsync");
                }
                return IsNoImage;
            });
        }
        public bool FinallyCreateImageSync()
        {
            bool IsNoImage = true;
            try
            {
                GenerateThumbnail _GenerateThumbnail = new GenerateThumbnail();
                string domainUrl = CommanUtilities.AddProtocol("www." + WithOutProtocolUrl);
                string FinalImgName = String.Format(@"website-{0}-screenshoot-taken-by-{1}.png", CommanUtilities.ToUrlSlug(WithOutProtocolUrl).ToLower(), CommanUtilities.ToUrlSlug(mrsiteprice.Constants.Application.ShortName).ToLower());
                string FinalImgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshoot", DateTime.Now.ToString("yyyy-MM"), FinalImgName);
                string PhantomJSImgPath = Path.Combine(PhantomJSDirPath, FinalImgName);
                string CutyCaptImgPath = Path.Combine(CutyCaptDirPath, FinalImgName);
                string IECaptImgPath = Path.Combine(IECaptDirPath, FinalImgName);
                string ConvertHTMLtoImageImgPath = Path.Combine(ConvertHTMLtoImageDirPath, FinalImgName);

                if (!Directory.Exists(FinalImgDirPath))
                {
                    Directory.CreateDirectory(FinalImgDirPath);
                }

                byte[] PhantomJSImgBytes = null; byte[] CutyCaptImgBytes = null; byte[] IECaptImgBytes = null; byte[] ConvertHTMLtoImageImgBytes = null;
                int PhantomJSImgSize = 0; int CutyCaptImgSize = 0; int IECaptImgSize = 0; int ConvertHTMLtoImageImgSize = 0;

                if (File.Exists(PhantomJSImgPath))
                {
                    PhantomJSImgBytes = DoWhile(PhantomJSImgPath);
                    PhantomJSImgSize = PhantomJSImgBytes.Length / 1024;
                }
                if (File.Exists(CutyCaptImgPath))
                {
                    CutyCaptImgBytes = DoWhile(CutyCaptImgPath);
                    CutyCaptImgSize = CutyCaptImgBytes.Length / 1024;
                }
                if (File.Exists(IECaptImgPath))
                {
                    IECaptImgBytes = DoWhile(IECaptImgPath);
                    IECaptImgSize = IECaptImgBytes.Length / 1024;
                }
                if (File.Exists(ConvertHTMLtoImageImgPath))
                {
                    ConvertHTMLtoImageImgBytes = DoWhile(ConvertHTMLtoImageImgPath);
                    ConvertHTMLtoImageImgSize = ConvertHTMLtoImageImgBytes.Length / 1024;
                }
                if (PhantomJSImgSize < 11)
                {
                    PhantomJSImgSize = 0;
                }
                if (CutyCaptImgSize < 11)
                {
                    CutyCaptImgSize = 0;
                }
                if (IECaptImgSize < 11)
                {
                    IECaptImgSize = 0;
                }
                if (ConvertHTMLtoImageImgSize < 11)
                {
                    ConvertHTMLtoImageImgSize = 0;
                }
                if (PhantomJSImgSize == 0 && CutyCaptImgSize == 0 && IECaptImgSize == 0)
                {
                    if (ConvertHTMLtoImageImgSize > 0)
                    {
                        try
                        {
                            _GenerateThumbnail.BytesImageStyleCreate(domainUrl, FinalImgPath, ConvertHTMLtoImageImgBytes);
                            IsNoImage = false;
                        }
                        catch
                        {

                        }
                    }
                    else
                    {
                        try
                        {
                            if (!File.Exists(Path.Combine(FinalImgDirPath, FinalImgName)))
                            {
                                _GenerateThumbnail.NAImageStyleCreate(domainUrl, FinalImgPath);
                            }
                        }
                        catch
                        {

                        }
                    }
                }
                else
                {
                    if (PhantomJSImgSize >= CutyCaptImgSize && PhantomJSImgSize >= IECaptImgSize)
                    {
                        try
                        {
                            _GenerateThumbnail.BytesImageStyleCreate(domainUrl, FinalImgPath, PhantomJSImgBytes);
                            IsNoImage = false;
                        }
                        catch
                        {

                        }
                    }
                    else if (CutyCaptImgSize >= PhantomJSImgSize && CutyCaptImgSize >= IECaptImgSize)
                    {
                        try
                        {
                            _GenerateThumbnail.BytesImageStyleCreate(domainUrl, FinalImgPath, CutyCaptImgBytes);
                            IsNoImage = false;
                        }
                        catch
                        {

                        }
                    }
                    else if (IECaptImgSize >= PhantomJSImgSize && IECaptImgSize >= CutyCaptImgSize)
                    {
                        try
                        {
                            _GenerateThumbnail.BytesImageStyleCreate(domainUrl, FinalImgPath, IECaptImgBytes);
                            IsNoImage = false;
                        }
                        catch
                        {

                        }
                    }
                    else
                    {
                        if (ConvertHTMLtoImageImgSize > 0)
                        {
                            try
                            {
                                _GenerateThumbnail.BytesImageStyleCreate(domainUrl, FinalImgPath, ConvertHTMLtoImageImgBytes);
                                IsNoImage = false;
                            }
                            catch
                            {

                            }
                        }
                        else
                        {
                            try
                            {
                                if (!File.Exists(Path.Combine(FinalImgDirPath, FinalImgName)))
                                {
                                    _GenerateThumbnail.NAImageStyleCreate(domainUrl, FinalImgPath);
                                }
                            }
                            catch
                            {

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess FinallyCreateImageSync");
            }
            return IsNoImage;
        }
        private byte[] DoWhile(string filePath)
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

            //System.IO.File.Delete(filePath);
            return bytes;
        }
        private void OnProcessDataReceived(object sender, DataReceivedEventArgs e)
        {
            Trace.WriteLine("ImageTool output: " + e.Data);
        }
        public String GetWorthImageSync(string WorthPriceShort)
        {
            try
            {
                string ProtocolWWWURL = CommanUtilities.AddProtocol("www." + WithOutProtocolUrl);
                string physicalPath = HttpContext.Current.Server.MapPath("~/WorthImage/");
                string imageName = String.Format(@"website-{0}-worth-image-by-{1}.png", CommanUtilities.ToUrlSlug(CommanUtilities.RemoveProtocol(ProtocolWWWURL)).ToLower(), CommanUtilities.ToUrlSlug(mrsiteprice.Constants.Application.ShortName).ToLower());
                physicalPath += imageName;
                GenerateThumbnail _GenerateThumbnail = new GenerateThumbnail();
                _GenerateThumbnail.generateWorthImage(ProtocolWWWURL, physicalPath, WorthPriceShort);
                return imageName;
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetWorthImageSync");
                return "";
            }
        }
        public async void PortScanAsync(int domainID)
        {
            List<string> PortScan = null;
            var PortScanTask = GetPortScanAsync();
            PortScan = await PortScanTask;
        }
        public async void TraceRouteAsync(int domainID)
        {
            List<string> TraceRoute = null;
            var TraceRouteTask = GetTraceRouteAsync();
            TraceRoute = await TraceRouteTask;
        }
        public async Task<GooglePageSpeed> GetGooglePageSpeedAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    PageSpeedCalculator _PageSpeedCalculator = new PageSpeedCalculator();
                    return _PageSpeedCalculator.Google(WithProtocolUrl, IP_Address, Exep_Url);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetGooglePageSpeedAsync");
                    return null;
                }
            });
        }
        public async Task<mrsiteprice.UtillityLibrary.WhoisData> GetWhoisStatsAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    mrsiteprice.UtillityLibrary.Whois _Whois = new mrsiteprice.UtillityLibrary.Whois();
                    return _Whois.WhoisStats(WithOutProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetWhoisStatsAsync");
                    return null;
                }
            });
        }
        public async Task<Int64> GetGooglePageRankAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    PageRank _PageRank = new PageRank();
                    return _PageRank.Google(WithProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetGoogleStatsAsync");
                    return 0;
                }
            });
        }
        public async Task<Alexa> GetAlexaAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    SearchCatalog _SearchCatalog = new SearchCatalog(WithProtocolUrl);
                    return _SearchCatalog.Alexa;
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetAlexaAsync");
                    return null;
                }
            });
        }
        public async Task<String> GetGoogleIndexPageAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    SearchEngine _SearchEngine = new SearchEngine();
                    return _SearchEngine.google(WithProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetGoogleIndexPageAsync");
                    return "0";
                }
            });
        }
        public async Task<Int64> GetGoogleBackLinksAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    SearchEngine _SearchEngine = new SearchEngine();
                    return _SearchEngine.googleBackLinks(WithProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetGoogleBackLinksAsync");
                    return 0;
                }
            });
        }
        public async Task<String> GetBingIndexPageAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    SearchEngine _SearchEngine = new SearchEngine();
                    return _SearchEngine.bing(WithProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetBingIndexPageAsync");
                    return "0";
                }
            });
        }
        public async Task<MetaTagsData> GetScrapHtmlAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    MetaTags _MetaTags = new MetaTags(WithProtocolUrl);
                    return _MetaTags.MetaTagsData;
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetScrapHtmlAsync");
                    return null;
                }
            });
        }
        public async Task<SocialSignal> GetSocialSignalAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    Social _Social = new Social();
                    return _Social.commanSocialSignal(WithProtocolUrl, IP_Address, Exep_Url);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetFacebookAsync");
                    return null;
                }
            });
        }
        public async Task<Int64> GetFacebookAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    Social _Social = new Social();
                    return _Social.facebook(WithProtocolUrl, IP_Address, Exep_Url);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetFacebookAsync");
                    return 0;
                }
            });
        }
        public async Task<Int64> GetStumbleuponAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    Social _Social = new Social();
                    return _Social.stumbleupon(WithProtocolUrl, IP_Address, Exep_Url);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetStumbleuponAsync");
                    return 0;
                }
            });
        }
        public async Task<Int64> GetGPlusAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    Social _Social = new Social();
                    return _Social.gplus(WithProtocolUrl, IP_Address, Exep_Url);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetGPlusAsync");
                    return 0;
                }
            });
        }
        public async Task<Int64> GetPinteRestAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    Social _Social = new Social();
                    return _Social.pinterest(WithProtocolUrl, IP_Address, Exep_Url);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetPinteRestAsync");
                    return 0;
                }
            });
        }
        public async Task<Int64> GetLinkedInAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    Social _Social = new Social();
                    return _Social.linkedin(WithProtocolUrl, IP_Address, Exep_Url);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetLinkedInAsync");
                    return 0;
                }
            });
        }
        public async Task<Int64> GetTwitterAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    Social _Social = new Social();
                    return _Social.twitter(WithProtocolUrl, IP_Address, Exep_Url);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetTwitterAsync");
                    return 0;
                }
            });
        }
        public async Task<String> GetSiteAdviceGoogleAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    return Diagnostic.google(WithProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetSiteAdviceGoogleAsync");
                    return "";
                }
            });
        }
        public async Task<mcafeeclass> GetSiteAdviceMcafeeAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    return Diagnostic.mcafee(WithProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetSiteAdviceMcafeeAsync");
                    return null;
                }
            });
        }
        public async Task<String> GetSiteAdviceAvgAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    return Diagnostic.avg(WithProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetSiteAdviceAvgAsync");
                    return "";
                }
            });
        }
        public async Task<String> GetSiteAdviceNortonAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    return Diagnostic.norton(WithProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetSiteAdviceNortonAsync");
                    return "";
                }
            });
        }
        public async Task<String> GetSiteAdviceMyWotAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    return Diagnostic.mywot(WithProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetSiteAdviceMyWotAsync");
                    return "";
                }
            });
        }
        public async Task<String> GetIPFromHostNameAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    return CommanUtilities.GetIPFromHostName(WithOutProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetIPFromHostNameAsync");
                    return "";
                }
            });
        }
        public async Task<LocationData> GetWebsiteHostLocationAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    Location _Location = new Location();
                    return _Location.get(CommanUtilities.GetIPFromHostName(WithOutProtocolUrl));
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetWebsiteHostLocationAsync");
                    return null;
                }
            });
        }
        public async Task<List<string>> GetPingInfoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    NetworkTools _NetworkTools = new NetworkTools();
                    return _NetworkTools.Ping(WithOutProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetPingInfoAsync");
                    return new List<string>();
                }
            });
        }
        public async Task<List<string>> GetTraceRouteAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    NetworkTools _NetworkTools = new NetworkTools();
                    return _NetworkTools.TraceRoute(WithOutProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetTraceRouteAsync");
                    return new List<string>();
                }
            });
        }
        public async Task<List<string>> GetPortScanAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    NetworkTools _NetworkTools = new NetworkTools();
                    return _NetworkTools.PortScan(WithOutProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetPortScanAsync");
                    return new List<string>();
                }
            });
        }
        public async Task<string> GetWhoisDetailsAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    NetworkTools _NetworkTools = new NetworkTools();
                    return _NetworkTools.WhoisDetails(WithOutProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetWhoisDetailsAsync");
                    return "";
                }
            });
        }
        public async Task<List<string>> GetHeadersAnalysisAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    DomainHeader _DomainHeader = new DomainHeader();
                    return _DomainHeader.getHeadersAnalysis(WithProtocolUrl);
                }
                catch (Exception ex)
                {
                    SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess GetWhoisDetailsAsync");
                    return new List<string>();
                }
            });
        }
        public void CalculateWebsiteCost(Int64 FbLike, Int64 GPlus, Int64 Tweet, Int64 GoogleIndex, Int64 BingIndex, Int64 YahooIndex, Int64 PageRank, Int64 BackLinks, Int64 AlexaRank, out Double WebsitePrRate, out Double WebsitePrice)
        {
            try
            {
                WebsiteCostCalculator _WebsiteCostCalculator = new WebsiteCostCalculator();
                _WebsiteCostCalculator.setFbLike(FbLike);
                _WebsiteCostCalculator.setGPlus(GPlus);
                _WebsiteCostCalculator.setTweet(Tweet);
                _WebsiteCostCalculator.setGooglePage(Convert.ToInt64(GoogleIndex));
                _WebsiteCostCalculator.setBingPage(Convert.ToInt64(BingIndex));
                _WebsiteCostCalculator.setYahooPage(Convert.ToInt64(YahooIndex));
                _WebsiteCostCalculator.setPageRank(Convert.ToInt64(PageRank));
                _WebsiteCostCalculator.setBackLinks(Convert.ToInt64(BackLinks));
                _WebsiteCostCalculator.setAlexa(Convert.ToInt64(AlexaRank));
                WebsitePrRate = _WebsiteCostCalculator.getPrRate();
                WebsitePrice = _WebsiteCostCalculator.getPrice();
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess CalculateWebsiteCost");
                WebsitePrRate = 0;
                WebsitePrice = 100;
            }
        }
        public string getShortPrice(double websitePrice)
        {
            try
            {
                ShortNumber _ShortNumber = new ShortNumber();
                return _ShortNumber.getShortPrice(websitePrice);
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess getShortPrice");
            }
            return "";
        }
        public EstimatorUniqueData estimatorUniqueData(int AlexaRank)
        {
            try
            {
                Estimator _Estimator = new Estimator(AlexaRank);
                return _Estimator.EstimatorUniqueData;
            }
            catch (Exception ex)
            {
                SeoMainService.SendExcepToDB(IP_Address, Exep_Url, ex, "MultiTaskProcess estimatorUniqueData");
                return null;
            }
        }
    }
}