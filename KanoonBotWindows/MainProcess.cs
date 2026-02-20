using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Security.Policy;
using System.Web;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using HtmlAgilityPack;
using Serilog;

namespace KanoonBotWindows
{
    public partial class MainProcess : Form
    {
        private string _searchText;
        private readonly HttpClient _client;
        private List<Result> _results;
        private readonly ILogger _logger = LoggerConfig.Logger;
        private CancellationTokenSource _cancellationToken;
        private List<KeyValuePair<string, string>> _unsuccessfulLinks = [];
        private StartWindows _startWindows;
        private DateTime _fromDateTime;
        private DateTime _toDateTime;

        public MainProcess(string searchText, DateTime fromDateTime, DateTime toDateTime, StartWindows startWindows)
        {
            InitializeComponent();
            _searchText = searchText;
            _client = new HttpClient()
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
            _results = new List<Result>();
            _cancellationToken = new CancellationTokenSource();
            _startWindows = startWindows;
            _fromDateTime = fromDateTime;
            _toDateTime = toDateTime;
        }

        private async void MainProcess_Load(object sender, EventArgs e)
        {
            try
            {
                // Step 1 & 2: Search and scrape data
                await foreach (decimal progress in SearchAsync())
                {
                    SearchPercentProgressBar.Value = (int)Math.Floor(progress) > 100 ? 100 : (int)Math.Floor(progress);
                    SearchPercentNumber.Text = progress.ToString(new CultureInfo("fa")) + "%";
                }

                var unsuccessfulPercent =
                    (int)Math.Ceiling((decimal)_unsuccessfulLinks.Count / (_results.Count + _unsuccessfulLinks.Count) *
                                      100);

                string messageText = "";
                if (unsuccessfulPercent is > 0 and <= 25)
                {
                    messageText =
                        $"مهتاب عزیز تعداد کمی از لینک‌ها که حدود {unsuccessfulPercent} درصد کل می‌شدند، دریافتشون با مشکل مواجه شد! با این حال اگر میخوای با کلیک بر روی دکمه بله میتونم لینک‌هایی که با موفقیت دریافت شدند رو در قالب وورد بهت بدم. همچنین در نظر داشته باش که بالای فایل وورد لینک های ناموفق همراه کدهای خطاشون (که میتونی برای پسرت بفرستی) رو هم اضافه میکنم تا خودت بتونی دستی اضافشون کنی. یا اینم که میتونی عملیات رو با کلیک بر روی نه لغو کنی و دوباره ربات رو اجرا کنی.\nمیخوای فایل وورد رو برات بسازم؟";
                }
                else if (unsuccessfulPercent is > 25 and <= 50)
                {
                    messageText =
                        $"مهتاب عزیز تعداد زیادی از لینک‌ها که حدود {unsuccessfulPercent} درصد کل می‌شدند، دریافتشون با مشکل مواجه شد! با این حال اگر میخوای با کلیک بر روی دکمه بله میتونم لینک‌هایی که با موفقیت دریافت شدند رو در قالب وورد بهت بدم. همچنین در نظر داشته باش که بالای فایل وورد لینک های ناموفق همراه کدهای خطاشون (که میتونی برای پسرت بفرستی) رو هم اضافه میکنم تا خودت بتونی دستی اضافشون کنی. یا اینم که میتونی عملیات رو با کلیک بر روی نه لغو کنی و دوباره ربات رو اجرا کنی.\nمیخوای فایل وورد رو برات بسازم؟";
                }
                else if (unsuccessfulPercent is > 50 and <= 75)
                {
                    messageText =
                        $"مهتاب عزیز تعداد قابل توجهی از لینک‌ها که حدود {unsuccessfulPercent} درصد کل می‌شدند، دریافتشون با مشکل مواجه شد! با این حال اگر میخوای با کلیک بر روی دکمه بله میتونم لینک‌هایی که با موفقیت دریافت شدند رو در قالب وورد بهت بدم. همچنین در نظر داشته باش که بالای فایل وورد لینک های ناموفق همراه کدهای خطاشون (که میتونی برای پسرت بفرستی) رو هم اضافه میکنم تا خودت بتونی دستی اضافشون کنی. یا اینم که میتونی عملیات رو با کلیک بر روی نه لغو کنی و دوباره ربات رو اجرا کنی.\nمیخوای فایل وورد رو برات بسازم؟";
                }
                else if (unsuccessfulPercent > 75)
                {
                    messageText =
                        $"مهتاب عزیز تقریبا اکثر لینک‌ها که حدود {unsuccessfulPercent} درصد کل می‌شدند، دریافتشون با مشکل مواجه شد! با این حال اگر میخوای با کلیک بر روی دکمه بله میتونم لینک‌هایی که با موفقیت دریافت شدند رو در قالب وورد بهت بدم. همچنین در نظر داشته باش که بالای فایل وورد لینک های ناموفق همراه کدهای خطاشون (که میتونی برای پسرت بفرستی) رو هم اضافه میکنم تا خودت بتونی دستی اضافشون کنی. یا اینم که میتونی عملیات رو با کلیک بر روی نه لغو کنی و دوباره ربات رو اجرا کنی.\nمیخوای فایل وورد رو برات بسازم؟";
                }

                var result = string.IsNullOrEmpty(messageText)
                    ? DialogResult.Yes
                    : MessageBox.Show(messageText, "خطا در دریافت لینک‌ها", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                if (result == DialogResult.Yes)
                {
                    _results = _results.OrderBy(r => r.Province).ToList();
                    // Step 3 & 4: Create Word document
                    await foreach (decimal progress in CreateWordDocument())
                    {
                        FileCreationProgressBar.Value = (int)Math.Floor(progress) > 100 ? 100 : (int)Math.Floor(progress);
                        FileCreationNumber.Text = progress.ToString(new CultureInfo("fa")) + "%";
                    }
                }

                result = MessageBox.Show("مهتاب جان تو تونستی :) فایل ووردت آمادست!. بازم باهام کار داری؟",
                    "عملیات موفق", MessageBoxButtons.YesNo);

                this.Close();

                if (result == DialogResult.Yes)
                    _startWindows.Show();
                else
                    _startWindows.Close();
            }
            catch (OperationCanceledException)
            {
                // ignored
            }
        }

        private async IAsyncEnumerable<decimal> SearchAsync()
        {
            int? resultCount = null;
            // Step 1: Get search text and URL encode it
            _searchText = HttpUtility.UrlEncode(_searchText);
            var fromDateUrlString = HttpUtility.UrlEncode(_fromDateTime.ToString("yyyy/MM/dd"));
            var toDateUrlString = HttpUtility.UrlEncode(_toDateTime.ToString("yyyy/MM/dd"));


            // Step 2: Scrape data in an infinite loop
            int page = 1;
            while (true)
            {
                _cancellationToken.Token.ThrowIfCancellationRequested();

                string url =
                    $"https://kanoonnews.ir/page/search.xhtml?a=1&q={_searchText}&dr=custom&df={fromDateUrlString}&dt={toDateUrlString}&sort=date&pageSize=50&pi={page}";
                string htmlContent = "";
                try
                {
                    htmlContent = await FetchHtmlWithRetryAsync(url);
                }
                catch (Exception ex)
                {
                    var errorCode = Guid.NewGuid().ToString().Replace("-", "");
                    _logger.Error(ex, errorCode);
                    _unsuccessfulLinks.Add(new KeyValuePair<string, string>(url, errorCode));
                }

                var htmlDoc = new HtmlAgilityPack.HtmlDocument();
                htmlDoc.LoadHtml(htmlContent);

                if (resultCount == null)
                {
                    // Step 2.1: Get total result count
                    var countNode = htmlDoc.DocumentNode.SelectSingleNode("//*[@id=\"search\"]/section[2]/header/div");
                    resultCount = int.Parse(countNode.InnerText.Replace(" نتیجه برای جستجوی شما.", "").Replace("٬", "")
                        .Trim().ToEnglishNumbers());
                }

                // Step 2.2: Extract links
                var linkNodes = htmlDoc.DocumentNode.SelectNodes("//*[@id=\"search\"]/section[2]/div/ul/li/div/h3/a");
                if (linkNodes == null || linkNodes.Count == 0) break; // Step 2.4: Break if no links

                foreach (var node in linkNodes.Select((value, i) => new { i, Value = value }))
                {
                    _cancellationToken.Token.ThrowIfCancellationRequested();

                    string href = $"https://kanoonnews.ir{node.Value.GetAttributeValue("href", "")}";
                    if (href.StartsWith("https://kanoonnews.ir/news") ||
                        href.StartsWith("https://kanoonnews.ir/photo")) // Step 2.3: Exclude photo links
                    {
                        await ProcessLinkAsync(href);
                    }
                    else
                    {
                    }

                    var processedCount = page switch
                    {
                        <= 50 => (page - 1) * 50 + node.i + 1,
                        _ => 2500 + (page - 51) * 20 + node.i + 1
                    };
                    var percent = Math.Floor(((decimal)processedCount / resultCount.Value) * 10000) / 100;
                    yield return percent;
                }

                page++; // Increment page counter
            }
        }

        private async Task ProcessLinkAsync(string link)
        {
            try
            {
                var htmlContent = await FetchHtmlWithRetryAsync(link);

                var htmlDoc = new HtmlAgilityPack.HtmlDocument();
                htmlDoc.LoadHtml(htmlContent);

                var province = htmlDoc.DocumentNode
                    .SelectSingleNode("//*[@id=\"header\"]/div[2]/div/div[2]/span")?.InnerText.Trim() ?? "ستاد";
                string text = htmlDoc.DocumentNode.SelectSingleNode("//*[@id=\"item\"]/p")?.InnerText.Trim()
                              ?? htmlDoc.DocumentNode.SelectSingleNode("//*[@id=\"photo\"]/div/div[2]/div/p")?.InnerText
                                  .Trim()
                              ?? "N/A";
                string pictureUrl = htmlDoc.DocumentNode.SelectSingleNode("//*[@id=\"item\"]/figure/a/img")
                                        ?.GetAttributeValue("src", "")
                                    ?? htmlDoc.DocumentNode.SelectSingleNode("//*[@id=\"photo\"]/section/div/a[1]/img")
                                        ?.GetAttributeValue("src", "")
                                    ?? "";

                _results.Add(new Result
                {
                    Link = link,
                    Province = province,
                    Text = text,
                    PictureUrl = pictureUrl
                });
            }
            catch (Exception ex)
            {
                var errorCode = Guid.NewGuid().ToString().Replace("-", "");
                _logger.Error(ex, errorCode);
                _unsuccessfulLinks.Add(new KeyValuePair<string, string>(link, errorCode));
            }
        }

        private async Task<string> FetchHtmlWithRetryAsync(string url)
        {
            bool firstTime = true;
            while (true)
            {
                try
                {
                    HttpResponseMessage response = await _client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync();
                }
                catch (Exception ex)
                {
                    if (ex is TimeoutException ||
                        (ex is HttpRequestException &&
                         (ex.InnerException is System.Net.Sockets.SocketException or TimeoutException or IOException ||
                          ex.Message.Contains("timeout", StringComparison.InvariantCultureIgnoreCase))) ||
                        (ex is TaskCanceledException &&
                         (ex.InnerException is System.Net.Sockets.SocketException or TimeoutException or IOException ||
                          ex.Message.Contains("timeout", StringComparison.InvariantCultureIgnoreCase))))
                    {
                        var result = firstTime
                            ? MessageBox.Show("مهتاب جان فک کنم نتت قطعه! میخوای دوباره تلاش کنم؟",
                                "اتصال ناموفق", MessageBoxButtons.YesNo, MessageBoxIcon.Error,
                                MessageBoxDefaultButton.Button1)
                            : MessageBox.Show("هنوزم قطعه... دوباره تلاش کنم؟",
                                "اتصال ناموفق", MessageBoxButtons.YesNo, MessageBoxIcon.Error,
                                MessageBoxDefaultButton.Button1);
                        firstTime = false;
                        if (result != DialogResult.Yes)
                        {
                            _startWindows.Show();
                            await _cancellationToken.CancelAsync();
                            this.Close();
                        }
                    }
                    else
                    {
                        throw;
                    }
                }
            }
        }

        private async IAsyncEnumerable<decimal> CreateWordDocument()
        {
            if (!Directory.Exists("نتایج"))
            {
                Directory.CreateDirectory("نتایج");
            }
            using (WordprocessingDocument doc =
                   WordprocessingDocument.Create($"نتایج/{DateTime.Now:yy-MM-dd-HH-mm}.docx", WordprocessingDocumentType.Document))
            {
                MainDocumentPart mainPart = doc.AddMainDocumentPart();
                mainPart.Document = new Document();
                Body body = new Body();

                // Add Errors
                if (_unsuccessfulLinks.Count > 0)
                {
                    Paragraph heading = new Paragraph(
                        new ParagraphProperties(
                            new BiDi(), // RTL
                            new Justification { Val = JustificationValues.Center } // Centered
                        ),
                        new Run(
                            new Text("لینک‌های ناموفق") { Space = SpaceProcessingModeValues.Preserve }
                        )
                    );
                    body.Append(heading);

                    Table unsuccessfulResultTable = new Table();

                    // Define table properties (borders and width)
                    TableProperties unsuccessfulTblProps = new TableProperties(
                        new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct }, // 100% width
                        new TableBorders(
                            new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new InsideHorizontalBorder
                            { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                            new InsideVerticalBorder
                            { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 }
                        )
                    );
                    unsuccessfulResultTable.Append(unsuccessfulTblProps);

                    // Define column widths (1:3:3 ratio)
                    TableGrid unsuccessfulGrid = new TableGrid(
                        new GridColumn { Width = "2495" }, // 1 part for Province
                        new GridColumn { Width = "7480" } // 3 parts for Text
                    );
                    unsuccessfulResultTable.Append(unsuccessfulGrid);

                    // Header row with Persian headers
                    TableRow unsuccessfulHeaderRow = new TableRow();
                    unsuccessfulHeaderRow.Append(
                        new TableCell(new Paragraph(new ParagraphProperties(new BiDi()),
                            new Run(new Text("لینک خبر")))), // link
                        new TableCell(new Paragraph(new ParagraphProperties(new BiDi()),
                            new Run(new Text("کد خطا")))) // Province
                    );
                    unsuccessfulResultTable.Append(unsuccessfulHeaderRow);

                    // Data rows
                    foreach (var result in _unsuccessfulLinks)
                    {
                        TableRow row = new TableRow();

                        string relId = mainPart.AddHyperlinkRelationship(new Uri(result.Key), true).Id;
                        Hyperlink hyperlink = new Hyperlink(new Run(new Text("لینک"))) { Id = relId };
                        row.Append(
                            new TableCell(new Paragraph(new ParagraphProperties(new BiDi()), hyperlink))
                        );

                        row.Append(
                            new TableCell(new Paragraph(new ParagraphProperties(new BiDi()),
                                new Run(new Text(result.Value)))) // RTL text
                        );

                        unsuccessfulResultTable.Append(row);
                    }

                    body.Append(unsuccessfulResultTable);
                }

                // Add table heading "نتایج"
                Paragraph resultsHeading = new Paragraph(
                    new ParagraphProperties(
                        new BiDi(), // RTL
                        new Justification { Val = JustificationValues.Center } // Centered
                    ),
                    new Run(
                        new Text("نتایج") { Space = SpaceProcessingModeValues.Preserve }
                    )
                );
                body.Append(resultsHeading);

                Table resultTable = new Table();

                // Define table properties (borders and width)
                TableProperties tblProps = new TableProperties(
                    new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct }, // 100% width
                    new TableBorders(
                        new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                        new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                        new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                        new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                        new InsideHorizontalBorder
                        { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                        new InsideVerticalBorder
                        { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 }
                    )
                );
                resultTable.Append(tblProps);

                // Define column widths (1:3:3 ratio)
                TableGrid grid = new TableGrid(
                    new GridColumn { Width = "1247" }, // 1 part for Province
                    new GridColumn { Width = "1247" }, // 1 part for New Column (e.g., Date)
                    new GridColumn { Width = "3741" }, // 3 parts for Text
                    new GridColumn { Width = "3741" } // 3 parts for Picture
                );
                resultTable.Append(grid);

                // Header row with Persian headers
                TableRow headerRow = new TableRow();
                headerRow.Append(
                    new TableCell(new Paragraph(new ParagraphProperties(new BiDi()),
                        new Run(new Text("لینک خبر")))), // Province
                    new TableCell(new Paragraph(new ParagraphProperties(new BiDi()),
                        new Run(new Text("استان")))), // Province
                    new TableCell(new Paragraph(new ParagraphProperties(new BiDi()),
                        new Run(new Text("متن")))), // Text
                    new TableCell(new Paragraph(new ParagraphProperties(new BiDi()),
                        new Run(new Text("عکس")))) // Picture
                );
                resultTable.Append(headerRow);

                // Data rows
                foreach (var result in _results.Select((value, i) => new { i, Value = value }))
                {
                    TableRow row = new TableRow();

                    string relId = mainPart.AddHyperlinkRelationship(new Uri(result.Value.Link), true).Id;
                    Hyperlink hyperlink = new Hyperlink(new Run(new Text("لینک"))) { Id = relId };
                    row.Append(
                        new TableCell(new Paragraph(new ParagraphProperties(new BiDi()), hyperlink))
                    );

                    row.Append(
                        new TableCell(new Paragraph(new ParagraphProperties(new BiDi()),
                            new Run(new Text(result.Value.Province)))), // RTL text
                        new TableCell(new Paragraph(new ParagraphProperties(new BiDi()),
                            new Run(new Text(result.Value.Text)))) // RTL text
                    );

                    // Download and add image
                    if (!string.IsNullOrEmpty(result.Value.PictureUrl))
                    {
                        try
                        {
                            byte[] imageBytes = await FetchImageBytesWithRetryAsync(result.Value.PictureUrl);
                            using (MemoryStream ms = new MemoryStream(imageBytes))
                            {
                                using (Image image = Image.FromStream(ms))
                                {
                                    string tempImagePath =
                                        Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.png");
                                    image.Save(tempImagePath, ImageFormat.Png);

                                    ImagePart imagePart = mainPart.AddImagePart(ImagePartType.Png);
                                    using (FileStream fs = new FileStream(tempImagePath, FileMode.Open))
                                    {
                                        imagePart.FeedData(fs);
                                    }

                                    File.Delete(tempImagePath);

                                    Drawing drawing = CreateImageDrawing(mainPart.GetIdOfPart(imagePart),
                                        image.Width, image.Height);
                                    TableCell imageCell = new TableCell(new Paragraph(new Run(drawing)));
                                    row.Append(imageCell);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            relId = mainPart.AddHyperlinkRelationship(new Uri(result.Value.Link), true).Id;
                            hyperlink = new Hyperlink(new Run(new Text("لینک عکس"))) { Id = relId };
                            row.Append(
                                new TableCell(new Paragraph(new ParagraphProperties(new BiDi()), hyperlink))
                            );
                        }
                    }
                    else
                    {
                        row.Append(new TableCell(new Paragraph(new ParagraphProperties(new BiDi()),
                            new Run(new Text("بدون عکس"))))); // "No image" in Persian
                    }

                    resultTable.Append(row);

                    var percent = Math.Floor(((decimal)(result.i + 1) / _results.Count) * 10000) / 100;
                    yield return percent;
                }

                body.Append(resultTable);

                // Add section properties for RTL at the document level
                SectionProperties sectionProps = new SectionProperties(
                    new BiDi { Val = true } // Set document to RTL
                );
                body.Append(sectionProps);

                mainPart.Document.Append(body);
            }
        }

        private async Task<byte[]> FetchImageBytesWithRetryAsync(string url)
        {
            bool firstTime = true;
            while (true)
            {
                try
                {
                    return await _client.GetByteArrayAsync(url);
                }
                catch (Exception ex)
                {
                    if (ex is TimeoutException ||
                        (ex is HttpRequestException &&
                         (ex.InnerException is System.Net.Sockets.SocketException or TimeoutException or IOException ||
                          ex.Message.Contains("timeout", StringComparison.InvariantCultureIgnoreCase))) ||
                        (ex is TaskCanceledException &&
                         (ex.InnerException is System.Net.Sockets.SocketException or TimeoutException or IOException ||
                          ex.Message.Contains("timeout", StringComparison.InvariantCultureIgnoreCase))))
                    {
                        var result = firstTime
                            ? MessageBox.Show("مهتاب جان فک کنم نتت قطعه! میخوای دوباره تلاش کنم؟",
                                "اتصال ناموفق", MessageBoxButtons.YesNo, MessageBoxIcon.Error,
                                MessageBoxDefaultButton.Button1)
                            : MessageBox.Show("هنوزم قطعه... دوباره تلاش کنم؟",
                                "اتصال ناموفق", MessageBoxButtons.YesNo, MessageBoxIcon.Error,
                                MessageBoxDefaultButton.Button1);
                        firstTime = false;
                        if (result != DialogResult.Yes)
                        {
                            _startWindows.Show();
                            await _cancellationToken.CancelAsync();
                            this.Close();
                        }
                    }
                    else
                    {
                        throw;
                    }
                }
            }
        }

        private Drawing CreateImageDrawing(string relationshipId, int width, int height)
        {
            // Target column width in twips (4275 twips = 3 parts of 7, roughly 3 inches)
            const long targetColumnWidthEmu = 4275 * 9525 / 20; // Convert twips to EMUs (1 twip = 9525/20 EMUs)

            // Scale image to fit column width while maintaining aspect ratio
            long emuWidth = targetColumnWidthEmu;
            long emuHeight = (long)(height * (double)emuWidth / width); // Maintain aspect ratio

            return new Drawing(
                new DocumentFormat.OpenXml.Drawing.Wordprocessing.Inline(
                    new DocumentFormat.OpenXml.Drawing.Wordprocessing.Extent { Cx = emuWidth, Cy = emuHeight },
                    new DocumentFormat.OpenXml.Drawing.Wordprocessing.EffectExtent
                    { LeftEdge = 0L, TopEdge = 0L, RightEdge = 0L, BottomEdge = 0L },
                    new DocumentFormat.OpenXml.Drawing.Wordprocessing.DocProperties { Id = 1U, Name = "Picture" },
                    new DocumentFormat.OpenXml.Drawing.Wordprocessing.NonVisualGraphicFrameDrawingProperties(
                        new DocumentFormat.OpenXml.Drawing.GraphicFrameLocks { NoChangeAspect = true }
                    ),
                    new DocumentFormat.OpenXml.Drawing.Graphic(
                        new DocumentFormat.OpenXml.Drawing.GraphicData(
                                new DocumentFormat.OpenXml.Drawing.Pictures.Picture(
                                    new DocumentFormat.OpenXml.Drawing.Pictures.NonVisualPictureProperties(
                                        new DocumentFormat.OpenXml.Drawing.Pictures.NonVisualDrawingProperties
                                        { Id = 0U, Name = "Image" },
                                        new DocumentFormat.OpenXml.Drawing.Pictures.NonVisualPictureDrawingProperties()
                                    ),
                                    new DocumentFormat.OpenXml.Drawing.Pictures.BlipFill(
                                        new DocumentFormat.OpenXml.Drawing.Blip { Embed = relationshipId },
                                        new DocumentFormat.OpenXml.Drawing.Stretch(
                                            new DocumentFormat.OpenXml.Drawing.FillRectangle())
                                    ),
                                    new DocumentFormat.OpenXml.Drawing.Pictures.ShapeProperties(
                                        new DocumentFormat.OpenXml.Drawing.Transform2D(
                                            new DocumentFormat.OpenXml.Drawing.Offset { X = 0L, Y = 0L },
                                            new DocumentFormat.OpenXml.Drawing.Extents { Cx = emuWidth, Cy = emuHeight }
                                        ),
                                        new DocumentFormat.OpenXml.Drawing.PresetGeometry(
                                                new DocumentFormat.OpenXml.Drawing.AdjustValueList())
                                        { Preset = DocumentFormat.OpenXml.Drawing.ShapeTypeValues.Rectangle }
                                    )
                                )
                            )
                        { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" }
                    )
                )
                {
                    DistanceFromTop = 0U,
                    DistanceFromBottom = 0U,
                    DistanceFromLeft = 0U,
                    DistanceFromRight = 0U
                }
            );
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("آیا از لغو عملیات اطمینان دارید؟", "لغو عملیات", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Asterisk) == DialogResult.Yes)
            {
                _startWindows.Show();
                await _cancellationToken.CancelAsync();
                this.Close();
            }
        }

    }
}