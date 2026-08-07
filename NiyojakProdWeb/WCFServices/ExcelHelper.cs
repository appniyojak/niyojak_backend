using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace NiyojakProdWeb.WCFServices
{
    public class ExcelHelper
    {
        // Row layout convention for BOTH templates:
        //   Row 1  -> marker cell (Sheet1!A1) = "SajjanShakti" or "AnyaPrabhavi"   (identifies the file)
        //   Row 2  -> actual column headers (नाव, पत्ता, ...)
        //   Row 3+ -> data
        private const int MarkerRow = 1;
        private const int HeaderRow = 2;
        private const int DataStartRow = 3;

        /// <summary>
        /// Reads Sheet1!A1 which must contain the literal marker text written into the template
        /// ("SajjanShakti" / "AnyaPrabhavi"). Used to reject a file uploaded against the wrong type.
        /// </summary>
        public static string GetMarkerValue(byte[] fileBytes)
        {
            using (var stream = new MemoryStream(fileBytes))
            using (var package = new ExcelPackage(stream))
            {
                if (package.Workbook.Worksheets.Count == 0)
                {
                    throw new Exception("Uploaded file is not a valid Excel workbook or contains no worksheets.");
                }

                var ws = package.Workbook.Worksheets.First();

                var v = ws.Cells[MarkerRow, 1].Value;

                return v == null ? "" : v.ToString().Trim();
            }
        }

        /// <summary>
        /// Reads every non-blank data row (from DataStartRow to the last used row) into alldata.
        /// No validation is done here - this is step 1: raw load only.
        /// </summary>
        public static List<ShaakhaaVruttaExcelRow> ReadExcelToAllData(byte[] fileBytes, string type)
        {
            var alldata = new List<ShaakhaaVruttaExcelRow>();

            using (var stream = new MemoryStream(fileBytes))
            using (var package = new ExcelPackage(stream))
            {
                if (package.Workbook.Worksheets.Count == 0)
                {
                    throw new Exception("No worksheets found. File size: " + fileBytes.Length + " bytes.");
                }

                var ws = package.Workbook.Worksheets.First();

                if (ws.Dimension == null)
                    return alldata; // empty sheet

                int lastRow = ws.Dimension.End.Row;
                int lastCol = ws.Dimension.End.Column;
                int blank = 0;
                for (int r = DataStartRow; r <= lastRow; r++)
                {
                    if (IsRowBlank(ws, r, lastCol))
                    {
                        if (blank == 6)
                        {
                            return alldata;
                        }
                        blank = blank + 1;
                        continue;
                    }
                    blank = 0;
                    var row = new ShaakhaaVruttaExcelRow { ExcelRowNumber = r };

                    if (type == ShaakhaaVruttaFileType.SajjanShakti)
                    {
                        // नाव, पत्ता, दूरभाष, लिंग, श्रेणी, संस्थेचे नाव, संस्थेत कुठल्या पदावर,
                        // संपर्क स्थिति, विशेष, प्रभाव क्षेत्र, संपर्क सूत्र नाव, संपर्क सूत्रांचे दूरभाष
                        row.Naav = GetCell(ws, r, 1);
                        row.Patta = GetCell(ws, r, 2);
                        row.Doorbhash = GetNumericCell(ws, r, 3);
                        row.Ling = GetCell(ws, r, 4);
                        string data= GetCell(ws, r, 4);
                        if (!string.IsNullOrWhiteSpace(data) && data.Contains("पु"))
                        {
                            row.IsFemale = 0;
                        }
                        row.Shreni = GetCell(ws, r, 5);
                        row.SansthaNaav = GetCell(ws, r, 6);
                        row.SansthaPadavi = GetCell(ws, r, 7);
                        row.SajjanSamparkSthiti = GetCell(ws, r, 8);
                        row.SajjanVishesh = GetCell(ws, r, 9);
                        row.SajjanPrabhavKshetra = GetCell(ws, r, 10);
                        row.SamparkSutraNaav = GetCell(ws, r, 11);
                        row.SamparkSutraDoorbhash = GetCell(ws, r, 12);
                    }
                    else // AnyaPrabhavi
                    {
                        // नाव, पत्ता, दूरभाष, लिंग, श्रेणी / उपश्रेणी, विशेष, प्रभाव क्षेत्र,
                        // अन्य विशेष माहिती, संपर्क स्थिति, संपर्क सूत्र नाव, संपर्क सूत्रांचे दूरभाष
                        row.Naav = GetCell(ws, r, 1);
                        row.Patta = GetCell(ws, r, 2);
                        row.Doorbhash = GetNumericCell(ws, r, 3);
                        row.Ling = GetCell(ws, r, 4);
                        string data = GetCell(ws, r, 4);
                        if (!string.IsNullOrWhiteSpace(data) && data.Contains("पु"))
                        {
                            row.IsFemale = 0;
                        } 
                        row.Shreni = GetCell(ws, r, 5);
                        row.Upshreni = GetCell(ws, r, 6);
                        row.AnyaVishesh = GetCell(ws, r, 7);
                        row.AnyaPrabhavKshetra = GetCell(ws, r, 8);
                        row.AnyaVisheshMahiti = GetCell(ws, r, 9);
                        row.AnyaSamparkSthiti = GetCell(ws, r, 10);
                        row.SamparkSutraNaav = GetCell(ws, r, 11);
                        row.SamparkSutraDoorbhash = GetCell(ws, r, 12);

                        //if (!string.IsNullOrWhiteSpace(shreniUpshreni) && shreniUpshreni.Contains("/"))
                        //{
                        //    var parts = shreniUpshreni.Split(new[] { '/' }, 2);
                        //    row.Shreni = parts[0].Trim();
                        //    row.Upshreni = parts.Length > 1 ? parts[1].Trim() : "";
                        //}
                        //else
                        //{
                        //    row.Shreni = shreniUpshreni;
                        //}

                        //row.AnyaVishesh = GetCell(ws, r, 6);
                        //row.AnyaPrabhavKshetra = GetCell(ws, r, 7);
                        //row.AnyaVisheshMahiti = GetCell(ws, r, 8);
                        //row.AnyaSamparkSthiti = GetCell(ws, r, 9);
                        //row.SamparkSutraNaav = GetCell(ws, r, 10);
                        //row.SamparkSutraDoorbhash = GetCell(ws, r, 11);
                    }

                    alldata.Add(row);
                }
            }

            return alldata;
        }

        private static string GetNumericCell(ExcelWorksheet ws, int row, int col)
        {
            string value = GetCell(ws, row, col);
            if (string.IsNullOrWhiteSpace(value))
                return "";

            double parsed;
            return double.TryParse(value, out parsed) ? value : "";
        }

        private static bool IsRowBlank(ExcelWorksheet ws, int row, int lastCol)
        {
            for (int c = 1; c <= lastCol; c++)
            {
                if (!string.IsNullOrWhiteSpace(GetCell(ws, row, c)))
                    return false;
            }
            return true;
        }

        private static string GetCell(ExcelWorksheet ws, int row, int col)
        {
            var v = ws.Cells[row, col].Value;
            return v == null ? "" : v.ToString().Trim();
        }

        public static List<ShaakhaaVruttaExcelRow> ExtractInvalidRows(List<ShaakhaaVruttaExcelRow> alldata, string type)
        {
            var invaliddata = new List<ShaakhaaVruttaExcelRow>();

            for (int i = alldata.Count - 1; i >= 0; i--)
            {
                var row = alldata[i];
                var missingFields = new List<string>();

                if (type == ShaakhaaVruttaFileType.SajjanShakti)
                {
                    if (string.IsNullOrWhiteSpace(row.Naav)) missingFields.Add("नाव");
                    if (string.IsNullOrWhiteSpace(row.Doorbhash))
                    {
                        missingFields.Add("दूरभाष");
                    }
                    else
                    {
                        if (!IsValidMobileNumber(row.Doorbhash))
                            missingFields.Add("दूरभाष must be 10 digits");
                    }
                    if (string.IsNullOrWhiteSpace(row.Shreni)) missingFields.Add("श्रेणी");
                    if (string.IsNullOrWhiteSpace(row.SajjanSamparkSthiti)) missingFields.Add("संपर्क स्थिति");
                    if (string.IsNullOrWhiteSpace(row.SajjanVishesh)) missingFields.Add("विशेष");
                    if (string.IsNullOrWhiteSpace(row.SajjanPrabhavKshetra)) missingFields.Add("प्रभाव क्षेत्र");
                    if (string.IsNullOrWhiteSpace(row.SamparkSutraNaav)) missingFields.Add("संपर्क सूत्र नाव");
                    if (string.IsNullOrWhiteSpace(row.SamparkSutraDoorbhash)) missingFields.Add("संपर्क सूत्रांचे दूरभाष");
                }
                else // AnyaPrabhavi
                {
                    if (string.IsNullOrWhiteSpace(row.Naav)) missingFields.Add("नाव");
                    if (string.IsNullOrWhiteSpace(row.Doorbhash))
                    {
                        missingFields.Add("दूरभाष");
                    }
                    else
                    {
                        if (!IsValidMobileNumber(row.Doorbhash))
                            missingFields.Add("दूरभाष must be 10 digits");
                    }
                    if (string.IsNullOrWhiteSpace(row.Shreni)) missingFields.Add("श्रेणी");
                    else if (row.Shreni != "वैज्ञानिक" && string.IsNullOrWhiteSpace(row.Upshreni))
                    {
                        missingFields.Add("उपश्रेणी");
                    }
                    if (string.IsNullOrWhiteSpace(row.AnyaVishesh)) missingFields.Add("विशेष");
                    if (string.IsNullOrWhiteSpace(row.AnyaPrabhavKshetra)) missingFields.Add("प्रभाव क्षेत्र");
                    if (string.IsNullOrWhiteSpace(row.AnyaSamparkSthiti)) missingFields.Add("संपर्क स्थिति");
                    if (string.IsNullOrWhiteSpace(row.SamparkSutraNaav)) missingFields.Add("संपर्क सूत्र नाव");
                    if (string.IsNullOrWhiteSpace(row.SamparkSutraDoorbhash)) missingFields.Add("संपर्क सूत्रांचे दूरभाष");
                }

                if (missingFields.Count > 0)
                {
                    row.RowStatus = "Invalid";
                    row.ErrorMessages.Add("Missing required field(s): " + string.Join(", ", missingFields));
                    invaliddata.Add(row);
                    alldata.RemoveAt(i);
                }
            }

            return invaliddata;
        }

        private static bool IsValidMobileNumber(string mobile)
        {
            if (string.IsNullOrWhiteSpace(mobile))
                return false;

            mobile = mobile.Trim();

            return mobile.Length == 10 && mobile.All(char.IsDigit);
        }

        public static void MapMasterDataIds(List<ShaakhaaVruttaExcelRow> alldata, string type, object masterData)
        {
            if (type == ShaakhaaVruttaFileType.SajjanShakti)
            {
                var master = (SajjanShaktiMasterData)masterData;
                foreach (var row in alldata)
                {
                    row.Shreniid = FindId(master.ShreniList, row.Shreni);
                    row.SajjanSamparkSthitiid = FindId(master.SamparkSthitiList, row.SajjanSamparkSthiti);
                    row.SajjanVisheshid = FindId(master.VisheshList, row.SajjanVishesh);
                    row.SajjanPrabhavKshetraid = FindId(master.PrabhavKshetraList, row.SajjanPrabhavKshetra);
                }
            }
            else // AnyaPrabhavi
            {
                var master = (AnyaPrabhaviMasterData)masterData;
                foreach (var row in alldata)
                {
                    row.Shreniid = FindId(master.ShreniList, row.Shreni);
                    // NOTE: Upshreniid is declared as string on the model, so we stringify the looked-up id.
                    row.Upshreniid = FindId(master.UpshreniList, row.Upshreni);
                    row.AnyaVisheshid = FindId(master.VisheshList, row.AnyaVishesh);
                    row.AnyaPrabhavKshetraid = FindId(master.PrabhavKshetraList, row.AnyaPrabhavKshetra);
                    row.AnyaSamparkSthitiid = FindId(master.SamparkSthitiList, row.AnyaSamparkSthiti);
                }
            }
        }

        private static int FindId(List<MasterDataItem> list, string value)
        {
            if (list == null || string.IsNullOrWhiteSpace(value))
                return 0;

            string target = value.Trim();
            foreach (var item in list)
            {
                string itemData = item.data == null ? "" : item.data.Trim();
                if (string.Equals(itemData, target, StringComparison.OrdinalIgnoreCase))
                    return item.id;
            }
            return 0; // no match found in master data
        }
    }
}