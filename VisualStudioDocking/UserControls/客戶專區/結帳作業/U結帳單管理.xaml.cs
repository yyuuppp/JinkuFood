using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;

using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;
using static System.Net.WebRequestMethods;

namespace VisualStudioDocking.UserControls.客戶端作業
{
    /// <summary>
    /// Interaction logic for W結帳單管理.xaml
    /// </summary>
    public partial class U結帳單管理 : System.Windows.Controls.UserControl
    {



        private readonly SQLDB mysql = new SQLDB();
        private W結帳單建立 mFrm結帳單建立 = null;

        private DataTable dt客戶名 = null;
        private DataTable dt結帳單 = null;
        private DataTable dt雜項單 = null;
        private DataTable dt倉租 = null;
        private DataTable dt板租 = null;

        private bool 匯出雜項費用 = false;
        private bool 匯出倉儲租賃 = false;
        private bool 匯出棧板租賃 = false;
        private bool 匯出出入庫費用 = false;
        private bool 匯出合約分單 = false;
        private bool 雜項合單 = true;

        private double 稅額;
        private int 總費用板租 = 0;
        private int 總費用倉租 = 0;
        private int 總費用出入庫 = 0;
        private int 總費用雜項 = 0;
        private int 總費用板外租 = 0;
        private int excelRow = 0;

        public U結帳單管理()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                btn已收款.Visibility = MyLogin.authority.Equals("管理員")
                    ? Visibility.Visible
                    : Visibility.Collapsed;

                dt記帳日起.SelectedDate = DateTime.Today.AddDays(-30);
                dt記帳日迄.SelectedDate = DateTime.Today;

                Loading狀態();
                Loading客戶名();
                UpdateGrid結帳單(false);

                //btn修改.IsEnabled = false;
                //btn刪除.IsEnabled = false;
                //btn已收款.IsEnabled = false;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn重新整理_Click(object sender, RoutedEventArgs e)
        {
            UpdateGrid結帳單();
        }

        private void btn搜尋_Click(object sender, RoutedEventArgs e)
        {
            UpdateGrid結帳單(true);
        }

        private void btn建立_Click(object sender, RoutedEventArgs e)
        {
            mFrm結帳單建立 = new W結帳單建立();
            Subscribe結帳單建立();
            mFrm結帳單建立.Show();
        }

        private void Subscribe結帳單建立()
        {
            W結帳單建立.OnClosing w = new W結帳單建立.OnClosing(delegate ()
            {
                try
                {
                    UpdateGrid結帳單(false);
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            });

            mFrm結帳單建立.mInformClosing += w;
        }

        private void Loading狀態()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Values", typeof(string));
            dataTable.Rows.Add(HelpFul_Enum.GetDescript(BILLING_STATUS.PROCESSING));
            dataTable.Rows.Add(HelpFul_Enum.GetDescript(BILLING_STATUS.SOLVED));

            cbo狀態.ItemsSource = dataTable.DefaultView;
            cbo狀態.DisplayMemberPath = "Values";
            cbo狀態.SelectedValuePath = "Values";
            cbo狀態.SelectedIndex = -1;
        }

        private void Loading客戶名()
        {
            dt客戶名 = mysql.GetCustomerInfo();
            DataTable source = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名");

            cbo客戶編號.ItemsSource = source.DefaultView;
            cbo客戶編號.DisplayMemberPath = "客戶編號";
            cbo客戶編號.SelectedValuePath = "客戶編號";
            cbo客戶編號.SelectedIndex = -1;
        }

        private void 清除grid()
        {
            grid倉租結帳.ItemsSource = null;
            grid板租計價.ItemsSource = null;
            grid出入庫計價.ItemsSource = null;
            grid雜項單計價.ItemsSource = null;
        }

        private void UpdateGrid結帳單(bool loadQuery = false)
        {
            清除grid();

            string 狀態 = cbo狀態.SelectedValue?.ToString() ?? "";
            string 客戶編號 = cbo客戶編號.SelectedValue?.ToString() ?? "";

            if (!dt記帳日起.SelectedDate.HasValue || !dt記帳日迄.SelectedDate.HasValue)
            {
                MessageBox.Show("請先選擇記帳日期!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DateTime 記帳日起 = new DateTime(
                dt記帳日起.SelectedDate.Value.Year,
                dt記帳日起.SelectedDate.Value.Month,
                dt記帳日起.SelectedDate.Value.Day, 0, 0, 0);

            DateTime 記帳日迄 = new DateTime(
                dt記帳日迄.SelectedDate.Value.Year,
                dt記帳日迄.SelectedDate.Value.Month,
                dt記帳日迄.SelectedDate.Value.Day, 23, 59, 59);

            if (DateTime.Compare(記帳日迄, 記帳日起) < 0)
            {
                MessageBox.Show("記帳日結束日期少於記帳日開始!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!loadQuery)
            {
                dt結帳單 = mysql.GetBillingList();
            }
            else
            {
                dt結帳單 = mysql.GetBillingList(
                    "",
                    客戶編號,
                    狀態,
                    記帳日起.ToString("yyyy-MM-dd HH:mm:ss"),
                    記帳日迄.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            grid結帳單.ItemsSource = dt結帳單?.DefaultView;

            if (dt結帳單 == null || dt結帳單.Rows.Count <= 0)
            {
                MessageBox.Show("查無資料!", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                btn修改.IsEnabled = false;
                btn刪除.IsEnabled = false;
                btn已收款.IsEnabled = false;
                return;
            }
        }

        private DataRowView GetCurrentRowView()
        {
            return grid結帳單.SelectedItem as DataRowView;
        }

        private static string GetCellString(DataRowView row, string colName)
        {
            if (row == null || !row.DataView.Table.Columns.Contains(colName))
                return "";

            object v = row.Row[colName];
            if (v == null || v is DBNull)
                return "";
            return v.ToString().Trim();
        }

        private static int GetCellInt(DataRowView row, string colName)
        {
            var s = GetCellString(row, colName);
            return int.TryParse(s, out int n) ? n : 0;
        }

        private static bool GetCellBool(DataRowView row, string colName)
        {
            if (row == null || !row.DataView.Table.Columns.Contains(colName))
                return false;

            object v = row.Row[colName];
            if (v == null || v is DBNull)
                return false;
            if (v is bool b) return b;

            return bool.TryParse(v.ToString(), out bool result) && result;
        }

        private void grid結帳單_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var row = GetCurrentRowView();
                if (row == null) return;

                string 結帳單號 = GetCellString(row, "結帳單號");
                string 收款狀態 = GetCellString(row, "收款狀態");

                if (收款狀態.Equals(HelpFul_Enum.GetDescript(BILLING_STATUS.PROCESSING)))
                {
                    btn修改.IsEnabled = true;
                    btn刪除.IsEnabled = true;
                    btn已收款.IsEnabled = true;
                }
                else if (收款狀態.Equals(HelpFul_Enum.GetDescript(BILLING_STATUS.SOLVED)))
                {
                    btn修改.IsEnabled = false;
                    btn刪除.IsEnabled = false;
                    btn已收款.IsEnabled = false;
                }

                dt雜項單 = mysql.GetBillingListDetails_Mis(結帳單號);
                dt板租 = mysql.GetBillingListDetails_PalletRent(結帳單號);
                dt倉租 = mysql.GetBillingListDetails_Rent(結帳單號);

                SettingGrid倉租結帳();
                SettingGrid出入庫計價();
                SettingGrid板租計價();
                SettingGrid雜項單計價();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SettingGrid倉租結帳()
        {
            grid倉租結帳.ItemsSource = dt倉租?.DefaultView;
        }

        private void SettingGrid出入庫計價()
        {
            grid出入庫計價.ItemsSource = dt倉租?.DefaultView;
        }

        private void SettingGrid板租計價()
        {
            grid板租計價.ItemsSource = dt板租?.DefaultView;
        }

        private void SettingGrid雜項單計價()
        {
            grid雜項單計價.ItemsSource = dt雜項單?.DefaultView;
        }

        private void btn修改_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var row = GetCurrentRowView();
                if (row == null)
                {
                    MessageBox.Show("尚未選取結帳單", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string 結帳單號 = GetCellString(row, "結帳單號");
                string 收款狀態 = GetCellString(row, "收款狀態");

                if (收款狀態.Equals(HelpFul_Enum.GetDescript(BILLING_STATUS.SOLVED)))
                {
                    MessageBox.Show("收款狀態為已收款, 不可修改!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                W結帳單建立 f = new W結帳單建立(1, 結帳單號);
                f.ShowDialog();
                UpdateGrid結帳單();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn刪除_Click(object sender, RoutedEventArgs e)
        {
            var row = GetCurrentRowView();
            if (row == null)
            {
                MessageBox.Show("尚未選取結帳單", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string 結帳單號 = GetCellString(row, "結帳單號");
            var result = MessageBox.Show(
                $"確定要刪除此結帳單[{結帳單號}]?",
                "警告!",
                MessageBoxButton.OKCancel,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Cancel)
                return;

            try
            {
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                更新雜項單與棧板租賃單狀態(
                    mysql,
                    結帳單號,
                    MISCELLANEOUE_STATUS.PROCESSING,
                    PALLET_ORDER_STATUS.CREATED);

                mysql.DeleteBillingList(結帳單號);
                mysql.DeleteBillingListDetails_Mis(結帳單號);
                mysql.DeleteBillingListDetails_Rent(結帳單號);
                mysql.DeleteBillingListDetails_PalletRent(結帳單號);
                mysql.DeleteBillingListDetailsRentByContractDetails(結帳單號);

                UpdateGrid結帳單();
                grid結帳單.SelectedItem = null;
                清除grid();

                mysql.CommitTransaction();
            }
            catch (Exception ex)
            {
                mysql.RollbackTransaction();
                LogWriter.ShowErrMsg(ex);
            }
            finally
            {
                mysql.SetTransType(SQLDB.TransactionType.Disabled);
                mysql.Finalize();
                mysql.ReleaseLocationTableLockKey();
            }
        }

        private void btn已收款_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var row = GetCurrentRowView();
                if (row == null)
                {
                    MessageBox.Show("尚未選取結帳單", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string 結帳單號 = GetCellString(row, "結帳單號");
                string 收款狀態 = GetCellString(row, "收款狀態");

                if (收款狀態.Equals(HelpFul_Enum.GetDescript(BILLING_STATUS.SOLVED)))
                {
                    MessageBox.Show("此結帳單已收款", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var result = MessageBox.Show(
                    $"確定將結帳單[{結帳單號}]設為已收款?",
                    "確認",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Cancel)
                    return;

                mysql.UpdateBillingList狀態(結帳單號, HelpFul_Enum.GetDescript(BILLING_STATUS.SOLVED));
                UpdateGrid結帳單();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        //public static void 更新雜項單與棧板租賃單狀態(
        //    SQLDB mysql,
        //    string 結帳單號,
        //    MISCELLANEOUE_STATUS miscStatus,
        //    PALLET_ORDER_STATUS palletStatus)
        //{
        //    DataTable dtMis = mysql.GetBillingListDetails_Mis(結帳單號);
        //    if (dtMis != null)
        //    {
        //        foreach (DataRow row in dtMis.Rows)
        //        {
        //            string 單號 = row.Table.Columns.Contains("單號") ? row["單號"]?.ToString() ?? "" : "";
        //            if (!string.IsNullOrWhiteSpace(單號))
        //            {
        //                mysql.UpdateMiscellaneousListOrders狀態(
        //                    單號,
        //                    HelpFul_Enum.GetDescript(miscStatus));
        //            }
        //        }
        //    }

        //    DataTable dtPallet = mysql.GetBillingListDetails_PalletRent(結帳單號);
        //    if (dtPallet != null)
        //    {
        //        foreach (DataRow row in dtPallet.Rows)
        //        {
        //            string 單號 = row.Table.Columns.Contains("單號") ? row["單號"]?.ToString() ?? "" : "";
        //            if (!string.IsNullOrWhiteSpace(單號))
        //            {
        //                // 依你專案內 SQLDB 實際方法名調整
        //                mysql.UpdatePalletRentalOrderStatus(
        //                    單號,
        //                    HelpFul_Enum.GetDescript(palletStatus));
        //            }
        //        }
        //    }
        //}
        public static void 更新雜項單與棧板租賃單狀態(
            SQLDB mysql,
            string 結帳單號,
            MISCELLANEOUE_STATUS misstatus,
            PALLET_ORDER_STATUS palletstatus)
        {
            if (mysql == null)
                throw new ArgumentNullException(nameof(mysql));

            if (string.IsNullOrWhiteSpace(結帳單號))
                throw new ArgumentException("結帳單號不可為空", nameof(結帳單號));

            // 1. 更新雜項單狀態
            DataTable dtMis = mysql.GetBillingListDetailsMis(結帳單號);
            if (dtMis != null && dtMis.Rows.Count > 0)
            {
                string misStatusText = HelpFul_Enum.GetDescript(misstatus);

                for (int i = 0; i < dtMis.Rows.Count; i++)
                {
                    if (!dtMis.Columns.Contains("雜項單號"))
                        break;

                    string 雜項單號 = dtMis.Rows[i]["雜項單號"]?.ToString()?.Trim() ?? "";

                    if (!string.IsNullOrWhiteSpace(雜項單號))
                    {
                        mysql.UpdateMiscellaneousListOrders狀態(雜項單號, misStatusText);
                    }
                }
            }

            // 2. 取得結帳單主檔資料
            DataTable dtBilling = mysql.GetBillingList(結帳單號);
            if (dtBilling == null || dtBilling.Rows.Count == 0)
                throw new Exception($"查無結帳單資料：{結帳單號}");

            DataRow row = dtBilling.Rows[0];

            string 客戶編號 = row["客戶編號"]?.ToString()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(客戶編號))
                throw new Exception($"結帳單 [{結帳單號}] 的客戶編號為空");

            if (!DateTime.TryParse(row["結帳日起"]?.ToString(), out DateTime dt開始))
                throw new Exception($"結帳單 [{結帳單號}] 的結帳日起無效");

            if (!DateTime.TryParse(row["結帳日迄"]?.ToString(), out DateTime dt結束))
                throw new Exception($"結帳單 [{結帳單號}] 的結帳日迄無效");

            string 結帳日起 = dt開始.ToString("yyyy-MM-dd HH:mm:ss");
            string 結帳日迄 = dt結束.ToString("yyyy-MM-dd HH:mm:ss");

            // 3. 更新棧板租賃狀態
            string palletStatusText = HelpFul_Enum.GetDescript(palletstatus);
            mysql.UpdatePalletRentalOutLog狀態(客戶編號, 結帳日起, 結帳日迄, palletStatusText);
        }
        private void btn匯出_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var row = GetCurrentRowView();
                if (row == null)
                {
                    MessageBox.Show("尚未選取結帳單", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string 結帳單號 = GetCellString(row, "結帳單號");
                string 合約編號 = GetCellString(row, "合約編號");

                if (string.IsNullOrWhiteSpace(合約編號))
                {
                    MessageBox.Show("合約編號為空", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                DataTable dtTmp = mysql.GetContractList(合約編號);
                if (dtTmp == null || dtTmp.Rows.Count <= 0)
                {
                    MessageBox.Show("查無此合約編號", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                object v = dtTmp.Rows[0]["稅額計算方式"];
                if (v != null && !(v is DBNull) && double.TryParse(v.ToString(), out double tmpTax))
                {
                    稅額 = tmpTax;
                }

                W結帳單項目勾選 f = new W結帳單項目勾選();
                bool? dr = f.ShowDialog();
                if (dr != true)
                    return;

                匯出雜項費用 = f.雜項費用;
                匯出倉儲租賃 = f.倉儲租賃;
                匯出棧板租賃 = f.棧板租賃;
                匯出出入庫費用 = f.出入庫費用;
                匯出合約分單 = f.合約明細分單;
                雜項合單 = f.雜項合單;

                if (!雜項合單 && 匯出雜項費用)
                {
                    匯出雜項分單請款單(結帳單號);
                }

                if (!雜項合單)
                {
                    匯出雜項費用 = false;
                    匯出倉租請款單_合單(結帳單號);
                }

                if (雜項合單)
                {
                    匯出倉租請款單_合單(結帳單號);
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        //private void btn匯出日出入明細_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        var row = GetCurrentRowView();
        //        if (row == null)
        //        {
        //            MessageBox.Show("尚未選取結帳單", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
        //            return;
        //        }

        //        string 結帳單號 = GetCellString(row, "結帳單號");
        //        匯出日出入明細(結帳單號);
        //    }
        //    catch (Exception ex)
        //    {
        //        LogWriter.ShowErrMsg(ex);
        //    }
        //}

        private void grid結帳單_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            // 主表先保留全顯示
        }

        private void grid倉租結帳_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            string name = e.PropertyName;

            if (name == "Id" ||
                name == "板租費用" ||
                name == "板租數量" ||
                name == "入庫單價" ||
                name == "出庫單價" ||
                name == "入庫費用" ||
                name == "出庫費用" ||
                name == "入庫次數" ||
                name == "出庫次數" ||
                name == "入庫貨品數量" ||
                name == "出庫貨品數量" ||
                name == "板租單價")
            {
                e.Cancel = true;
            }
        }

        private void grid出入庫計價_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            string name = e.PropertyName;

            if (name == "Id" ||
                name == "貨品數量" ||
                name == "倉租單價" ||
                name == "倉租費用" ||
                name == "板租費用" ||
                name == "板租數量" ||
                name == "倉租數量" ||
                name == "入庫貨品數量" ||
                name == "出庫貨品數量" ||
                name == "板租單價")
            {
                e.Cancel = true;
            }
        }

        private void grid板租計價_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
        }

        private void grid雜項單計價_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
        }

        private void LoadingHeaders(DataTable dtSingle, DataTable dt結帳單, Worksheet sheet, string 合約明細名稱 = "")
        {
            decimal 總倉租費用 = NoRoundBeforeSumFunc(dtSingle, "倉租費用");
            decimal 總入庫費用 = NoRoundBeforeSumFunc(dtSingle, "入庫費用");
            decimal 總出庫費用 = NoRoundBeforeSumFunc(dtSingle, "出庫費用");
            decimal 總板租費用 = NoRoundBeforeSumFunc(dtSingle, "板租費用");
            decimal 總出入庫費用 = 總入庫費用 + 總出庫費用;

            sheet.Range["O5"].Text = DateTime.Parse(dt結帳單.Rows[0]["結帳日起"].ToString()).ToString("yyyy/MM");
            sheet.Range["C5"].Text = dt結帳單.Rows[0]["客戶簡稱"].ToString();

            string 客戶編號 = dt結帳單.Rows[0]["客戶編號"].ToString();
            DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);
            sheet.Range["C6"].Text = dt客戶資料.Rows[0]["電話"].ToString();
            sheet.Range["O6"].Text = dt客戶資料.Rows[0]["傳真"].ToString();
            sheet.Range["C7"].Text = DateTime.Now.ToString();

            sheet.Range["A11"].NumberValue = double.Parse(總倉租費用.ToString());
            sheet.Range["I11"].NumberValue = double.Parse(總板租費用.ToString());
            sheet.Range["D11"].NumberValue = double.Parse(總出入庫費用.ToString());

            sheet.Range["Q11"].Text = "";
            double 總費用 = Decimal.ToDouble(總倉租費用 + 總板租費用 + 總出入庫費用);
            sheet.Range["V11"].NumberValue = Math.Round(總費用);

            sheet.Range["Q12"].NumberValue = Math.Round(總費用 * 稅額);
            sheet.Range["V13"].NumberValue = Math.Round(Math.Round(總費用 * 稅額) + 總費用);
            sheet.Range["D16"].Text = 合約明細名稱;
        }

        private void FillHeader_總費用(Worksheet sheet)
        {
            double 總倉租費用 = sheet.Range["A11"].NumberValue;
            double 總板租費用 = sheet.Range["I11"].NumberValue;
            double 總出入庫費用 = sheet.Range["D11"].NumberValue;
            double 總費用 = 總倉租費用 + 總板租費用 + 總出入庫費用;
            sheet.Range["R11"].NumberValue = Math.Round(總費用);
            sheet.Range["R12"].NumberValue = Math.Round(總費用 * 稅額);
            sheet.Range["R13"].NumberValue = Math.Round(Math.Round(總費用 * 稅額) + 總費用);
        }

        private void FillHeader_總出入庫費用(DataTable dtSingle, DataTable dt結帳單, Worksheet sheet, string 合約明細名稱 = "")
        {
            sheet.Range["O5"].Text = DateTime.Parse(dt結帳單.Rows[0]["結帳日起"].ToString()).ToString("yyyy/MM");
            sheet.Range["C5"].Text = dt結帳單.Rows[0]["客戶簡稱"].ToString();

            string 客戶編號 = dt結帳單.Rows[0]["客戶編號"].ToString();
            DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);
            sheet.Range["C6"].Text = dt客戶資料.Rows[0]["電話"].ToString();
            sheet.Range["O6"].Text = dt客戶資料.Rows[0]["傳真"].ToString();
            sheet.Range["C7"].Text = DateTime.Now.ToString();

            decimal 總入庫費用 = NoRoundBeforeSumFunc(dtSingle, "入庫費用");
            decimal 總出庫費用 = NoRoundBeforeSumFunc(dtSingle, "出庫費用");
            decimal 總出入庫費用 = 總入庫費用 + 總出庫費用;

            sheet.Range["D11"].NumberValue = double.Parse(總出入庫費用.ToString());
        }

        private void FillHeader_雜項請款單(DataTable dtList, DataTable dt結帳單, Worksheet sheet, string 合約明細名稱 = "")
        {
            sheet.Range["O5"].Text = DateTime.Parse(dt結帳單.Rows[0]["結帳日起"].ToString()).ToString("yyyy/MM");
            sheet.Range["C5"].Text = dt結帳單.Rows[0]["客戶簡稱"].ToString();

            string 客戶編號 = dt結帳單.Rows[0]["客戶編號"].ToString();
            DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);
            sheet.Range["C6"].Text = dt客戶資料.Rows[0]["電話"].ToString();
            sheet.Range["O6"].Text = dt客戶資料.Rows[0]["傳真"].ToString();
            sheet.Range["C7"].Text = DateTime.Now.ToString();

            decimal 雜項總費用 = NoRoundBeforeSumFunc(dtList, "總金額");
            sheet.Range["M11"].NumberValue = Math.Round(double.Parse(雜項總費用.ToString()));
        }

        private void FillHeader_板租(DataTable dtSingle, DataTable dt結帳單, Worksheet sheet, string 合約明細名稱 = "")
        {
            sheet.Range["O5"].Text = DateTime.Parse(dt結帳單.Rows[0]["結帳日起"].ToString()).ToString("yyyy/MM");
            sheet.Range["C5"].Text = dt結帳單.Rows[0]["客戶簡稱"].ToString();

            string 客戶編號 = dt結帳單.Rows[0]["客戶編號"].ToString();
            DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);
            sheet.Range["C6"].Text = dt客戶資料.Rows[0]["電話"].ToString();
            sheet.Range["O6"].Text = dt客戶資料.Rows[0]["傳真"].ToString();
            sheet.Range["C7"].Text = DateTime.Now.ToString();

            decimal 總板租費用 = NoRoundBeforeSumFunc(dtSingle, "板租費用");
            sheet.Range["I11"].NumberValue = double.Parse(總板租費用.ToString());
        }

        private void FillHeader_No板租(DataTable dt結帳單, Worksheet sheet, string 合約明細名稱 = "")
        {
            sheet.Range["O5"].Text = DateTime.Parse(dt結帳單.Rows[0]["結帳日起"].ToString()).ToString("yyyy/MM");
            sheet.Range["C5"].Text = dt結帳單.Rows[0]["客戶簡稱"].ToString();

            string 客戶編號 = dt結帳單.Rows[0]["客戶編號"].ToString();
            DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);
            sheet.Range["C6"].Text = dt客戶資料.Rows[0]["電話"].ToString();
            sheet.Range["O6"].Text = dt客戶資料.Rows[0]["傳真"].ToString();
            sheet.Range["C7"].Text = DateTime.Now.ToString();

            sheet.Range["J10"].Text = "擁有權轉移折抵";
            sheet.Range["I11"].Text = "-";
        }

        private void FillHeader_倉租(DataTable dtSingle, DataTable dt結帳單, Worksheet sheet, string 合約明細名稱 = "")
        {
            decimal 總倉租費用 = NoRoundBeforeSumFunc(dtSingle, "倉租費用");

            sheet.Range["O5"].Text = DateTime.Parse(dt結帳單.Rows[0]["結帳日起"].ToString()).ToString("yyyy/MM");
            sheet.Range["C5"].Text = dt結帳單.Rows[0]["客戶簡稱"].ToString();

            string 客戶編號 = dt結帳單.Rows[0]["客戶編號"].ToString();
            DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);
            sheet.Range["C6"].Text = dt客戶資料.Rows[0]["電話"].ToString();
            sheet.Range["O6"].Text = dt客戶資料.Rows[0]["傳真"].ToString();
            sheet.Range["C7"].Text = DateTime.Now.ToString();

            sheet.Range["A11"].NumberValue = double.Parse(總倉租費用.ToString());
        }

        private void ModifyHeader(Worksheet sheet)
        {
            if (匯出倉儲租賃) sheet.Range["A11"].NumberValue = double.Parse(總費用倉租.ToString());
            if (匯出棧板租賃) sheet.Range["I11"].NumberValue = double.Parse(總費用板租.ToString());
            if (匯出出入庫費用) sheet.Range["D11"].NumberValue = double.Parse(總費用出入庫.ToString());
            if (匯出雜項費用) sheet.Range["M11"].NumberValue = double.Parse(總費用雜項.ToString());

            sheet.Range["Q11"].Text = "";
            sheet.Range["R11"].NumberValue = double.Parse((總費用倉租 + 總費用板租 + 總費用出入庫 + 總費用雜項).ToString());

            double 總費用 = 總費用倉租 + 總費用板租 + 總費用出入庫 + 總費用雜項;
            sheet.Range["R11"].NumberValue = Math.Round(總費用);
            sheet.Range["R12"].NumberValue = Math.Round(總費用 * 稅額);
            sheet.Range["R13"].NumberValue = Math.Round(Math.Round(總費用 * 稅額) + 總費用);
        }

        private void Loading上期結存(Worksheet sheet, DataTable dtT, int row_num)
        {
            if (dtT.Rows.Count <= 0)
            {
                sheet.Range["L" + row_num].NumberValue = 0;
                sheet.Range["M" + row_num].NumberValue = 0;
                sheet.Range["M" + row_num + ":N" + row_num].Merge();
            }
            else
            {
                object obj = dtT.Compute("SUM(倉租數量)", string.Empty);
                int cumulated結存倉租儲位數量 = obj == DBNull.Value ? 0 : Convert.ToInt32(obj);

                obj = dtT.Compute("SUM(貨品數量)", string.Empty);
                int cumulated結存貨品數量 = obj == DBNull.Value ? 0 : Convert.ToInt32(obj);

                sheet.Range["L" + row_num].NumberValue = cumulated結存倉租儲位數量;
                sheet.Range["M" + row_num].NumberValue = cumulated結存貨品數量;
            }
        }

        private void Loading棧板內租(Worksheet sheet, DataTable dtSingle, int excelRow)
        {
            double 小計 = 0;

            dtSingle.DefaultView.Sort = "記帳日期 ASC";
            DataTable dtTmp = dtSingle.DefaultView.ToTable();
            dtSingle = dtTmp;

            DataTable dtDistinct = dtSingle.DefaultView.ToTable(true, "記帳日期");

            for (int i = 0; i < dtDistinct.Rows.Count; i++)
            {
                DataTable dtT = dtSingle.Select("記帳日期='" + dtDistinct.Rows[i]["記帳日期"].ToString() + "'").CopyToDataTable();

                object obj = dtT.Compute("SUM(結存總租賃板數)", string.Empty);
                int 板租數量 = obj == DBNull.Value ? 0 : Convert.ToInt32(obj);

                double 板租單價 = double.Parse(dtT.Rows[0]["板租單價"].ToString());

                object obj2 = dtT.Compute("SUM(板租費用)", string.Empty);
                double 板租費用 = obj2 == DBNull.Value ? 0 : Convert.ToDouble(obj2);

                object obj3 = dtT.Compute("SUM(當日外租板數)", string.Empty);
                double 當日外租板數 = obj3 == DBNull.Value ? 0 : Convert.ToDouble(obj3);

                object obj4 = dtT.Compute("SUM(當日歸還板數)", string.Empty);
                double 當日歸還板數 = obj4 == DBNull.Value ? 0 : Convert.ToDouble(obj4);

                double 上期結存 = 板租數量 - (當日外租板數 - 當日歸還板數);

                int lastColumn = sheet.LastColumn;
                int firstColumn = sheet.FirstColumn;
                sheet.InsertRow(excelRow + 1, 1);

                CellRange originDataRang = sheet.Range[excelRow, firstColumn, excelRow, lastColumn];
                CellRange targetDataRang = sheet.Range[excelRow + 1, firstColumn, excelRow + 1, lastColumn];
                sheet.Copy(originDataRang, targetDataRang, true);
                targetDataRang.Clear(ExcelClearOptions.ClearContent);

                sheet.Range["B" + excelRow].Text = DateTime.Parse(dtDistinct.Rows[i]["記帳日期"].ToString()).ToString("yyyy/MM/dd");
                sheet.Range["E" + excelRow].NumberValue = 上期結存;
                sheet.Range["H" + excelRow].NumberValue = 當日外租板數;
                sheet.Range["L" + excelRow].NumberValue = 當日歸還板數;
                sheet.Range["O" + excelRow].NumberValue = 板租數量;
                sheet.Range["Q" + excelRow].NumberValue = 板租單價;
                sheet.Range["R" + excelRow].NumberValue = Math.Round(板租費用);

                總費用板租 += (int)Math.Round(板租費用);
                小計 += sheet.Range["R" + excelRow].NumberValue;
                sheet.Range["M" + excelRow + ":N" + excelRow].Merge();

                excelRow = excelRow + 1;
            }

            excelRow = excelRow + 2;
            sheet.Range["R" + excelRow].NumberValue = 小計;
        }

        private int Loading倉租資料(Worksheet sheet, DataTable dtSingle, int excelRow)
        {
            double 小計 = 0;
            if (MyStaticValues.login_公司別 == 登入公司別.GinXian)
            {
                sheet.Range["Q" + (excelRow - 2)].Text = "";
            }

            for (int j = 0; j < dtSingle.Rows.Count; j++)
            {
                int lastColumn = sheet.LastColumn;
                int firstColumn = sheet.FirstColumn;
                sheet.InsertRow(excelRow + 1, 1);

                CellRange originDataRang = sheet.Range[excelRow, firstColumn, excelRow, lastColumn];
                CellRange targetDataRang = sheet.Range[excelRow + 1, firstColumn, excelRow + 1, lastColumn];
                sheet.Copy(originDataRang, targetDataRang, true);
                targetDataRang.Clear(ExcelClearOptions.ClearContent);

                sheet.Range["B" + excelRow].Text = DateTime.Parse(dtSingle.Rows[j]["記帳日期"].ToString()).ToString("yyyy/MM/dd");
                sheet.Range["D" + excelRow].NumberValue = double.Parse(dtSingle.Rows[j]["入庫板數"].ToString());
                sheet.Range["F" + excelRow].NumberValue = double.Parse(dtSingle.Rows[j]["入庫貨品數量"].ToString());
                sheet.Range["H" + excelRow].NumberValue = double.Parse(dtSingle.Rows[j]["出庫板數"].ToString());
                sheet.Range["J" + excelRow].NumberValue = double.Parse(dtSingle.Rows[j]["出庫貨品數量"].ToString());
                sheet.Range["L" + excelRow].NumberValue = double.Parse(dtSingle.Rows[j]["倉租數量"].ToString());
                sheet.Range["M" + excelRow].NumberValue = double.Parse(dtSingle.Rows[j]["貨品數量"].ToString());
                sheet.Range["O" + excelRow].NumberValue = double.Parse(dtSingle.Rows[j]["倉租單價"].ToString());

                if (MyStaticValues.login_公司別 != 登入公司別.GinXian)
                    sheet.Range["Q" + excelRow].NumberValue = double.Parse(dtSingle.Rows[j]["出庫板數半"].ToString());

                sheet.Range["R" + excelRow].NumberValue = Math.Round(
                    double.Parse(dtSingle.Rows[j]["倉租費用"].ToString()),
                    MidpointRounding.AwayFromZero);

                總費用倉租 += (int)Math.Round(double.Parse(dtSingle.Rows[j]["倉租費用"].ToString()));
                小計 += sheet.Range["R" + excelRow].NumberValue;
                sheet.Range["M" + excelRow + ":N" + excelRow].Merge();

                excelRow = excelRow + 1;
            }

            excelRow = excelRow + 2;
            sheet.Range["R" + excelRow].NumberValue = 小計;
            return excelRow;
        }

        private int Loading出入庫資料(Worksheet sheet, DataTable dtSingle, int excelRow)
        {
            double 小計 = 0;

            dtSingle.DefaultView.Sort = "記帳日期 ASC";
            DataTable dtTmp = dtSingle.DefaultView.ToTable();
            dtSingle = dtTmp;

            for (int j = 0; j < dtSingle.Rows.Count; j++)
            {
                int 入庫次數 = int.Parse(dtSingle.Rows[j]["入庫次數"].ToString());
                int 出庫次數 = int.Parse(dtSingle.Rows[j]["出庫次數"].ToString());

                if (入庫次數 == 0 && 出庫次數 == 0)
                    continue;

                int lastColumn = sheet.LastColumn;
                int firstColumn = sheet.FirstColumn;
                sheet.InsertRow(excelRow + 1, 1);

                CellRange originDataRang = sheet.Range[excelRow, firstColumn, excelRow, lastColumn];
                CellRange targetDataRang = sheet.Range[excelRow + 1, firstColumn, excelRow + 1, lastColumn];
                sheet.Copy(originDataRang, targetDataRang, true);
                targetDataRang.Clear(ExcelClearOptions.ClearContent);

                sheet.Range["B" + excelRow].Text = DateTime.Parse(dtSingle.Rows[j]["記帳日期"].ToString()).ToString("yyyy/MM/dd");
                sheet.Range["D" + excelRow].NumberValue = int.Parse(dtSingle.Rows[j]["入庫次數"].ToString());
                sheet.Range["H" + excelRow].NumberValue = double.Parse(dtSingle.Rows[j]["入庫單價"].ToString());
                sheet.Range["L" + excelRow].NumberValue = int.Parse(dtSingle.Rows[j]["出庫次數"].ToString());
                sheet.Range["O" + excelRow].NumberValue = double.Parse(dtSingle.Rows[j]["出庫單價"].ToString());
                sheet.Range["R" + excelRow].NumberValue =
                    Math.Round(double.Parse(dtSingle.Rows[j]["入庫費用"].ToString()) +
                               double.Parse(dtSingle.Rows[j]["出庫費用"].ToString()));

                總費用出入庫 += (int)Math.Round(
                    double.Parse(dtSingle.Rows[j]["入庫費用"].ToString()) +
                    double.Parse(dtSingle.Rows[j]["出庫費用"].ToString()));

                小計 += sheet.Range["R" + excelRow].NumberValue;
                excelRow = excelRow + 1;
            }

            sheet.Range["R" + (excelRow + 2)].NumberValue = 小計;
            return excelRow + 2;
        }

        private void Loading雜項費用(DataTable dtList, Worksheet sheet, int excelRow)
        {
            dtList.DefaultView.Sort = "記帳日期 ASC";
            DataTable dtTmp = dtList.DefaultView.ToTable();
            dtList = dtTmp;

            for (int i = 0; i < dtList.Rows.Count; i++)
            {
                int lastColumn = sheet.LastColumn;
                int firstColumn = sheet.FirstColumn;
                sheet.InsertRow(excelRow + 1, 1);

                CellRange originDataRang = sheet.Range[excelRow, firstColumn, excelRow, lastColumn];
                CellRange targetDataRang = sheet.Range[excelRow + 1, firstColumn, excelRow + 1, lastColumn];
                sheet.Copy(originDataRang, targetDataRang, true);
                targetDataRang.Clear(ExcelClearOptions.ClearContent);

                sheet.Range["B" + excelRow].Text = DateTime.Parse(dtList.Rows[i]["記帳日期"].ToString()).ToString("yyyy/MM/dd");
                sheet.Range["D" + excelRow].Text = dtList.Rows[i]["雜項名稱"].ToString();
                sheet.Range["D" + excelRow].AutoFitColumns();

                sheet.Range["J" + excelRow].NumberValue = double.Parse(dtList.Rows[i]["單價"].ToString());
                sheet.Range["Q" + excelRow].NumberValue = double.Parse(dtList.Rows[i]["數量"].ToString());

                sheet.Range["D" + excelRow + ":H" + excelRow].Merge();
                sheet.Range["D" + excelRow + ":H" + excelRow].Style.HorizontalAlignment = HorizontalAlignType.Left;
                sheet.Range["J" + excelRow + ":M" + excelRow].Merge();
                sheet.Range["J" + excelRow + ":M" + excelRow].Style.HorizontalAlignment = HorizontalAlignType.Right;

                sheet.Range["R" + excelRow].NumberValue = double.Parse(dtList.Rows[i]["總金額"].ToString());
                總費用雜項 += (int)Math.Round(double.Parse(dtList.Rows[i]["總金額"].ToString()));

                excelRow = excelRow + 1;
            }

            sheet.Range["R" + (excelRow + 2)].NumberValue = 總費用雜項;
        }

        private void CopyRange(int firstRow, int lastRow, int firstColumn, int lastColumn, Worksheet srcSheet, Worksheet worksheet)
        {
            int copyRows = lastRow - firstRow + 1;
            worksheet.InsertRow(lastRow + 1, copyRows);

            CellRange originDataRang = srcSheet.Range[firstRow, firstColumn, lastRow, lastColumn];
            CellRange targetDataRang = worksheet.Range[lastRow + 1, firstColumn, lastRow + 1, lastColumn];
            worksheet.Copy(originDataRang, targetDataRang, true);
        }

        private void FillHeader(Worksheet sheet, string 結帳單號)
        {
            if (MyStaticValues.login_公司別 == 登入公司別.TsunChuA)
            {
                sheet.Range["I1"].Text = "昌祝實業有限公司 A倉";
                sheet.Range["I2"].Text = "TEL:04-8893666   FAX:04-8890700";
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.TsunChuB)
            {
                sheet.Range["I1"].Text = "昌祝實業有限公司 B倉";
                sheet.Range["I2"].Text = "TEL:04-8893666   FAX:04-8890600";
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.TsunChuC)
            {
                sheet.Range["I1"].Text = "昌祝實業有限公司 C倉";
                sheet.Range["I2"].Text = "TEL:04-8893666   FAX:04-8890500";
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.GinXian)
            {
                sheet.Range["I1"].Text = "盈榮冷凍實業有限公司";
                sheet.Range["I2"].Text = "TEL:(05)3702-906 ";
            }

            DataTable dt結帳單 = mysql.GetBillingList(結帳單號);

            sheet.Range["O5"].Text = DateTime.Parse(dt結帳單.Rows[0]["結帳日起"].ToString()).ToString("yyyy/MM");
            sheet.Range["C5"].Text = dt結帳單.Rows[0]["客戶簡稱"].ToString();

            string 客戶編號 = dt結帳單.Rows[0]["客戶編號"].ToString();
            DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);

            sheet.Range["C6"].Text = dt客戶資料.Rows[0]["電話"].ToString();
            sheet.Range["O6"].Text = dt客戶資料.Rows[0]["傳真"].ToString();
            sheet.Range["C7"].Text = DateTime.Now.ToString();
        }

        private decimal NoRoundBeforeSumFunc(DataTable dt, string colName)
        {
            decimal fee = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string t = dt.Rows[i][colName].ToString();
                fee += decimal.Parse(t);
            }
            return fee;
        }

        private double SafeDouble(object value)
        {
            if (value == null || value is DBNull) return 0;
            return double.TryParse(value.ToString(), out double result) ? result : 0;
        }

        private void 匯出倉租請款單_合單(string 結帳單號)
        {
            try
            {
                DataTable dt結帳單 = mysql.GetBillingList(結帳單號);
                string pth收帳單範本 = mysql.GetEnvFolderPath() + SQLDB.請款單檔案名稱;

                DataTable dtList = mysql.GetBillingListDetailsRentByContractDetails(結帳單號);
                DataTable dtListDetailName = dtList.DefaultView.ToTable(true, "合約編號", "合約明細名稱");

                Workbook workbook = new Workbook();
                workbook.LoadFromFile(pth收帳單範本);
                Worksheet sheet = workbook.Worksheets[0];

                DataTable dtList雜項單 = mysql.GetBillingListDetailsMis(結帳單號);
                DataTable dtList板租單 = mysql.GetBillingListDetails_PalletRent(結帳單號);

                FillHeader(sheet, 結帳單號);

                if (匯出棧板租賃 == false)
                    FillHeader_No板租(dt結帳單, sheet, "");

                int firstRow = 16;
                excelRow = firstRow;

                總費用板租 = 0;
                總費用倉租 = 0;
                總費用出入庫 = 0;
                總費用雜項 = 0;
                總費用板外租 = 0;

                {
                    int idx倉儲租賃 = -1;
                    for (int row = excelRow; row < sheet.LastRow; row++)
                    {
                        if (sheet.Range["J" + row].Text == null) continue;
                        if (sheet.Range["J" + row].Text.Contains("倉儲")) { idx倉儲租賃 = row; break; }
                    }

                    if (匯出倉儲租賃)
                    {
                        for (int i = 0; i < dtListDetailName.Rows.Count; i++)
                        {
                            CopyRange(firstRow, firstRow + 6, 1, 25, sheet, sheet);

                            string 合約編號 = dtListDetailName.Rows[i]["合約編號"].ToString();
                            string 合約明細名稱 = dtListDetailName.Rows[i]["合約明細名稱"].ToString();
                            DataTable dtSingle = dtList.Select("合約編號='" + 合約編號 + "' AND 合約明細名稱='" + 合約明細名稱 + "'", "記帳日期 ASC").CopyToDataTable();

                            sheet.Range["D" + firstRow].Text = "合約編號:" + 合約編號 + ",合約明細名稱:" + 合約明細名稱;

                            DateTime t = DateTime.Parse(dt結帳單.Rows[0]["結帳日起"].ToString());
                            string 客戶編號 = dt結帳單.Rows[0]["客戶編號"].ToString();
                            DataTable dtT = mysql.GetStorageStatistics(客戶編號, 合約編號, 合約明細名稱, "", t.AddDays(-1), t.AddDays(-1));

                            int idx上期結存 = -1;
                            for (int row = firstRow; row < sheet.LastRow; row++)
                            {
                                if (sheet.Range["B" + row].Text == null) continue;
                                if (sheet.Range["B" + row].Text.Equals("上期結存")) { idx上期結存 = row; break; }
                            }

                            Loading上期結存(sheet, dtT, idx上期結存);
                            excelRow = Loading倉租資料(sheet, dtSingle, idx上期結存 + 1);
                            firstRow = excelRow + 1;
                        }

                        CellRange rang = sheet.Range[firstRow, 1, firstRow + 6, 25];
                        sheet.DeleteRange(rang, DeleteOption.MoveUp);
                    }
                    else
                    {
                        for (int i = idx倉儲租賃 + 5; i >= idx倉儲租賃; i--)
                            sheet.DeleteRow(i);
                    }
                }

                {
                    int idx入出庫費用 = -1;
                    for (int row = excelRow; row < sheet.LastRow; row++)
                    {
                        if (sheet.Range["J" + row].Text == null) continue;
                        if (sheet.Range["J" + row].Text.Contains("入出庫費用")) { idx入出庫費用 = row; break; }
                    }

                    if (匯出出入庫費用) excelRow = Loading出入庫資料(sheet, dtList, idx入出庫費用 + 3);
                    else
                    {
                        for (int i = idx入出庫費用 + 5; i >= idx入出庫費用; i--)
                            sheet.DeleteRow(i);
                    }
                }

                {
                    int idx板租 = -1;
                    for (int row = excelRow; row < sheet.LastRow; row++)
                    {
                        if (sheet.Range["J" + row].Text == null) continue;
                        if (sheet.Range["J" + row].Text.Contains("板租")) { idx板租 = row; break; }
                    }

                    if (匯出棧板租賃) Loading棧板內租(sheet, dtList板租單, idx板租 + 3);
                    else
                    {
                        for (int i = idx板租 + 5; i >= idx板租; i--)
                            sheet.DeleteRow(i);
                    }
                }

                {
                    int idx雜項費用 = -1;
                    for (int row = excelRow; row < sheet.LastRow; row++)
                    {
                        if (sheet.Range["J" + row].Text == null) continue;
                        if (sheet.Range["J" + row].Text.Contains("雜項費用")) { idx雜項費用 = row; break; }
                    }

                    if (匯出雜項費用) Loading雜項費用(dtList雜項單, sheet, idx雜項費用 + 3);
                    else
                    {
                        for (int i = idx雜項費用 + 5; i >= idx雜項費用; i--)
                            sheet.DeleteRow(i);
                    }
                }

                ModifyHeader(sheet);

                string saveFile = mysql.GetEnvFolderPath() + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + 結帳單號 + ".xlsx";
                workbook.SaveToFile(saveFile, ExcelVersion.Version2016);
                Process.Start(saveFile);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void 匯出雜項分單請款單(string 結帳單號)
        {
            try
            {
                DataTable dt結帳單 = mysql.GetBillingList(結帳單號);
                string pth收帳單範本 = mysql.GetEnvFolderPath() + SQLDB.請款單檔案名稱;

                DataTable dtList雜項單 = mysql.GetBillingListDetailsMis(結帳單號);
                if (dtList雜項單 == null || dtList雜項單.Rows.Count <= 0)
                {
                    MessageBox.Show("查無雜項資料", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                string 客戶編號 = dt結帳單.Rows[0]["客戶編號"].ToString();
                DataTable dtDistinct = dtList雜項單.DefaultView.ToTable(true, "雜項名稱");

                for (int i = 0; i < dtDistinct.Rows.Count; i++)
                {
                    string 雜項名稱 = dtDistinct.Rows[i]["雜項名稱"].ToString();
                    DataRow[] rows = dtList雜項單.Select("雜項名稱='" + 雜項名稱.Replace("'", "''") + "'", "記帳日期 ASC");
                    if (rows.Length <= 0) continue;

                    DataTable dtSingle = rows.CopyToDataTable();

                    Workbook workbook = new Workbook();
                    workbook.LoadFromFile(pth收帳單範本);
                    Worksheet sheet = workbook.Worksheets[0];

                    FillHeader(sheet, 結帳單號);
                    FillHeader_雜項請款單(dtSingle, dt結帳單, sheet, 雜項名稱);

                    總費用雜項 = 0;
                    Loading雜項費用(dtSingle, sheet, 19);

                    string saveFile = mysql.GetEnvFolderPath()
                        + DateTime.Now.ToString("yyyyMMddHHmmss")
                        + "-" + 客戶編號
                        + "-" + 雜項名稱
                        + "-雜項.xlsx";

                    workbook.SaveToFile(saveFile, ExcelVersion.Version2016);
                    Process.Start(saveFile);
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

       
        private void btn匯出日出入明細_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataRowView row = grid結帳單.SelectedItem as DataRowView;

                if (row == null)
                {
                    MessageBox.Show("尚未選取結帳單", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string 結帳單號 = row["結帳單號"]?.ToString() ?? "";
                string 客戶編號 = row["客戶編號"]?.ToString() ?? "";
                string 結帳日起Text = row["結帳日起"]?.ToString() ?? "";
                string 結帳日迄Text = row["結帳日迄"]?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(結帳單號))
                {
                    MessageBox.Show("結帳單號為空", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(客戶編號))
                {
                    MessageBox.Show("客戶編號為空", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!DateTime.TryParse(結帳日起Text, out DateTime 記帳日起))
                {
                    MessageBox.Show("結帳日起格式錯誤", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!DateTime.TryParse(結帳日迄Text, out DateTime 記帳日迄))
                {
                    MessageBox.Show("結帳日迄格式錯誤", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                DataTable dt出入庫統計 = mysql.GetStorageStatisticsGroupBy物料(
                    客戶編號,
                    "",
                    "",
                    "",
                    記帳日起,
                    記帳日迄);

                string 記帳日起迄 = 記帳日起.ToString("yyyy/MM/dd") + "~" + 記帳日迄.ToString("yyyy/MM/dd");

                U日出入明細.產生日出入明細(
                    客戶編號,
                    dt出入庫統計,
                    mysql,
                    記帳日起迄,
                    0);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        
        //try
        //{
        //    DataTable dt結帳單 = mysql.GetBillingList(結帳單號);
        //    DataTable dtList = mysql.GetBillingListDetailsRentByContractDetails(結帳單號);

        //    if (dtList == null || dtList.Rows.Count <= 0)
        //    {
        //        MessageBox.Show("查無日出入明細資料", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        //        return;
        //    }

        //    Workbook workbook = new Workbook();
        //    Worksheet sheet = workbook.Worksheets[0];
        //    sheet.Name = "日出入明細";

        //    sheet.Range["A1"].Text = "結帳單號";
        //    sheet.Range["B1"].Text = 結帳單號;
        //    sheet.Range["A2"].Text = "客戶編號";
        //    sheet.Range["B2"].Text = dt結帳單.Rows[0]["客戶編號"].ToString();
        //    sheet.Range["A3"].Text = "客戶簡稱";
        //    sheet.Range["B3"].Text = dt結帳單.Rows[0]["客戶簡稱"].ToString();
        //    sheet.Range["A4"].Text = "結帳區間";
        //    sheet.Range["B4"].Text =
        //        DateTime.Parse(dt結帳單.Rows[0]["結帳日起"].ToString()).ToString("yyyy/MM/dd")
        //        + " ~ " +
        //        DateTime.Parse(dt結帳單.Rows[0]["結帳日迄"].ToString()).ToString("yyyy/MM/dd");

        //    int row = 6;
        //    string[] cols =
        //    {
        //        "記帳日期", "合約編號", "合約明細名稱", "物料編號", "物料名稱",
        //        "入庫次數", "出庫次數", "入庫板數", "出庫板數",
        //        "入庫貨品數量", "出庫貨品數量", "入庫單價", "出庫單價",
        //        "入庫費用", "出庫費用"
        //    };

        //    for (int i = 0; i < cols.Length; i++)
        //        sheet.Range[row, i + 1].Text = cols[i];

        //    dtList.DefaultView.Sort = "記帳日期 ASC";
        //    dtList = dtList.DefaultView.ToTable();
        //    row++;

        //    for (int i = 0; i < dtList.Rows.Count; i++, row++)
        //    {
        //        sheet.Range[row, 1].Text = DateTime.Parse(dtList.Rows[i]["記帳日期"].ToString()).ToString("yyyy/MM/dd");
        //        sheet.Range[row, 2].Text = dtList.Rows[i]["合約編號"].ToString();
        //        sheet.Range[row, 3].Text = dtList.Rows[i]["合約明細名稱"].ToString();
        //        sheet.Range[row, 4].Text = dtList.Rows[i]["物料編號"].ToString();
        //        sheet.Range[row, 5].Text = dtList.Rows[i]["物料名稱"].ToString();
        //        sheet.Range[row, 6].NumberValue = SafeDouble(dtList.Rows[i]["入庫次數"]);
        //        sheet.Range[row, 7].NumberValue = SafeDouble(dtList.Rows[i]["出庫次數"]);
        //        sheet.Range[row, 8].NumberValue = SafeDouble(dtList.Rows[i]["入庫板數"]);
        //        sheet.Range[row, 9].NumberValue = SafeDouble(dtList.Rows[i]["出庫板數"]);
        //        sheet.Range[row, 10].NumberValue = SafeDouble(dtList.Rows[i]["入庫貨品數量"]);
        //        sheet.Range[row, 11].NumberValue = SafeDouble(dtList.Rows[i]["出庫貨品數量"]);
        //        sheet.Range[row, 12].NumberValue = SafeDouble(dtList.Rows[i]["入庫單價"]);
        //        sheet.Range[row, 13].NumberValue = SafeDouble(dtList.Rows[i]["出庫單價"]);
        //        sheet.Range[row, 14].NumberValue = SafeDouble(dtList.Rows[i]["入庫費用"]);
        //        sheet.Range[row, 15].NumberValue = SafeDouble(dtList.Rows[i]["出庫費用"]);
        //    }

        //    sheet.AllocatedRange.AutoFitColumns();

        //    string saveFile = mysql.GetEnvFolderPath()
        //        + DateTime.Now.ToString("yyyyMMddHHmmss")
        //        + "-" + 結帳單號
        //        + "-日出入明細.xlsx";

        //    workbook.SaveToFile(saveFile, ExcelVersion.Version2016);
        //    Process.Start(saveFile);
        //}
        //catch (Exception ex)
        //{
        //    LogWriter.ShowErrMsg(ex);
        //}
    }
    }
}