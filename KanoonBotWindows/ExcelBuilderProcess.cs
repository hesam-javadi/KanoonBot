using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Text.RegularExpressions;

namespace KanoonBotWindows
{
    public partial class ExcelBuilderProcess : Form
    {
        private MainMenu _mainMenu;
        private string _bookBorrowThisYearPath;
        private string _bookBorrowLastYearPath;
        private string _memberThisYearPath;
        private string _memberLastYearPath;

        public ExcelBuilderProcess(
            string bookBorrowThisYearPath,
            string bookBorrowLastYearPath,
            string memberThisYearPath,
            string memberLastYearPath,
            MainMenu mainMenu)
        {
            InitializeComponent();
            _mainMenu = mainMenu;
            _bookBorrowThisYearPath = bookBorrowThisYearPath;
            _bookBorrowLastYearPath = bookBorrowLastYearPath;
            _memberThisYearPath = memberThisYearPath;
            _memberLastYearPath = memberLastYearPath;
        }

        private async void ExcelBuilderProcess_Load(object sender, EventArgs e)
        {
            try
            {
                await foreach (decimal progress in ProcessExcelFilesAsync())
                {
                    ProgressBar.Value = (int)Math.Floor(progress) > 100 ? 100 : (int)Math.Floor(progress);
                    ProgressLabel.Text = progress.ToString(new CultureInfo("fa")) + "%";
                }

                var result = MessageBox.Show("مهتاب جان تو تونستی :) فایل اکسلت آمادست!. بازم باهام کار داری؟",
                    "عملیات موفق", MessageBoxButtons.YesNo);

                this.Close();

                if (result == DialogResult.Yes)
                    _mainMenu.Show();
                else
                    _mainMenu.Close();
            }
            catch (ExcelFileInUseException)
            {
                DialogResult result;
                do
                {
                    result = MessageBox.Show(
                        "مهتاب جان فایل اکسل در حال استفاده است! لطفا همه فایل‌های اکسل رو ببند و بعد روی دکمه \"تلاش مجدد\" کلیک کن.",
                        "فایل در حال استفاده است",
                        MessageBoxButtons.RetryCancel,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.Retry)
                    {
                        ExcelBuilderProcess_Load(sender, e);
                        return;
                    }
                } while (result == DialogResult.Retry);

                _mainMenu.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                var message = ex.GetBaseException().Message ?? ex.Message;
                MessageBox.Show($"مهتاب جان متأسفانه یه مشکلی پیش اومد: {message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var type = ex.GetType();
                var type2 = ex.GetType().Name;
                _mainMenu.Show();
                this.Close();
            }
        }

        private async IAsyncEnumerable<decimal> ProcessExcelFilesAsync()
        {
            yield return 10;

            // Read all Excel files
            var bookBorrowThisYear = await ReadExcelFileAsync(_bookBorrowThisYearPath, "bookBorrow");
            yield return 30;

            var bookBorrowLastYear = await ReadExcelFileAsync(_bookBorrowLastYearPath, "bookBorrow");
            yield return 50;

            var memberThisYear = await ReadExcelFileAsync(_memberThisYearPath, "member");
            yield return 70;

            var memberLastYear = await ReadExcelFileAsync(_memberLastYearPath, "member");
            yield return 80;

            // Merge and create output
            await CreateOutputExcelFileAsync(bookBorrowThisYear, bookBorrowLastYear, memberThisYear, memberLastYear);
            yield return 100;
        }

        private async Task<Dictionary<(string Province, string Center), decimal>> ReadExcelFileAsync(string filePath, string fileType)
        {
            return await Task.Run(() =>
            {
                var data = new Dictionary<(string Province, string Center), decimal>();
                
                try
                {
                    using (SpreadsheetDocument document = SpreadsheetDocument.Open(filePath, false))
                    {
                        WorkbookPart workbookPart = document.WorkbookPart ?? throw new Exception("فایل اکسل معتبر نیست.");
                        WorksheetPart worksheetPart = workbookPart.WorksheetParts.First();
                        SheetData sheetData = worksheetPart.Worksheet.Elements<SheetData>().First();
                        SharedStringTablePart? stringTable = workbookPart.SharedStringTablePart;

                        int rowIndex = 0;
                        string provinceColRef = "";
                        string centerColRef = "";
                        string valueColRef = "";

                        foreach (Row row in sheetData.Elements<Row>())
                        {
                            rowIndex++;
                            
                            // Skip first row
                            if (rowIndex == 1)
                                continue;

                            // Second row: headers
                            if (rowIndex == 2)
                            {
                                foreach (Cell cell in row.Elements<Cell>())
                                {
                                    string cellValue = GetCellValue(cell, stringTable);
                                    string cellRef = GetColumnReference(cell.CellReference?.Value ?? "");
                                    
                                    if (fileType == "bookBorrow")
                                    {
                                        if ((cellValue.Contains("نام استان") || cellValue.Contains("استان")) && string.IsNullOrEmpty(provinceColRef))
                                            provinceColRef = cellRef;
                                        else if ((cellValue.Contains("نام مرکز") || cellValue.Contains("مرکز")) && string.IsNullOrEmpty(centerColRef))
                                            centerColRef = cellRef;
                                        else if ((cellValue.Contains("تعداد کل امانت") || cellValue.Contains("امانت")) && string.IsNullOrEmpty(valueColRef))
                                            valueColRef = cellRef;
                                    }
                                    else // member
                                    {
                                        if ((cellValue.Contains("نام استان") || cellValue.Contains("استان")) && string.IsNullOrEmpty(provinceColRef))
                                            provinceColRef = cellRef;
                                        else if ((cellValue.Contains("نام مرکز") || cellValue.Contains("مرکز")) && string.IsNullOrEmpty(centerColRef))
                                            centerColRef = cellRef;
                                        else if ((cellValue.Contains("تعداد کل اعضاء") || cellValue.Contains("اعضاء") || cellValue.Contains("اعضا")) && string.IsNullOrEmpty(valueColRef))
                                            valueColRef = cellRef;
                                    }
                                }

                                if (string.IsNullOrEmpty(provinceColRef) || string.IsNullOrEmpty(centerColRef) || string.IsNullOrEmpty(valueColRef))
                                {
                                    string requiredColumn = fileType == "bookBorrow" ? "تعداد کل امانت" : "تعداد کل اعضاء";
                                    throw new Exception($"فایل {Path.GetFileName(filePath)} ساختار درستی نداره. لطفا مطمئن شو که ستون‌های 'نام استان'، 'نام مرکز' و '{requiredColumn}' وجود دارن.");
                                }
                                continue;
                            }

                            // Data rows - create dictionary of cells by column reference
                            var cellDict = new Dictionary<string, string>();
                            foreach (Cell cell in row.Elements<Cell>())
                            {
                                string colRef = GetColumnReference(cell.CellReference?.Value ?? "");
                                if (!string.IsNullOrEmpty(colRef))
                                {
                                    cellDict[colRef] = GetCellValue(cell, stringTable);
                                }
                            }

                            if (!cellDict.ContainsKey(provinceColRef) || !cellDict.ContainsKey(centerColRef) || !cellDict.ContainsKey(valueColRef))
                                continue;

                            string province = cellDict[provinceColRef].Trim();
                            string center = cellDict[centerColRef].Trim();
                            string valueStr = cellDict[valueColRef].Trim();

                            if (string.IsNullOrWhiteSpace(province) || string.IsNullOrWhiteSpace(center))
                                continue;

                            // Convert value to decimal (handle Persian numbers)
                            decimal value = 0;
                            if (decimal.TryParse(valueStr, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                            {
                                data[(province, center)] = value;
                            }
                            else
                            {
                                // Try converting Persian numbers
                                string englishValue = valueStr.ToEnglishNumbers();
                                if (decimal.TryParse(englishValue, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                                {
                                    data[(province, center)] = value;
                                }
                            }
                        }
                    }
                }
                catch (IOException ioEx)
                {
                    // File locked by another process (e.g. open in Excel) – handle at throw site by type
                    throw new ExcelFileInUseException(null, ioEx);
                }

                return data;
            });
        }

        private string GetColumnReference(string cellReference)
        {
            // Extract column reference from cell reference (e.g., "A1" -> "A", "B2" -> "B")
            if (string.IsNullOrEmpty(cellReference))
                return "";
            
            int firstDigitIndex = -1;
            for (int i = 0; i < cellReference.Length; i++)
            {
                if (char.IsDigit(cellReference[i]))
                {
                    firstDigitIndex = i;
                    break;
                }
            }
            
            return firstDigitIndex > 0 ? cellReference.Substring(0, firstDigitIndex) : "";
        }

        private string GetCellValue(Cell cell, SharedStringTablePart? stringTable)
        {
            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                if (stringTable != null && int.TryParse(cell.InnerText, out int index))
                {
                    return stringTable.SharedStringTable.ElementAt(index).InnerText;
                }
            }
            return cell.CellValue?.Text ?? "";
        }

        private async Task CreateOutputExcelFileAsync(
            Dictionary<(string Province, string Center), decimal> bookBorrowThisYear,
            Dictionary<(string Province, string Center), decimal> bookBorrowLastYear,
            Dictionary<(string Province, string Center), decimal> memberThisYear,
            Dictionary<(string Province, string Center), decimal> memberLastYear)
        {
            await Task.Run(() =>
            {
                if (!Directory.Exists("نتایج"))
                {
                    Directory.CreateDirectory("نتایج");
                }

                string outputPath = $"نتایج/مقایسه_اکسل_{DateTime.Now:yy-MM-dd-HH-mm}.xlsx";

                try
                {
                    using (SpreadsheetDocument document = SpreadsheetDocument.Create(outputPath, SpreadsheetDocumentType.Workbook))
                    {
                        WorkbookPart workbookPart = document.AddWorkbookPart();
                        workbookPart.Workbook = new Workbook();

                        // Create SharedStringTable for text values
                        SharedStringTablePart sharedStringPart = workbookPart.AddNewPart<SharedStringTablePart>();
                        SharedStringTable sharedStringTable = new SharedStringTable();
                        sharedStringPart.SharedStringTable = sharedStringTable;

                        // Create stylesheet
                        WorkbookStylesPart stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
                        stylesPart.Stylesheet = CreateStylesheet();
                        stylesPart.Stylesheet.Save();

                        WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                        worksheetPart.Worksheet = new Worksheet();

                        Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
                        Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "مقایسه" };
                        sheets.Append(sheet);

                        // Set RTL for the sheet - must come before SheetData
                        SheetViews sheetViews = new SheetViews();
                        SheetView sheetView = new SheetView() { WorkbookViewId = 0U, RightToLeft = true };
                        sheetViews.Append(sheetView);
                        worksheetPart.Worksheet.Append(sheetViews);

                        // Column widths (all 8.5 units)
                        Columns columns = new Columns();
                        columns.Append(new Column() { Min = 1U, Max = 1U, Width = 8.5D, CustomWidth = true });  // نام مرکز
                        columns.Append(new Column() { Min = 2U, Max = 2U, Width = 8.5D, CustomWidth = true });  // تعداد کل امانت امسال
                        columns.Append(new Column() { Min = 3U, Max = 3U, Width = 8.5D, CustomWidth = true });  // تعداد کل امانت پارسال
                        columns.Append(new Column() { Min = 4U, Max = 4U, Width = 14D, CustomWidth = true });  // درصد پیشرفت امانت
                        columns.Append(new Column() { Min = 5U, Max = 5U, Width = 8.5D, CustomWidth = true });  // تعداد کل اعضاء امسال
                        columns.Append(new Column() { Min = 6U, Max = 6U, Width = 8.5D, CustomWidth = true });  // تعداد کل اعضاء پارسال
                        columns.Append(new Column() { Min = 7U, Max = 7U, Width = 14D, CustomWidth = true });  // درصد پیشرفت تعداد اعضا
                        worksheetPart.Worksheet.Append(columns);

                        // Create SheetData
                        SheetData sheetData = new SheetData();
                        worksheetPart.Worksheet.Append(sheetData);

                        // Create header row with height 30 units (نام استان omitted from output; still used for row matching)
                        Row headerRow = new Row() { RowIndex = 1U, Height = 30D, CustomHeight = true };
                        headerRow.Append(
                            CreateCellWithSharedString("نام مرکز", sharedStringTable, 1U, "A1"),
                            CreateCellWithSharedString("تعداد کل امانت امسال", sharedStringTable, 1U, "B1"),
                            CreateCellWithSharedString("تعداد کل امانت پارسال", sharedStringTable, 1U, "C1"),
                            CreateCellWithSharedString("درصد پیشرفت امانت", sharedStringTable, 1U, "D1"),
                            CreateCellWithSharedString("تعداد کل اعضاء امسال", sharedStringTable, 1U, "E1"),
                            CreateCellWithSharedString("تعداد کل اعضاء پارسال", sharedStringTable, 1U, "F1"),
                            CreateCellWithSharedString("درصد پیشرفت تعداد اعضا", sharedStringTable, 1U, "G1")
                        );
                        sheetData.Append(headerRow);

                        // Get all unique keys
                        var allKeys = new HashSet<(string Province, string Center)>();
                        allKeys.UnionWith(bookBorrowThisYear.Keys);
                        allKeys.UnionWith(bookBorrowLastYear.Keys);
                        allKeys.UnionWith(memberThisYear.Keys);
                        allKeys.UnionWith(memberLastYear.Keys);

                        // Sort by province then center
                        var sortedKeys = allKeys.OrderBy(k => k.Province).ThenBy(k => k.Center).ToList();

                        // Initialize sums for summary row
                        decimal sumBorrowThisYear = 0;
                        decimal sumBorrowLastYear = 0;
                        decimal sumMemberThisYear = 0;
                        decimal sumMemberLastYear = 0;

                        uint rowIndex = 2; // Start from row 2 (after header)
                        foreach (var key in sortedKeys)
                        {
                            Row dataRow = new Row() { RowIndex = rowIndex, Height = 30D, CustomHeight = true };

                            decimal borrowThisYear = bookBorrowThisYear.GetValueOrDefault(key, 0);
                            decimal borrowLastYear = bookBorrowLastYear.GetValueOrDefault(key, 0);
                            decimal memberThisYearVal = memberThisYear.GetValueOrDefault(key, 0);
                            decimal memberLastYearVal = memberLastYear.GetValueOrDefault(key, 0);

                            // Accumulate sums
                            sumBorrowThisYear += borrowThisYear;
                            sumBorrowLastYear += borrowLastYear;
                            sumMemberThisYear += memberThisYearVal;
                            sumMemberLastYear += memberLastYearVal;

                            // Calculate progress - leave empty if data is incomplete (one value is 0 and the other is > 0)
                            decimal borrowProgress;
                            bool borrowIsEmpty = false;
                            if (borrowLastYear == 0 && borrowThisYear == 0)
                            {
                                borrowProgress = 0;
                                borrowIsEmpty = true;
                            }
                            else if (borrowLastYear == 0 || borrowThisYear == 0)
                            {
                                // Incomplete data - leave empty
                                borrowProgress = 0;
                                borrowIsEmpty = true;
                            }
                            else
                            {
                                borrowProgress = ((borrowThisYear - borrowLastYear) / borrowLastYear) * 100;
                            }

                            decimal memberProgress;
                            bool memberIsEmpty = false;
                            if (memberLastYearVal == 0 && memberThisYearVal == 0)
                            {
                                memberProgress = 0;
                                memberIsEmpty = true;
                            }
                            else if (memberLastYearVal == 0 || memberThisYearVal == 0)
                            {
                                // Incomplete data - leave empty
                                memberProgress = 0;
                                memberIsEmpty = true;
                            }
                            else
                            {
                                memberProgress = ((memberThisYearVal - memberLastYearVal) / memberLastYearVal) * 100;
                            }

                            // Output columns: A=Center, B=BorrowThisYear, C=BorrowLastYear, D=BorrowProgress, E=MemberThisYear, F=MemberLastYear, G=MemberProgress (استان not shown)
                            string rowRef = rowIndex.ToString();
                            dataRow.Append(
                                CreateCellWithSharedString(key.Center, sharedStringTable, 2U, $"A{rowRef}"),
                                CreateCellWithNumber(borrowThisYear, 3U, $"B{rowRef}"),
                                CreateCellWithNumber(borrowLastYear, 3U, $"C{rowRef}"),
                                CreateProgressCell(borrowProgress, borrowIsEmpty, rowIndex, 4), // Column D
                                CreateCellWithNumber(memberThisYearVal, 3U, $"E{rowRef}"),
                                CreateCellWithNumber(memberLastYearVal, 3U, $"F{rowRef}"),
                                CreateProgressCell(memberProgress, memberIsEmpty, rowIndex, 7) // Column G
                            );
                            sheetData.Append(dataRow);
                            rowIndex++;
                        }

                        // Add summary row
                        // Calculate progress - leave empty if data is incomplete (one sum is 0 and the other is > 0)
                        decimal sumBorrowProgress;
                        bool sumBorrowIsEmpty = false;
                        if (sumBorrowLastYear == 0 && sumBorrowThisYear == 0)
                        {
                            sumBorrowProgress = 0;
                            sumBorrowIsEmpty = true;
                        }
                        else if (sumBorrowLastYear == 0 || sumBorrowThisYear == 0)
                        {
                            // Incomplete data - leave empty
                            sumBorrowProgress = 0;
                            sumBorrowIsEmpty = true;
                        }
                        else
                        {
                            sumBorrowProgress = ((sumBorrowThisYear - sumBorrowLastYear) / sumBorrowLastYear) * 100;
                        }

                        decimal sumMemberProgress;
                        bool sumMemberIsEmpty = false;
                        if (sumMemberLastYear == 0 && sumMemberThisYear == 0)
                        {
                            sumMemberProgress = 0;
                            sumMemberIsEmpty = true;
                        }
                        else if (sumMemberLastYear == 0 || sumMemberThisYear == 0)
                        {
                            // Incomplete data - leave empty
                            sumMemberProgress = 0;
                            sumMemberIsEmpty = true;
                        }
                        else
                        {
                            sumMemberProgress = ((sumMemberThisYear - sumMemberLastYear) / sumMemberLastYear) * 100;
                        }

                        Row summaryRow = new Row() { RowIndex = rowIndex, Height = 30D, CustomHeight = true };
                        string summaryRowRef = rowIndex.ToString();
                        summaryRow.Append(
                            CreateCellWithSharedString("مجموع", sharedStringTable, 6U, $"A{summaryRowRef}"), // Light blue text (style 6)
                            CreateCellWithNumber(sumBorrowThisYear, 7U, $"B{summaryRowRef}"), // Light blue number (style 7)
                            CreateCellWithNumber(sumBorrowLastYear, 7U, $"C{summaryRowRef}"), // Light blue number (style 7)
                            CreateProgressCell(sumBorrowProgress, sumBorrowIsEmpty, rowIndex, 4), // Column D - green/red based on progress
                            CreateCellWithNumber(sumMemberThisYear, 7U, $"E{summaryRowRef}"), // Light blue number (style 7)
                            CreateCellWithNumber(sumMemberLastYear, 7U, $"F{summaryRowRef}"), // Light blue number (style 7)
                            CreateProgressCell(sumMemberProgress, sumMemberIsEmpty, rowIndex, 7) // Column G - green/red based on progress
                        );
                        sheetData.Append(summaryRow);

                        workbookPart.Workbook.Save();
                    }
                }
                catch (IOException ioEx)
                {
                    // File locked by another process (e.g. open in Excel) – handle at throw site by type
                    throw new ExcelFileInUseException(null, ioEx);
                }
            });
        }

        private Cell CreateCellWithSharedString(string text, SharedStringTable sharedStringTable, uint styleIndex = 0, string cellReference = "")
        {
            int index = InsertSharedStringItem(text, sharedStringTable);
            var cell = new Cell()
            {
                CellValue = new CellValue(index.ToString()),
                DataType = new EnumValue<CellValues>(CellValues.SharedString),
                StyleIndex = styleIndex
            };
            if (!string.IsNullOrEmpty(cellReference))
            {
                cell.CellReference = cellReference;
            }
            return cell;
        }

        private Cell CreateCellWithNumber(decimal number, uint styleIndex, string cellReference = "")
        {
            var cell = new Cell()
            {
                StyleIndex = styleIndex
            };
            if (!string.IsNullOrEmpty(cellReference))
            {
                cell.CellReference = cellReference;
            }
            if (number == 0)
            {
                cell.CellValue = new CellValue("");
            }
            else
            {
                cell.CellValue = new CellValue(number.ToString(CultureInfo.InvariantCulture));
                cell.DataType = new EnumValue<CellValues>(CellValues.Number);
            }
            return cell;
        }

        private Cell CreateProgressCell(decimal progress, bool isEmpty, uint rowIndex, int columnIndex)
        {
            // Convert column index to Excel column letter (columnIndex is 1-based: 1=A, 2=B, etc.)
            string columnLetter = GetColumnLetter(columnIndex);
            string cellReference = $"{columnLetter}{rowIndex}";

            if (isEmpty)
            {
                return new Cell()
                {
                    CellReference = cellReference,
                    CellValue = new CellValue(""),
                    StyleIndex = 2U // Text style
                };
            }

            // Style 4 = Green (positive), Style 5 = Red (negative)
            uint styleIndex = progress >= 0 ? 4U : 5U;

            // Store as number (progress / 100) so Excel can format it as percentage
            // The custom format (0.0%) will display it with one decimal place
            decimal progressAsDecimal = progress / 100m;

            return new Cell()
            {
                CellReference = cellReference,
                CellValue = new CellValue(progressAsDecimal.ToString(CultureInfo.InvariantCulture)),
                DataType = new EnumValue<CellValues>(CellValues.Number),
                StyleIndex = styleIndex
            };
        }

        private string GetColumnLetter(int columnIndex)
        {
            // Convert 1-based column index to Excel column letter (1=A, 2=B, etc.)
            string columnLetter = "";
            columnIndex--; // Convert to 0-based
            while (columnIndex >= 0)
            {
                columnLetter = (char)('A' + (columnIndex % 26)) + columnLetter;
                columnIndex = columnIndex / 26 - 1;
            }
            return columnLetter;
        }

        private Stylesheet CreateStylesheet()
        {
            Stylesheet stylesheet = new Stylesheet();

            // Number formats - MUST come before Fonts
            // Custom percentage format with 1 decimal place
            NumberingFormats numberingFormats = new NumberingFormats();
            NumberingFormat customPercentFormat = new NumberingFormat()
            {
                NumberFormatId = 164U,
                FormatCode = "0.0%"
            };
            numberingFormats.Append(customPercentFormat);
            numberingFormats.Count = 1U;

            // Fonts
            Fonts fonts = new Fonts();
            // Default font - Calibri
            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font(
                new FontName() { Val = "Calibri" }
            ));
            // Header font - Calibri, white color
            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font(
                new FontName() { Val = "Calibri" },
                new DocumentFormat.OpenXml.Spreadsheet.Color() { Rgb = "FFFFFFFF" } // White
            ));
            fonts.Count = 2U;

            // Fills
            Fills fills = new Fills();
            fills.Append(new Fill(new PatternFill() { PatternType = PatternValues.None })); // Default fill
            fills.Append(new Fill(new PatternFill() { PatternType = PatternValues.None })); // Default fill
            fills.Append(new Fill(new PatternFill() 
            { 
                PatternType = PatternValues.Solid,
                ForegroundColor = new ForegroundColor() { Rgb = "FFFF6347" }, // #FF6347
                BackgroundColor = new BackgroundColor() { Indexed = 64U }
            })); // Header fill (index 2)
            fills.Append(new Fill(new PatternFill()
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new ForegroundColor() { Rgb = "FF90EE90" }, // Light green
                BackgroundColor = new BackgroundColor() { Indexed = 64U }
            })); // Green fill (index 3)
            fills.Append(new Fill(new PatternFill()
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new ForegroundColor() { Rgb = "FFFFB6C1" }, // Light pink/red
                BackgroundColor = new BackgroundColor() { Indexed = 64U }
            })); // Red fill (index 4)
            fills.Append(new Fill(new PatternFill()
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new ForegroundColor() { Rgb = "FFADD8E6" }, // Light blue
                BackgroundColor = new BackgroundColor() { Indexed = 64U }
            })); // Light blue fill (index 5)
            fills.Count = 6U;

            // Borders - black borders for all cells
            Borders borders = new Borders();
            // Default border with black borders on all sides (thin = 1px)
            borders.Append(new Border(
                new LeftBorder(new DocumentFormat.OpenXml.Spreadsheet.Color() { Rgb = "FF000000" }) { Style = BorderStyleValues.Thin },
                new RightBorder(new DocumentFormat.OpenXml.Spreadsheet.Color() { Rgb = "FF000000" }) { Style = BorderStyleValues.Thin },
                new TopBorder(new DocumentFormat.OpenXml.Spreadsheet.Color() { Rgb = "FF000000" }) { Style = BorderStyleValues.Thin },
                new BottomBorder(new DocumentFormat.OpenXml.Spreadsheet.Color() { Rgb = "FF000000" }) { Style = BorderStyleValues.Thin },
                new DiagonalBorder()
            ));
            borders.Count = 1U;

            // Cell format (alignment)
            CellFormats cellFormats = new CellFormats();
            
            // Default format with wrap text
            cellFormats.Append(new CellFormat()
            {
                FontId = 0U,
                FillId = 0U,
                BorderId = 0U,
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true }
            });
            
            // Header format: centered, background color #FF6347, white font, border, wrap text
            cellFormats.Append(new CellFormat()
            {
                FontId = 1U, // Header font (white)
                FillId = 2U,
                BorderId = 0U,
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true }
            });
            
            // Text centered format with border, wrap text
            cellFormats.Append(new CellFormat()
            {
                FontId = 0U,
                FillId = 0U,
                BorderId = 0U,
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true }
            });
            
            // Number centered format with border, wrap text
            cellFormats.Append(new CellFormat()
            {
                FontId = 0U,
                FillId = 0U,
                BorderId = 0U,
                NumberFormatId = 1U, // General number format
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true }
            });
            
            // Progress positive (green) format with border, wrap text
            cellFormats.Append(new CellFormat()
            {
                FontId = 0U,
                FillId = 3U, // Green fill
                BorderId = 0U,
                NumberFormatId = 164U, // Custom percentage format (0.0%) - 1 decimal place
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true }
            });
            
            // Progress negative (red) format with border, wrap text
            cellFormats.Append(new CellFormat()
            {
                FontId = 0U,
                FillId = 4U, // Red fill
                BorderId = 0U,
                NumberFormatId = 164U, // Custom percentage format (0.0%) - 1 decimal place
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true }
            });
            
            // Light blue text format with border, wrap text
            cellFormats.Append(new CellFormat()
            {
                FontId = 0U,
                FillId = 5U, // Light blue fill
                BorderId = 0U,
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true }
            });
            
            // Light blue number format with border, wrap text
            cellFormats.Append(new CellFormat()
            {
                FontId = 0U,
                FillId = 5U, // Light blue fill
                BorderId = 0U,
                NumberFormatId = 1U, // General number format
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true }
            });
            
            cellFormats.Count = 8U;

            // Append in correct order: NumberingFormats → Fonts → Fills → Borders → CellFormats
            stylesheet.Append(numberingFormats);
            stylesheet.Append(fonts);
            stylesheet.Append(fills);
            stylesheet.Append(borders);
            stylesheet.Append(cellFormats);

            return stylesheet;
        }

        private int InsertSharedStringItem(string text, SharedStringTable sharedStringTable)
        {
            int i = 0;
            foreach (SharedStringItem item in sharedStringTable.Elements<SharedStringItem>())
            {
                string itemText = item.Text?.Text ?? item.InnerText ?? "";
                if (itemText == text)
                {
                    return i;
                }
                i++;
            }
            SharedStringItem newItem = new SharedStringItem(new DocumentFormat.OpenXml.Spreadsheet.Text(text));
            sharedStringTable.AppendChild(newItem);
            return i;
        }

        private async void CancelButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("آیا از لغو عملیات اطمینان دارید؟", "لغو عملیات", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Asterisk) == DialogResult.Yes)
            {
                _mainMenu.Show();
                this.Close();
            }
        }
    }
}
