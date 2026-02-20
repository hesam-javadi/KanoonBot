using System.Drawing;
using System.Drawing.Imaging;
using System.Web;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using HtmlAgilityPack;

namespace KanoonBot;

class Program
{
    static readonly HttpClient client = new HttpClient();
    static List<Result> results = new List<Result>();

    static async Task Main(string[] args)
    {
        // Set console output and input encoding to UTF-8 for Persian support
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        // Persian prompt "متن را وارد کنید" (Enter the text)
        Console.WriteLine("Enter the text:");

        // Step 1: Get search text and URL encode it
        string searchText = HttpUtility.UrlEncode(Console.ReadLine());

        // Step 2: Scrape data in an infinite loop
        int i = 1;
        while (true)
        {
            string url = $"https://kanoonnews.ir/page/search.xhtml?q={searchText}&a=0&alltp=true&allpl=true&pi={i}&allsr=true&pageSize=50&allty=true";
            string htmlContent = await FetchHtmlWithRetryAsync(url, "mainUrl.log");
            if (htmlContent == null) break; // Stop if main URL fails

            HtmlDocument htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(htmlContent);

            // Step 2.2: Extract links
            var linkNodes = htmlDoc.DocumentNode.SelectNodes("//*[@id=\"search\"]/section[2]/div/ul/li/div/h3/a");
            if (linkNodes == null || linkNodes.Count == 0) break; // Step 2.4: Break if no links

            List<string> links = new List<string>();
            foreach (var node in linkNodes)
            {
                string href = node.GetAttributeValue("href", "");
                if (!href.StartsWith("https://kanoonnews.ir/photo")) // Step 2.3: Exclude photo links
                    links.Add(href);
            }

            // Step 2.5: Process each link
            foreach (var link in links)
            {
                await ProcessLinkAsync(link);
            }

            i++; // Increment page counter
        }

        // Step 3 & 4: Create Word document
        CreateWordDocument();
    }

    static async Task<string> FetchHtmlWithRetryAsync(string url, string logFile)
    {
        for (int attempt = 1; attempt <= 3; attempt++)
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException ex) when (ex.InnerException is System.Net.Sockets.SocketException || ex.Message.Contains("timeout"))
            {
                if (attempt == 3)
                {
                    Console.WriteLine("Network error after 3 attempts. Stopping process.");
                    return null;
                }
                await Task.Delay(5000); // 5-second delay
            }
            catch (Exception ex)
            {
                File.AppendAllText(logFile, $"{DateTime.Now}: {url} - {ex.Message}\n");
                Console.WriteLine($"Error fetching {url}. Logged and stopping.");
                return null;
            }
        }
        return null;
    }

    static async Task ProcessLinkAsync(string link)
    {
        string htmlContent = await FetchHtmlWithRetryAsync(link, "NotProcessedURLs.log");
        if (htmlContent == null)
        {
            File.AppendAllText("NotProcessedURLs.log", $"{link}\n");
            File.AppendAllText("NotProcessedURLErrors.log", $"{link} - Network error\n");
            return;
        }

        HtmlDocument htmlDoc = new HtmlDocument();
        htmlDoc.LoadHtml(htmlContent);

        try
        {
            string province = htmlDoc.DocumentNode.SelectSingleNode("//*[@id=\"item\"]/div[2]/div[2]/div[1]/ol/li[2]/a")?.InnerText.Trim() ?? "N/A";
            string text = htmlDoc.DocumentNode.SelectSingleNode("//*[@id=\"item\"]/p")?.InnerText.Trim() ?? "N/A";
            string pictureUrl = htmlDoc.DocumentNode.SelectSingleNode("//*[@id=\"item\"]/figure/a/img")?.GetAttributeValue("src", "") ?? "";

            results.Add(new Result { Province = province, Text = text, PictureUrl = pictureUrl });
        }
        catch (Exception ex)
        {
            File.AppendAllText("NotProcessedURLs.log", $"{link}\n");
            File.AppendAllText("NotProcessedURLErrors.log", $"{link} - XPath error: {ex.Message}\n");
        }
    }

    static void CreateWordDocument()
    {
        try
        {
            using (WordprocessingDocument doc = WordprocessingDocument.Create("report.docx", WordprocessingDocumentType.Document))
            {
                MainDocumentPart mainPart = doc.AddMainDocumentPart();
                mainPart.Document = new Document();
                Body body = new Body();
                Table table = new Table();

                // Define table properties (borders and width)
                TableProperties tblProps = new TableProperties(
                    new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct }, // 100% width
                    new TableBorders(
                        new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                        new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                        new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                        new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                        new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                        new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 }
                    )
                );
                table.Append(tblProps);

                // Define column widths (1:3:3 ratio)
                TableGrid grid = new TableGrid(
                    new GridColumn { Width = "1425" }, // 1 part for Province
                    new GridColumn { Width = "4275" }, // 3 parts for Text
                    new GridColumn { Width = "4275" }  // 3 parts for Picture
                );
                table.Append(grid);

                // Header row with Persian headers
                TableRow headerRow = new TableRow();
                headerRow.Append(
                    new TableCell(new Paragraph(new ParagraphProperties(new BiDi()), new Run(new Text("استان")))), // Province
                    new TableCell(new Paragraph(new ParagraphProperties(new BiDi()), new Run(new Text("متن")))),   // Text
                    new TableCell(new Paragraph(new ParagraphProperties(new BiDi()), new Run(new Text("عکس"))))    // Picture
                );
                table.Append(headerRow);

                // Data rows
                foreach (var result in results)
                {
                    TableRow row = new TableRow();
                    row.Append(
                        new TableCell(new Paragraph(new ParagraphProperties(new BiDi()), new Run(new Text(result.Province)))), // RTL text
                        new TableCell(new Paragraph(new ParagraphProperties(new BiDi()), new Run(new Text(result.Text))))     // RTL text
                    );

                    // Download and add image
                    if (!string.IsNullOrEmpty(result.PictureUrl))
                    {
                        try
                        {
                            byte[] imageBytes = client.GetByteArrayAsync(result.PictureUrl).Result;
                            using (MemoryStream ms = new MemoryStream(imageBytes))
                            {
                                using (Image image = Image.FromStream(ms))
                                {
                                    string tempImagePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.png");
                                    image.Save(tempImagePath, ImageFormat.Png);

                                    ImagePart imagePart = mainPart.AddImagePart(ImagePartType.Png);
                                    using (FileStream fs = new FileStream(tempImagePath, FileMode.Open))
                                    {
                                        imagePart.FeedData(fs);
                                    }
                                    File.Delete(tempImagePath);

                                    Drawing drawing = CreateImageDrawing(mainPart.GetIdOfPart(imagePart), image.Width, image.Height);
                                    TableCell imageCell = new TableCell(new Paragraph(new Run(drawing)));
                                    row.Append(imageCell);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            row.Append(new TableCell(new Paragraph(new ParagraphProperties(new BiDi()), new Run(new Text("عکس موجود نیست"))))); // "Image not available" in Persian
                            File.AppendAllText("WordErrors.log", $"{result.PictureUrl} - {ex.Message}\n");
                        }
                    }
                    else
                    {
                        row.Append(new TableCell(new Paragraph(new ParagraphProperties(new BiDi()), new Run(new Text("بدون عکس"))))); // "No image" in Persian
                    }

                    table.Append(row);
                }

                body.Append(table);

                // Add section properties for RTL at the document level
                SectionProperties sectionProps = new SectionProperties(
                    new BiDi { Val = true } // Set document to RTL
                );
                body.Append(sectionProps);

                mainPart.Document.Append(body);
            }
            Console.WriteLine("Word document created successfully.");
        }
        catch (Exception ex)
        {
            File.AppendAllText("WordErrors.log", $"{DateTime.Now}: {ex.Message}\n");
            Console.WriteLine("Error creating Word document. Check WordErrors.log.");
        }
    }

    static Drawing CreateImageDrawing(string relationshipId, int width, int height)
    {
        // Target column width in twips (4275 twips = 3 parts of 7, roughly 3 inches)
        const long targetColumnWidthEmu = 4275 * 9525 / 20; // Convert twips to EMUs (1 twip = 9525/20 EMUs)

        // Scale image to fit column width while maintaining aspect ratio
        long emuWidth = targetColumnWidthEmu;
        long emuHeight = (long)(height * (double)emuWidth / width); // Maintain aspect ratio

        return new Drawing(
            new DocumentFormat.OpenXml.Drawing.Wordprocessing.Inline(
                new DocumentFormat.OpenXml.Drawing.Wordprocessing.Extent { Cx = emuWidth, Cy = emuHeight },
                new DocumentFormat.OpenXml.Drawing.Wordprocessing.EffectExtent { LeftEdge = 0L, TopEdge = 0L, RightEdge = 0L, BottomEdge = 0L },
                new DocumentFormat.OpenXml.Drawing.Wordprocessing.DocProperties { Id = 1U, Name = "Picture" },
                new DocumentFormat.OpenXml.Drawing.Wordprocessing.NonVisualGraphicFrameDrawingProperties(
                    new DocumentFormat.OpenXml.Drawing.GraphicFrameLocks { NoChangeAspect = true }
                ),
                new DocumentFormat.OpenXml.Drawing.Graphic(
                    new DocumentFormat.OpenXml.Drawing.GraphicData(
                        new DocumentFormat.OpenXml.Drawing.Pictures.Picture(
                            new DocumentFormat.OpenXml.Drawing.Pictures.NonVisualPictureProperties(
                                new DocumentFormat.OpenXml.Drawing.Pictures.NonVisualDrawingProperties { Id = 0U, Name = "Image" },
                                new DocumentFormat.OpenXml.Drawing.Pictures.NonVisualPictureDrawingProperties()
                            ),
                            new DocumentFormat.OpenXml.Drawing.Pictures.BlipFill(
                                new DocumentFormat.OpenXml.Drawing.Blip { Embed = relationshipId },
                                new DocumentFormat.OpenXml.Drawing.Stretch(new DocumentFormat.OpenXml.Drawing.FillRectangle())
                            ),
                            new DocumentFormat.OpenXml.Drawing.Pictures.ShapeProperties(
                                new DocumentFormat.OpenXml.Drawing.Transform2D(
                                    new DocumentFormat.OpenXml.Drawing.Offset { X = 0L, Y = 0L },
                                    new DocumentFormat.OpenXml.Drawing.Extents { Cx = emuWidth, Cy = emuHeight }
                                ),
                                new DocumentFormat.OpenXml.Drawing.PresetGeometry(new DocumentFormat.OpenXml.Drawing.AdjustValueList()) { Preset = DocumentFormat.OpenXml.Drawing.ShapeTypeValues.Rectangle }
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
}

public class Result
{
    public string Province { get; set; }
    public string Text { get; set; }
    public string PictureUrl { get; set; }
}