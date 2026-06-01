using Microsoft.Win32;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Data;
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
    /// Interaction logic for UC_倉租統計_貨品庫存.xaml
    /// </summary>
    public partial class UC_倉租統計_貨品庫存 : UserControl
    {
      
 
      
            SQLDB mysql = new SQLDB();
            DataTable dt客戶名 = null;
            DataTable dt合約編號 = null;
            DataTable dt合約明細名稱 = null;
            DataTable dt查詢結果 = null;

            public UC_倉租統計_貨品庫存()
            {
                InitializeComponent();
                Loaded += frm倉租統計_貨品庫存_Load;
            }

            private void frm倉租統計_貨品庫存_Load(object sender, RoutedEventArgs e)
            {
                try
                {
                    Loading客戶名();
                    Loading合約編號();
                    Loading合約明細名稱();
                    Loading物料編號();
                    ClearSummary();
                    cbo客戶編號.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void Loading客戶名()
            {
                dt客戶名 = mysql.GetCustomerInfo();

                if (dt客戶名 == null)
                {
                    cbo客戶編號.ItemsSource = null;
                    return;
                }

                DataTable dt = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名");
                cbo客戶編號.ItemsSource = dt.DefaultView;
                cbo客戶編號.SelectedIndex = -1;
            }

            private void Loading合約編號()
            {
                string 客戶編號 = cbo客戶編號.SelectedValue == null ? "" : cbo客戶編號.SelectedValue.ToString();
                dt合約編號 = mysql.GetContractList("", 客戶編號, HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED));

                if (dt合約編號 == null)
                {
                    cbo合約編號.ItemsSource = null;
                    return;
                }

                DataTable dt = dt合約編號.DefaultView.ToTable(true, "合約編號");
                cbo合約編號.ItemsSource = dt.DefaultView;
                cbo合約編號.SelectedIndex = -1;
            }

            private void Loading合約明細名稱()
            {
                string 客戶編號 = cbo客戶編號.SelectedValue == null ? "" : cbo客戶編號.SelectedValue.ToString();
                string 合約編號 = cbo合約編號.SelectedValue == null ? "" : cbo合約編號.SelectedValue.ToString();

                dt合約明細名稱 = mysql.GetContractListDetail(
                    合約編號,
                    "",
                    "",
                    "",
                    HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED),
                    客戶編號);

                if (dt合約明細名稱 == null)
                {
                    cbo合約明細名稱.ItemsSource = null;
                    return;
                }

                DataTable dt = dt合約明細名稱.DefaultView.ToTable(true, "合約明細名稱");
                cbo合約明細名稱.ItemsSource = dt.DefaultView;
                cbo合約明細名稱.SelectedIndex = -1;
            }

            private void Loading物料編號()
            {
                try
                {
                    string 客戶編號 = "";
                    if (cbo客戶編號.SelectedValue != null)
                        客戶編號 = cbo客戶編號.SelectedValue.ToString();

                    DataTable dt物料編號 = mysql.GetMaterialInfo("", "", 客戶編號, "", "");

                    // WPF TextBox 沒有 WinForms 內建 AutoCompleteStringCollection
                    // 這裡先保留一般輸入框版本
                    // 若你要，我可以再補一版 AutoCompleteBox / 自訂提示版本
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                try
                {
                    if (!IsLoaded) return;
                    Loading合約編號();
                    Loading合約明細名稱();
                    Loading物料編號();
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void cbo合約編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                try
                {
                    if (!IsLoaded) return;
                    Loading合約明細名稱();
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void btn查詢_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    string 客戶編號 = cbo客戶編號.SelectedValue == null ? "" : cbo客戶編號.SelectedValue.ToString();
                    string 合約編號 = cbo合約編號.SelectedValue == null ? "" : cbo合約編號.SelectedValue.ToString();
                    string 合約明細名稱 = cbo合約明細名稱.SelectedValue == null ? "" : cbo合約明細名稱.SelectedValue.ToString();
                    string 貨品名稱 = txt貨品名稱.Text.Trim();
                    string 物料編號查詢 = txt物料編號.Text.Trim();

                    DataTable dtMaterial = mysql.GetMaterial(
                        客戶編號,
                        合約編號,
                        合約明細名稱,
                        物料編號查詢,
                        貨品名稱,
                        "",
                        "");

                    DataTable dtTotal = mysql.GetContractGoods(
                        HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED),
                        客戶編號,
                        合約編號,
                        "",
                        合約明細名稱,
                        物料編號查詢,
                        貨品名稱);

                    if (dtTotal == null)
                    {
                        dt查詢結果 = null;
                        grid貨品列表.ItemsSource = null;
                        ClearSummary();
                        return;
                    }

                    if (!dtTotal.Columns.Contains("貨品數量"))
                        dtTotal.Columns.Add("貨品數量", typeof(int));

                    if (!dtTotal.Columns.Contains("倉租數量"))
                        dtTotal.Columns.Add("倉租數量", typeof(int));

                    if (!dtTotal.Columns.Contains("板租數量"))
                        dtTotal.Columns.Add("板租數量", typeof(int));

                    for (int i = 0; i < dtTotal.Rows.Count; i++)
                    {
                        string 物料編號 = dtTotal.Rows[i]["物料編號"].ToString();
                        string _合約編號 = dtTotal.Rows[i]["合約編號"].ToString();
                        string _合約明細名稱 = dtTotal.Rows[i]["合約明細名稱"].ToString();

                        string condition =
                            "物料編號='" + EscapeForSelect(物料編號) + "'" +
                            " AND 合約編號='" + EscapeForSelect(_合約編號) + "'" +
                            " AND 合約明細名稱='" + EscapeForSelect(_合約明細名稱) + "'";

                        DataRow[] rows = dtMaterial == null ? new DataRow[0] : dtMaterial.Select(condition);

                        if (rows.Length > 0)
                        {
                            DataTable dtSingleMaterial = rows.CopyToDataTable();

                            object obj = dtSingleMaterial.Compute("SUM(數量)", string.Empty);
                            int 貨品數量 = obj == DBNull.Value ? 0 : Convert.ToInt32(obj);

                            DataTable dtLoc = dtSingleMaterial.DefaultView.ToTable(true, "位置");
                            int 倉租數量 = dtLoc.Rows.Count;

                            object obj2 = dtSingleMaterial.Compute("COUNT(租賃棧板)", "租賃棧板='Y'");
                            int 板租數量 = obj2 == DBNull.Value ? 0 : Convert.ToInt32(obj2);

                            dtTotal.Rows[i]["貨品數量"] = 貨品數量;
                            dtTotal.Rows[i]["倉租數量"] = 倉租數量;
                            dtTotal.Rows[i]["板租數量"] = 板租數量;
                        }
                        else
                        {
                            dtTotal.Rows[i]["貨品數量"] = 0;
                            dtTotal.Rows[i]["倉租數量"] = 0;
                            dtTotal.Rows[i]["板租數量"] = 0;
                        }
                    }

                    dt查詢結果 = dtTotal;
                    grid貨品列表.ItemsSource = dt查詢結果.DefaultView;
                    UpdateSummary(dt查詢結果);
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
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

            private void ClearSummary()
            {
                txt總倉租數量.Text = "0";
                txt總貨品數量.Text = "0";
                txt總板租數量.Text = "0";
            }

            private decimal ToDecimal(DataRow row, string columnName)
            {
                try
                {
                    if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                        return 0;

                    decimal value;
                    return decimal.TryParse(row[columnName].ToString(), out value) ? value : 0;
                }
                catch
                {
                    return 0;
                }
            }

            private string EscapeForSelect(string value)
            {
                return (value ?? "").Replace("'", "''");
            }

            private void btn匯出_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    if (dt查詢結果 == null || dt查詢結果.Rows.Count == 0)
                    {
                        MessageBox.Show("目前沒有可匯出的資料", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    SaveFileDialog saveFileDialog = new SaveFileDialog
                    {
                        Filter = "Excel files (*.xlsx)|*.xlsx",
                        Title = "Save an excel file",
                        FileName = "貨品庫存.xlsx"
                    };

                    bool? result = saveFileDialog.ShowDialog();
                    if (result != true || string.IsNullOrWhiteSpace(saveFileDialog.FileName))
                        return;

                    Workbook workbook = new Workbook();
                    workbook.CreateEmptySheets(1);
                    Worksheet sheet = workbook.Worksheets[0];
                    sheet.Name = "貨品庫存";

                    sheet.InsertDataTable(dt查詢結果, true, 1, 1);
                    sheet.AllocatedRange.AutoFitColumns();
                    workbook.SaveToFile(saveFileDialog.FileName, ExcelVersion.Version2016);

                    MessageBox.Show("匯出成功", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }
        }
    }