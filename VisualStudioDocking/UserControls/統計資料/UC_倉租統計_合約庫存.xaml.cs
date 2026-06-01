using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls.倉租統計
{
    /// <summary>
    /// Interaction logic for UC_倉租統計_合約庫存.xaml
    /// </summary>
    public partial class UC_倉租統計_合約庫存 : UserControl
    {


        SQLDB mysql = new SQLDB();
        DataTable dt合約庫存 = null;

        public UC_倉租統計_合約庫存()
        {
            InitializeComponent();
            Loaded += frm倉租統計_合約庫存_Load;
        }

        private void frm倉租統計_合約庫存_Load(object sender, RoutedEventArgs e)
        {
            try
            {
                UpdateGrid();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void UpdateGrid()
        {
            dt合約庫存 = mysql.GetReprtContractStorage();

            if (dt合約庫存 == null || dt合約庫存.Rows.Count <= 0)
            {
                MessageBox.Show("無貨品庫存", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                grid合約庫存.ItemsSource = null;
                UpdateSummary(null);
                return;
            }

            grid合約庫存.ItemsSource = dt合約庫存.DefaultView;
            UpdateSummary(dt合約庫存);
        }

        private void UpdateSummary(DataTable dt)
        {
            decimal sum倉租數量 = 0;
            decimal sum貨品數量 = 0;
            decimal sum板租數量 = 0;

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    sum倉租數量 += ToDecimal(row, "倉租數量");
                    sum貨品數量 += ToDecimal(row, "貨品數量");
                    sum板租數量 += ToDecimal(row, "板租數量");
                }
            }

            txt總倉租數量.Text = sum倉租數量.ToString("0.##");
            txt總貨品數量.Text = sum貨品數量.ToString("0.##");
            txt總板租數量.Text = sum板租數量.ToString("0.##");
        }

        private decimal ToDecimal(DataRow row, string columnName)
        {
            try
            {
                if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                    return 0;

                decimal value;
                return decimal.TryParse(row[columnName].ToString(), out value) ? value : 0;
            }
            catch
            {
                return 0;
            }
        }

        private void btn重新整理_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UpdateGrid();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn匯出_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dt合約庫存 == null || dt合約庫存.Rows.Count == 0)
                {
                    MessageBox.Show("目前沒有可匯出的資料", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                string path = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    SQLDB.JAHerWMSPath);

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                string trgFile = System.IO.Path.Combine(path, DateTime.Now.ToString("yyyyMMddHHmmss") + "-exportedFile.xlsx");
                string srcFile = System.IO.Path.Combine(path, SQLDB.庫存統計單檔案名稱);

                Workbook trgBook = new Workbook();
                trgBook.CreateEmptySheets(1);
                Worksheet trgSheet = trgBook.Worksheets[0];
                trgSheet.Name = "合約庫存";

                // 匯入資料（第 6 列開始，保留前 5 列給範本表頭）
                trgSheet.InsertDataTable(dt合約庫存, true, 6, 1);
                trgSheet.AllocatedRange.AutoFitColumns();

                // 若有範本檔，將前 5 列表頭複製過去
                if (File.Exists(srcFile))
                {
                    Workbook srcBook = new Workbook();
                    srcBook.LoadFromFile(srcFile);

                    Worksheet srcSheet = srcBook.Worksheets[0];

                    int firstColumn = srcSheet.FirstColumn;
                    int lastColumn = Math.Max(srcSheet.LastColumn, dt合約庫存.Columns.Count);

                    CellRange originDataRange = srcSheet.Range[1, firstColumn, 5, lastColumn];
                    CellRange targetDataRange = trgSheet.Range[1, firstColumn, 5, lastColumn];

                    srcSheet.Copy(originDataRange, targetDataRange, true);
                }

                trgSheet.Range["B2"].Text = "";
                trgSheet.Range["B3"].Text = DateTime.Now.ToString("yyyy-MM-dd");

                trgBook.SaveToFile(trgFile, ExcelVersion.Version2016);

                Process.Start(new ProcessStartInfo
                {
                    FileName = trgFile,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
    }
}