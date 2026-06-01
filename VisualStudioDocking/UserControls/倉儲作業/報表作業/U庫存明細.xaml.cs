using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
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

namespace VisualStudioDocking.UserControls.客戶端作業
{
    /// <summary>
    /// Interaction logic for U庫存明細.xaml
    /// </summary>
    public partial class U庫存明細 : UserControl
    {
 

 
            SQLDB mysql = new SQLDB();
            private DataTable dt庫存明細 = null;
            DataTable dt客戶名 = null;

            public U庫存明細()
            {
                InitializeComponent();
                Loaded += uc客戶端_庫存明細_Loaded;
            }

            private void uc客戶端_庫存明細_Loaded(object sender, RoutedEventArgs e)
            {
                Loaded -= uc客戶端_庫存明細_Loaded;

                dtpicker庫存日期.SelectedDate = DateTime.Today;
                dtpicker庫存日期.IsEnabled = false;
                Loading客戶名();
            }

            private void Loading客戶名()
            {
                dt客戶名 = mysql.GetCustomerInfo();

                cbo客戶編號.ItemsSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名").DefaultView;
                cbo客戶編號.SelectedIndex = -1;
            }

            private string 取得客戶編號()
            {
                if (cbo客戶編號.SelectedValue != null)
                    return cbo客戶編號.SelectedValue.ToString();

                DataRowView row = cbo客戶編號.SelectedItem as DataRowView;
                if (row != null)
                    return row["客戶編號"]?.ToString() ?? "";

                if (!string.IsNullOrWhiteSpace(cbo客戶編號.Text))
                    return cbo客戶編號.Text.Trim();

                return "";
            }

            private DateTime 取得庫存日期()
            {
                return dtpicker庫存日期.SelectedDate ?? DateTime.Today;
            }

            private void btn搜尋_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    string 客戶編號 = 取得客戶編號();

                    if (string.IsNullOrWhiteSpace(客戶編號))
                    {
                        MessageBox.Show("尚未輸入客戶編號!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    DateTime 日期 = 取得庫存日期();
                    DateTime? 記帳日起 = new DateTime(日期.Year, 日期.Month, 日期.Day, 0, 0, 0);
                    DateTime? 記帳日迄 = new DateTime(日期.Year, 日期.Month, 日期.Day, 23, 59, 59);

                    dt庫存明細 = mysql.GetStorageStatistics(客戶編號, "", "", "", 記帳日起, 記帳日迄);
                    grid庫存表.ItemsSource = dt庫存明細.DefaultView;

                    隱藏欄位("倉租單價");
                    隱藏欄位("入庫單價");
                    隱藏欄位("出庫單價");
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void 隱藏欄位(string 欄位名)
            {
                if (grid庫存表.Columns == null) return;

                foreach (var col in grid庫存表.Columns)
                {
                    if (col.Header != null && col.Header.ToString() == 欄位名)
                    {
                        col.Visibility = Visibility.Collapsed;
                        break;
                    }
                }
            }

            private void Loading歷史庫存Sheet0(Workbook workbook)
            {
                Worksheet sheet = workbook.Worksheets[0];

                string 客戶編號 = 取得客戶編號();
                DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);
                string 客戶名 = dt客戶資料.Rows[0]["客戶名"].ToString();

                sheet.Range["B4"].Text = 客戶名;
                sheet.Range["B5"].Text = DateTime.Now.ToString("yyyy/MM/dd");

                DateTime 日期 = 取得庫存日期();
                DateTime? 記帳日起 = new DateTime(日期.Year, 日期.Month, 日期.Day, 0, 0, 0);
                DateTime? 記帳日迄 = new DateTime(日期.Year, 日期.Month, 日期.Day, 23, 59, 59);

                DataTable dt歷史庫存清單 = mysql.GetStorageStatistics(客戶編號, "", "", "", 記帳日起, 記帳日迄);

                int 總倉租數量 = 0;
                int 總貨品數量 = 0;
                int 總板租數量 = 0;

                int excelRow = 8;
                for (int i = 0; i < dt歷史庫存清單.Rows.Count; i++)
                {
                    bool is倉租Empty = string.IsNullOrEmpty(dt歷史庫存清單.Rows[i]["倉租數量"].ToString()) ? true : int.Parse(dt歷史庫存清單.Rows[i]["倉租數量"].ToString()) == 0;
                    bool is貨品Empty = string.IsNullOrEmpty(dt歷史庫存清單.Rows[i]["貨品數量"].ToString()) ? true : int.Parse(dt歷史庫存清單.Rows[i]["貨品數量"].ToString()) == 0;
                    bool is板租Empty = string.IsNullOrEmpty(dt歷史庫存清單.Rows[i]["板租數量"].ToString()) ? true : int.Parse(dt歷史庫存清單.Rows[i]["板租數量"].ToString()) == 0;

                    if (is倉租Empty && is貨品Empty && is板租Empty)
                        continue;

                    int t = 0;
                    int.TryParse(dt歷史庫存清單.Rows[i]["倉租數量"].ToString(), out t); 總倉租數量 += t;
                    int.TryParse(dt歷史庫存清單.Rows[i]["貨品數量"].ToString(), out t); 總貨品數量 += t;
                    int.TryParse(dt歷史庫存清單.Rows[i]["板租數量"].ToString(), out t); 總板租數量 += t;

                    int lastColumn = sheet.LastColumn;
                    int firstColumn = sheet.FirstColumn;
                    sheet.InsertRow(excelRow + 1, 1);

                    CellRange originDataRang = sheet.Range[excelRow, firstColumn, excelRow, lastColumn];
                    CellRange targetDataRang = sheet.Range[excelRow + 1, firstColumn, excelRow + 1, lastColumn];
                    sheet.Copy(originDataRang, targetDataRang, true);
                    targetDataRang.Clear(ExcelClearOptions.ClearContent);

                    sheet.Range["A" + excelRow].Text = DateTime.Parse(dt歷史庫存清單.Rows[i]["記帳日"].ToString()).ToString("yyyy/MM/dd");
                    sheet.Range["B" + excelRow].Text = 客戶名;
                    sheet.Range["B" + excelRow].AutoFitColumns();

                    sheet.Range["C" + excelRow].Text = dt歷史庫存清單.Rows[i]["合約編號"].ToString();
                    sheet.Range["D" + excelRow].Text = dt歷史庫存清單.Rows[i]["物料編號"].ToString();
                    sheet.Range["D" + excelRow].AutoFitColumns();

                    sheet.Range["E" + excelRow].Text = dt歷史庫存清單.Rows[i]["物料名稱"].ToString();
                    sheet.Range["E" + excelRow].AutoFitColumns();

                    sheet.Range["F" + excelRow].Text = dt歷史庫存清單.Rows[i]["倉租數量"].ToString();
                    sheet.Range["G" + excelRow].Text = dt歷史庫存清單.Rows[i]["貨品數量"].ToString();
                    sheet.Range["H" + excelRow].Text = dt歷史庫存清單.Rows[i]["板租數量"].ToString();

                    excelRow += 1;
                }

                sheet.Range["E" + excelRow].Text = "合計";
                sheet.Range["E" + excelRow].HorizontalAlignment = HorizontalAlignType.Right;
                sheet.Range["F" + excelRow].Text = 總倉租數量.ToString();
                sheet.Range["G" + excelRow].Text = 總貨品數量.ToString();
                sheet.Range["H" + excelRow].Text = 總板租數量.ToString();
            }

            private void LoadingSheet0(Workbook workbook)
            {
                Worksheet sheet = workbook.Worksheets[0];

                string 客戶編號 = 取得客戶編號();
                DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);

                sheet.Range["B5"].Text = 客戶編號;
                sheet.Range["B8"].Text = DateTime.Now.ToString();

                DataTable dt庫存清單 = mysql.GetMaterialGroup(客戶編號);

                int excelRow = 8;
                for (int i = 0; i < dt庫存清單.Rows.Count; i++)
                {
                    int lastColumn = sheet.LastColumn;
                    int firstColumn = sheet.FirstColumn;
                    sheet.InsertRow(excelRow + 1, 1);

                    CellRange originDataRang = sheet.Range[excelRow, firstColumn, excelRow, lastColumn];
                    CellRange targetDataRang = sheet.Range[excelRow + 1, firstColumn, excelRow + 1, lastColumn];
                    sheet.Copy(originDataRang, targetDataRang, true);
                    targetDataRang.Clear(ExcelClearOptions.ClearContent);

                    sheet.Range["A" + excelRow].Text = dt庫存清單.Rows[i]["物料編號"].ToString();
                    sheet.Range["A" + excelRow].AutoFitColumns();

                    sheet.Range["B" + excelRow].Text = dt庫存清單.Rows[i]["物料品名"].ToString();
                    sheet.Range["B" + excelRow].AutoFitColumns();

                    sheet.Range["C" + excelRow].Text = dt庫存清單.Rows[i]["數量"].ToString();
                    sheet.Range["C" + excelRow].AutoFitColumns();

                    sheet.Range["D" + excelRow].Text = dt庫存清單.Rows[i]["板數"].ToString();
                    sheet.Range["D" + excelRow].AutoFitColumns();

                    sheet.Range["E" + excelRow].Text = dt庫存清單.Rows[i]["原料分類"].ToString();
                    sheet.Range["E" + excelRow].AutoFitColumns();

                    excelRow += 1;
                }
            }

            private void LoadingSheet1(Workbook workbook)
            {
                Worksheet sheet = workbook.Worksheets[1];

                string 客戶編號 = 取得客戶編號();
                DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);

                sheet.Range["B5"].Text = 客戶編號;
                sheet.Range["B8"].Text = DateTime.Now.ToString();

                DataTable dt庫存清單 = mysql.GetMaterial(客戶編號);
                dt庫存清單.DefaultView.Sort = "物料編號, 物料品名, 入庫日期";
                DataTable sortedTable = dt庫存清單.DefaultView.ToTable();

                int excelRow = 11;
                for (int i = 0; i < sortedTable.Rows.Count; i++)
                {
                    int lastColumn = sheet.LastColumn;
                    int firstColumn = sheet.FirstColumn;
                    sheet.InsertRow(excelRow + 1, 1);

                    CellRange originDataRang = sheet.Range[excelRow, firstColumn, excelRow, lastColumn];
                    CellRange targetDataRang = sheet.Range[excelRow + 1, firstColumn, excelRow + 1, lastColumn];
                    sheet.Copy(originDataRang, targetDataRang, true);
                    targetDataRang.Clear(ExcelClearOptions.ClearContent);

                    sheet.Range["A" + excelRow].Text = sortedTable.Rows[i]["位置"].ToString();
                    sheet.Range["B" + excelRow].Text = sortedTable.Rows[i]["物料編號"].ToString();
                    sheet.Range["B" + excelRow].AutoFitColumns();

                    sheet.Range["C" + excelRow].Text = sortedTable.Rows[i]["物料品名"].ToString();
                    sheet.Range["C" + excelRow].AutoFitColumns();

                    sheet.Range["D" + excelRow].Text = sortedTable.Rows[i]["數量"].ToString();
                    sheet.Range["E" + excelRow].Text = DateTime.Parse(sortedTable.Rows[i]["入庫日期"].ToString()).ToString("yyyy/MM/dd");
                    sheet.Range["F" + excelRow].Text = sortedTable.Rows[i]["入庫編號"].ToString();
                    sheet.Range["F" + excelRow].AutoFitColumns();

                    sheet.Range["G" + excelRow].Text = dt客戶資料.Rows[0]["客戶名"].ToString();
                    sheet.Range["G" + excelRow].AutoFitColumns();

                    sheet.Range["H" + excelRow].Text = sortedTable.Rows[i]["合約編號"].ToString();
                    sheet.Range["H" + excelRow].AutoFitColumns();

                    sheet.Range["I" + excelRow].Text = sortedTable.Rows[i]["合約明細名稱"].ToString();
                    sheet.Range["I" + excelRow].AutoFitColumns();

                    excelRow += 1;
                }
            }

            private void btn產生庫存明細_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    string 客戶編號 = 取得客戶編號();

                    if (string.IsNullOrWhiteSpace(客戶編號))
                    {
                        MessageBox.Show("尚未輸入客戶名!", "警告!", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);
                    if (dt客戶資料.Rows.Count <= 0)
                    {
                        MessageBox.Show("此客戶已不存在!", "警告!", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    string pth入庫明細範本 = mysql.GetEnvFolderPath() + SQLDB.庫存表範本名稱;

                    Workbook workbook = new Workbook();
                    workbook.LoadFromFile(pth入庫明細範本);

                    LoadingSheet0(workbook);
                    LoadingSheet1(workbook);

                    string saveFile = mysql.GetEnvFolderPath() + DateTime.Now.ToString("yyyyMMddHHmmss") + "-庫存明細.xlsx";
                    workbook.SaveToFile(saveFile, ExcelVersion.Version2016);
                    Process.Start(new ProcessStartInfo(saveFile) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void chk庫存日期_Checked(object sender, RoutedEventArgs e)
            {
                dtpicker庫存日期.IsEnabled = true;
            }

            private void chk庫存日期_Unchecked(object sender, RoutedEventArgs e)
            {
                dtpicker庫存日期.IsEnabled = false;
            }

            private void btn歷史庫存明細_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    string 客戶編號 = 取得客戶編號();

                    if (string.IsNullOrWhiteSpace(客戶編號))
                    {
                        MessageBox.Show("尚未輸入客戶名!", "警告!", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (chk庫存日期.IsChecked != true)
                    {
                        MessageBox.Show("尚未選擇庫存日期!", "警告!", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);
                    if (dt客戶資料.Rows.Count <= 0)
                    {
                        MessageBox.Show("此客戶已不存在!", "警告!", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    string pth歷史庫存範本 = mysql.GetEnvFolderPath() + SQLDB.歷史庫存範本名稱;

                    Workbook workbook = new Workbook();
                    workbook.LoadFromFile(pth歷史庫存範本);
                    Loading歷史庫存Sheet0(workbook);

                    string saveFile = mysql.GetEnvFolderPath() + DateTime.Now.ToString("yyyyMMddHHmmss") + "-歷史庫存明細.xlsx";
                    workbook.SaveToFile(saveFile, ExcelVersion.Version2016);
                    Process.Start(new ProcessStartInfo(saveFile) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }
        }
    }
