using BespokeFusion;
using OfficeOpenXml;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace VisualStudioDocking.Model
{
    public static class ExcelHelpers
    {

        public static DataTable ToDataTable<T>(this List<T> list)
        {
            DataTable table = new DataTable(typeof(T).Name);

            //Get Properites of List Fiels
            PropertyInfo[] props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            //Create Columns as Fields of List
            foreach (PropertyInfo propertyInfo in props)
            {
                var column = new DataColumn
                {
                    ColumnName = propertyInfo.Name,
                    DataType = propertyInfo.PropertyType.Name.Contains("Nullable") ? typeof(string) : propertyInfo.PropertyType
                };

                table.Columns.Add(column);
            }

            //Fill DataTable with Rows of List
            foreach (var item in list)
            {
                var values = new object[props.Length];

                for (var i = 0; i < props.Length; i++)
                {
                    values[i] = props[i].GetValue(item, null);
                }

                table.Rows.Add(values);
            }


            return table;
        }


        /*
        public static DataTable ToDataTable<T>(this List<T> items)
            {
                var tb = new DataTable(typeof(T).Name);

                PropertyInfo[] props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

                foreach (var prop in props)
                {
                    Type myDataType; 
                    if (prop.PropertyType.Name.Contains("Nullable"))
                        myDataType = typeof(String);
                    else
                        myDataType = prop.PropertyType;

                    tb.Columns.Add(prop.Name, myDataType);
                }

                foreach (var item in items)
                {
                    var values = new object[props.Length];
                    for (var i = 0; i < props.Length; i++)
                    {
                        values[i] = props[i].GetValue(item, null);
                    }

                    tb.Rows.Add(values);
                }

                return tb;
            }

        */
        public static void ExportToExcel(DataTable table, String shtName)
        {
            try
            {
                ExcelPackage.License.SetNonCommercialOrganization("yyuuppp");

                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "Excel 檔案 (*.xlsx)|*.xlsx";
                saveFileDialog1.Title = "Save an excel File";
                saveFileDialog1.FileName = shtName + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

                saveFileDialog1.ShowDialog();

                if (saveFileDialog1.FileName != "")
                {
                    using (ExcelPackage ep = new ExcelPackage())
                    {
                        ExcelWorksheet sheet = ep.Workbook.Worksheets.Add(shtName);

                        DataTable dtCloned = table.Clone();

                        if (dtCloned.Columns.Contains("數量"))
                        {
                            dtCloned.Columns["數量"].DataType = typeof(double);
                        }

                        if (dtCloned.Columns.Contains("總數量"))
                        {
                            dtCloned.Columns["總數量"].DataType = typeof(double);
                        }

                        if (dtCloned.Columns.Contains("列印次數"))
                        {
                            dtCloned.Columns["列印次數"].DataType = typeof(double);
                        }

                        foreach (DataRow row in table.Rows)
                        {
                            dtCloned.ImportRow(row);
                        }

                        sheet.Cells[1, 1].LoadFromDataTable(dtCloned, true);

                        if (sheet.Dimension != null)
                        {
                            var rowCnt = sheet.Dimension.End.Row;
                            var colCnt = sheet.Dimension.End.Column;

                            // 日期欄位格式
                            for (int i = 0; i < dtCloned.Columns.Count; i++)
                            {
                                DataColumn column = dtCloned.Columns[i];

                                if (column.DataType == typeof(DateTime))
                                {
                                    sheet.Column(i + 1).Style.Numberformat.Format = "yyyy/mm/dd hh:mm:ss";
                                }
                            }

                            // 自動欄寬，但最大不超過 150
                            sheet.Cells[sheet.Dimension.Address].AutoFitColumns();

                            for (int col = 1; col <= colCnt; col++)
                            {
                                if (sheet.Column(col).Width < 10)
                                {
                                    sheet.Column(col).Width = 10;
                                }

                                if (sheet.Column(col).Width > 150)
                                {
                                    sheet.Column(col).Width = 150;
                                }
                            }

                            sheet.Cells[1, 1, 1, colCnt].AutoFilter = true;
                        }

                        using (FileStream createStream = new FileStream(
                            saveFileDialog1.FileName,
                            FileMode.Create,
                            FileAccess.Write,
                            FileShare.ReadWrite))
                        {
                            ep.SaveAs(createStream);
                        }
                    }

                    OpenExcelFileOrShowSaved(saveFileDialog1.FileName);
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private static void OpenExcelFileOrShowSaved(string filePath)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = filePath;
                psi.UseShellExecute = true;

                Process.Start(psi);
            }
            catch
            {
                MaterialMessageBox.Show("存檔成功!");
            }
        }
        /// <summary>
        /// Takes a List of objects objects and converts the objects and their properties into a rectangular array of objects
        /// </summary>
        /// <param name="objects">List of objects to flatten</param>
        /// <returns>Rectangular array where objects are stored in [0] and properties are stored in [1]</returns>
        private static object[,] GetObjectArray<T>(IEnumerable<T> objects)
        {
            // Get list of object properties
            PropertyInfo[] properties = typeof(T).GetProperties();

            // Create rectangular array based on # of objects and # of object properties
            object[,] data = new object[objects.Count() + 1, properties.Length];

            // Loop through properties on object
            for (int j = 0; j < properties.Count(); j++)
            {
                // Write the property name into the first row of the array
                data[0, j] = properties[j].Name.Replace("_", " ");

                // Loop through objects and write out the specified property of each one into the array
                for (int i = 0; i < objects.Count(); i++)
                {
                    data[i + 1, j] = properties[j].GetValue(objects.ElementAt(i), null);
                }
            }

            // Return rectangular array
            return data;
        }

        /// <summary>
        /// Takes an Integer and converts it into Excel's column header code.
        /// For example: 1 = A; 2 = B; 27 = AA;
        /// </summary>
        /// <param name="colNumber">Number of Column in Excel. 1 = A</param>
        /// <returns>string that Excel can use</returns>
        private static string GetExcelColumn(int colNumber)
        {
            // If value is zero or less, return an empty string
            if (colNumber <= 0)
                return string.Empty;

            // If the value is less than or equal to 26 (Z), the column header
            // is only one character long. If it's greater, call this recursively
            // to get the first letter(s) of the column code.
            string first = (colNumber <= 26 ? string.Empty :
                GetExcelColumn((int)Math.Floor((colNumber - 1) / 26.00)));

            // Get the final letter in the column code
            int second = colNumber % 26;
            if (second == 0) second = 26;
            char finalLetter = (char)('A' + second - 1);            // Excel column header is the first part + the final character
            return string.Format("{0}{1}", new object[] { first, finalLetter });
        }
    }
}
