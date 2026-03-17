using System;
using System.IO;
using System.Web;
using System.Drawing;
using mrsiteprice.DataAccess;
using SeoCheckTool.DynamicImage;
using SeoCheckTool.DynamicImage.Fluent;
using SeoCheckTool.DynamicImage.Layers;
using mrsiteprice.Constants;
using SeoCheckTool.DynamicImage.Filters;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using SeoCheckTool.DynamicImage.Caching;
using System.Drawing.Drawing2D;

namespace mrsiteprice.UtillityLibrary.Screenshoot
{
    public class GenerateThumbnail
    {
        public void NAImageStyleCreate(string domainUrl, string FinalImgPath)
        {
            string imageTextMassage = "\n" + CommanUtilities.RemoveProtocol(domainUrl).Trim() + " \nthumbnail \ncomming soon";
            var editedImage = new CompositionBuilder().FillBackgroundColor(Colors.White)
            .WithLayer(
                        LayerBuilder.Text.Width(526).Height(274).Text(imageTextMassage).FontSize(35).ForeColor(SeoCheckTool.DynamicImage.Color.FromHtml("#df4a43"))
                        .StrokeWidth(0).StrokeColor(Colors.Blue).FontCustomFontFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "content", "Fonts", "ADamnMess.ttf"))
                        .FontName("A Damn Mess").Multiline().VerticalTextAlignment(VerticalAlignment.Center).HorizontalTextAlignment(TextAlignment.Center)
                        .WithFilter(FilterBuilder.Border.Width(20).Fill(Colors.LightGray))
                      )
            .WithLayer(
                        LayerBuilder.Text.Text(domainUrl).FontSize(13).Anchor(SeoCheckTool.DynamicImage.AnchorStyles.BottomCenter).
                        VerticalTextAlignment(VerticalAlignment.Center).AnchorPadding(5).ForeColor(Colors.Black)
                      )
            .WithLayer(
                        LayerBuilder.Text.Text("http://www.MRSitePrice.com").FontSize(13).Anchor(SeoCheckTool.DynamicImage.AnchorStyles.TopCenter).
                        VerticalTextAlignment(VerticalAlignment.Center).AnchorPadding(5).ForeColor(SeoCheckTool.DynamicImage.Color.FromHtml("#df4a43"))
                      )
            .WithLayer(
                        LayerBuilder.Image.SourceFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "content", "Images", "logo_transparent.png")).WithFilter(FilterBuilder.Resize.To(80, 80))
                        .Anchor(SeoCheckTool.DynamicImage.AnchorStyles.TopRight).PaddingTop(22).PaddingRight(22)
                      )
            .WithLayer(
                        LayerBuilder.Image.SourceFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "content", "Images", "logo_transparent.png")).WithFilter(FilterBuilder.Resize.To(80, 80))
                        .Anchor(SeoCheckTool.DynamicImage.AnchorStyles.BottomLeft).PaddingBottom(22).PaddingLeft(22)
                      )
            .WithLayer(
                        LayerBuilder.Image.SourceUrl("https://www.google.com/s2/favicons?domain_url=" + domainUrl).WithFilter(FilterBuilder.Resize
                        .To(30, 30, SeoCheckTool.DynamicImage.Filters.ResizeMode.Fill)).Anchor(SeoCheckTool.DynamicImage.AnchorStyles.TopCenter).PaddingTop(22)
                      );
            editedImage.SaveTo(FinalImgPath);
        }        

        public void BytesImageStyleCreate(string domainUrl, string FinalImgPath, byte[] ImagesBytes)
        {            
            try
            {
                byte[] CropedImage = CropImageBytes(ImagesBytes, 1366, 786, true);
                var editedImage = new CompositionBuilder()
                .WithLayer(
                            SeoCheckTool.DynamicImage.Fluent.LayerBuilder.Image.SourceBytes(CropedImage)                            
                            .WithFilter(FilterBuilder.Resize.To(526,274))
                            .WithFilter(FilterBuilder.Border.Width(20).Fill(Colors.LightGray))
                          )
                .WithLayer(
                            LayerBuilder.Text.Text(domainUrl).FontSize(13).Anchor(SeoCheckTool.DynamicImage.AnchorStyles.BottomCenter).
                            VerticalTextAlignment(VerticalAlignment.Center).AnchorPadding(5).ForeColor(Colors.Black)
                          )
                .WithLayer(
                            LayerBuilder.Text.Text("http://www.MRSitePrice.com").FontSize(13).Anchor(SeoCheckTool.DynamicImage.AnchorStyles.TopCenter).
                            VerticalTextAlignment(VerticalAlignment.Center).AnchorPadding(5).ForeColor(SeoCheckTool.DynamicImage.Color.FromHtml("#df4a43"))
                          )
                .WithLayer(
                            LayerBuilder.Image.SourceFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "content", "Images", "logo_transparent.png")).WithFilter(FilterBuilder.Resize.To(80, 80))
                            .Anchor(SeoCheckTool.DynamicImage.AnchorStyles.TopRight).PaddingTop(22).PaddingRight(22)
                          )
                .WithLayer(
                            LayerBuilder.Image.SourceFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "content", "Images", "logo_transparent.png")).WithFilter(FilterBuilder.Resize.To(80, 80))
                            .Anchor(SeoCheckTool.DynamicImage.AnchorStyles.BottomLeft).PaddingBottom(22).PaddingLeft(22)
                          );
                editedImage.SaveTo(FinalImgPath);
            }
            catch
            {
                try
                {
                    var editedImage = new CompositionBuilder()
                    .WithLayer(
                                SeoCheckTool.DynamicImage.Fluent.LayerBuilder.Image.SourceBytes(ImagesBytes)
                                //.WithFilter(FilterBuilder.Crop.To(800, 500))
                                .WithFilter(FilterBuilder.Resize.To(526, 274))
                                .WithFilter(FilterBuilder.Border.Width(20).Fill(Colors.LightGray))
                              )
                    .WithLayer(
                                LayerBuilder.Text.Text(domainUrl).FontSize(13).Anchor(SeoCheckTool.DynamicImage.AnchorStyles.BottomCenter).
                                VerticalTextAlignment(VerticalAlignment.Center).AnchorPadding(5).ForeColor(Colors.Black)
                              )
                    .WithLayer(
                                LayerBuilder.Text.Text("http://www.MRSitePrice.com").FontSize(13).Anchor(SeoCheckTool.DynamicImage.AnchorStyles.TopCenter).
                                VerticalTextAlignment(VerticalAlignment.Center).AnchorPadding(5).ForeColor(SeoCheckTool.DynamicImage.Color.FromHtml("#df4a43"))
                              )
                    .WithLayer(
                                LayerBuilder.Image.SourceFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "content", "Images", "logo_transparent.png")).WithFilter(FilterBuilder.Resize.To(80, 80))
                                .Anchor(SeoCheckTool.DynamicImage.AnchorStyles.TopRight).PaddingTop(22).PaddingRight(22)
                              )
                    .WithLayer(
                                LayerBuilder.Image.SourceFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "content", "Images", "logo_transparent.png")).WithFilter(FilterBuilder.Resize.To(80, 80))
                                .Anchor(SeoCheckTool.DynamicImage.AnchorStyles.BottomLeft).PaddingBottom(22).PaddingLeft(22)
                              );
                    editedImage.SaveTo(FinalImgPath);
                }
                catch
                {                    
                }
            }
        }

        public void generateWorthImage(string domainUrl, string savePath, string WorthPrice)
        {
            var editedImage = new CompositionBuilder().ImageFormat(SeoCheckTool.DynamicImage.DynamicImageFormat.Png).FillBackgroundColor(Colors.Transparent)
            .WithLayer(
                          SeoCheckTool.DynamicImage.Fluent.LayerBuilder.Image.SourceFile("~/Content/images/gold-coin-website-worth.png")
                          .WithFilter(SeoCheckTool.DynamicImage.Fluent.FilterBuilder.Resize.ToWidth(340))
                      )
            .WithLayer(
                          SeoCheckTool.DynamicImage.Fluent.LayerBuilder.Text.Text(WorthPrice.Trim()).Anchor(SeoCheckTool.DynamicImage.AnchorStyles.BottomCenter).FontName("ARIAL").FontSize(30).AnchorPadding(0).PaddingBottom(100).FontBold()
                      );
            editedImage.SaveTo(savePath);
        }

        public byte[] CropImageBytes(byte[] ImagesBytes, int Width, int Height, bool needToFill)
        {
            Image image = (Bitmap)((new ImageConverter()).ConvertFrom(ImagesBytes));
            #region calculations
            int sourceWidth = image.Width;
            int sourceHeight = image.Height;
            int sourceX = 0;
            int sourceY = 0;
            double destX = 0;
            double destY = 0;
            double nScale = 0;
            double nScaleW = 0;
            double nScaleH = 0;
            nScaleW = ((double)Width / (double)sourceWidth);
            nScaleH = ((double)Height / (double)sourceHeight);
            if (!needToFill)
            {
                nScale = Math.Min(nScaleH, nScaleW);
            }
            else
            {
                nScale = Math.Max(nScaleH, nScaleW);
                destY = (Height - sourceHeight * nScale) / 2;
                destX = (Width - sourceWidth * nScale) / 2;
            }
            if (nScale > 1)
                nScale = 1;
            int destWidth = (int)Math.Round(sourceWidth * nScale);
            int destHeight = (int)Math.Round(sourceHeight * nScale);
            #endregion
            System.Drawing.Bitmap bmPhoto = null;
            try
            {
                bmPhoto = new System.Drawing.Bitmap(destWidth + (int)Math.Round(2 * destX), destHeight + (int)Math.Round(2 * destY));
            }
            catch (Exception ex)
            {
                throw new ApplicationException(string.Format("destWidth:{0}, destX:{1}, destHeight:{2}, desxtY:{3}, Width:{4}, Height:{5}",destWidth, destX, destHeight, destY, Width, Height), ex);
            }
            using (System.Drawing.Graphics grPhoto = System.Drawing.Graphics.FromImage(bmPhoto))
            {
                grPhoto.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                grPhoto.CompositingQuality = CompositingQuality.HighQuality;
                grPhoto.SmoothingMode = SmoothingMode.HighQuality;
                Rectangle to = new System.Drawing.Rectangle((int)Math.Round(destX), (int)Math.Round(destY), destWidth, destHeight);
                Rectangle from = new System.Drawing.Rectangle(sourceX, sourceY, sourceWidth, sourceHeight);
                grPhoto.DrawImage(image, to, from, System.Drawing.GraphicsUnit.Pixel);
                using (var ms = new MemoryStream())
                {
                    bmPhoto.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
                    return ms.ToArray();
                }
            }
        }
    }
}