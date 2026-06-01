using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls.客戶端作業
{
    /// <summary>
    /// Interaction logic for W結帳單建立.xaml
    /// </summary>
    public partial class W結帳單建立 : Window
    {
 
 
 
   
            public delegate void OnClosing();
            public event OnClosing mInformClosing;

            private readonly SQLDB mysql = new SQLDB();

            private DataTable dt倉租 = null;
            private DataTable dt板租 = null;
            private DataTable dt客戶名 = null;
            private DataTable dt合約 = null;
            private DataTable dt雜項單 = null;
            private DataTable dt合約編號 = null;

            private int mode = 0;   // 1:修改 0:新創
            private string 結帳單號 = "";

            private DateTime new記帳日起;
            private DateTime new記帳日迄;

            private decimal 總倉租 = 0;
            private decimal 總入庫費用 = 0;
            private decimal 總出庫費用 = 0;
            private decimal 總板租費用 = 0;
            private decimal 總雜項費用 = 0;
            private decimal 總金額 = 0;

            private bool cancled = false;

            private string _執行用_結帳單號 = "";
            private string _執行用_結帳日起 = "";
            private string _執行用_結帳日迄 = "";
            private string _執行用_客戶編號 = "";
            private string _執行用_客戶簡稱 = "";
            private string _執行用_合約編號 = "";
            private string _執行用_貨幣編號 = "";
            private string _執行用_發票號碼 = "";
            private string _執行用_收款狀態 = "";
            private string _執行用_備註 = "";

            public W結帳單建立(int mode = 0, string 結帳單號 = "")
            {
                InitializeComponent();
                this.mode = mode;
                this.結帳單號 = 結帳單號;
            }

            private void Window_Loaded(object sender, RoutedEventArgs e)
            {
                try
                {
                    if (mode == 1)
                    {
                        this.Title = "結帳單修改";
                        txt結帳單編號.Text = 結帳單號;
                        txt結帳單編號.IsReadOnly = true;
                        txt結帳單編號.IsEnabled = false;

                        DataTable dt結帳單 = mysql.GetBillingList(結帳單號);

                        Loading客戶名();
                        Loading狀態();

                        if (dt結帳單.Rows.Count > 0)
                        {
                            dt記帳日起.SelectedDate = DateTime.Parse(dt結帳單.Rows[0]["結帳日起"].ToString());
                            dt記帳日迄.SelectedDate = DateTime.Parse(dt結帳單.Rows[0]["結帳日迄"].ToString());

                            string 客戶編號 = dt結帳單.Rows[0]["客戶編號"].ToString();
                            string 合約編號 = dt結帳單.Rows[0]["合約編號"].ToString();
                            string 貨幣編號 = dt結帳單.Rows[0]["貨幣編號"].ToString();
                            string 發票號碼 = dt結帳單.Rows[0]["發票號碼"].ToString();
                            string 收款狀態 = dt結帳單.Rows[0]["收款狀態"].ToString();
                            string _總金額 = dt結帳單.Rows[0]["總金額"].ToString();
                            string 備註 = dt結帳單.Rows[0]["備註"].ToString();

                            cbo客戶編號.SelectedValue = 客戶編號;
                            Loading合約編號();
                            cbo合約編號.Text = 合約編號;
                            cbo貨幣名稱.Text = 貨幣編號;
                            txt發票號碼.Text = 發票號碼;
                            cbo狀態.Text = 收款狀態;
                            txt總金額.Text = _總金額;
                            txt備註.Text = 備註;

                            if (mode == 1)
                            {
                                cbo狀態.IsEnabled = false;

                                if (cbo狀態.Text == HelpFul_Enum.GetDescript(BILLING_STATUS.SOLVED))
                                {
                                    cbo客戶編號.IsEnabled = false;
                                    cbo合約編號.IsEnabled = false;
                                    cbo貨幣名稱.IsEnabled = false;
                                    dt記帳日起.IsEnabled = false;
                                    dt記帳日迄.IsEnabled = false;
                                }
                            }

                            btn計算_Click(null, null);
                        }
                    }
                    else
                    {
                        this.Title = "結帳單建立";

                        txt結帳單編號.Text = mysql.Get單號序號(單號種類.BILLING);

                        Loading客戶名();
                        Loading狀態();

                        DateTime firstDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0);
                        DateTime lastDay = new DateTime(
                            DateTime.Now.Year,
                            DateTime.Now.Month,
                            DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month),
                            23, 59, 59);

                        dt記帳日起.SelectedDate = firstDay;
                        dt記帳日迄.SelectedDate = lastDay;

                        cbo貨幣名稱.SelectedIndex = 0;
                    }
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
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

            private void Loading狀態()
            {
                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Values", typeof(string));

                dataTable.Rows.Add(HelpFul_Enum.GetDescript(BILLING_STATUS.PROCESSING));
                dataTable.Rows.Add(HelpFul_Enum.GetDescript(BILLING_STATUS.SOLVED));

                cbo狀態.ItemsSource = dataTable.DefaultView;
                cbo狀態.DisplayMemberPath = "Values";
                cbo狀態.SelectedValuePath = "Values";
            }

            private void Loading合約編號()
            {
                string 客戶編號 = GetComboSelectedValue(cbo客戶編號);

                dt合約編號 = mysql
                    .GetContractList("", 客戶編號, HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED))
                    .DefaultView
                    .ToTable(true, "合約編號");

                cbo合約編號.ItemsSource = dt合約編號.DefaultView;
                cbo合約編號.DisplayMemberPath = "合約編號";
                cbo合約編號.SelectedValuePath = "合約編號";
                cbo合約編號.SelectedIndex = -1;
            }

            private string GetComboSelectedValue(ComboBox comboBox)
            {
                if (comboBox.SelectedValue != null)
                    return comboBox.SelectedValue.ToString();

                if (comboBox.SelectedItem is DataRowView rowView)
                    return rowView.Row.ItemArray.Length > 0 ? rowView.Row[0]?.ToString() ?? "" : "";

                return comboBox.Text?.Trim() ?? "";
            }

            private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                if (!IsLoaded) return;

                try
                {
                    Loading合約編號();
                    清除grid();
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void cbo合約編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                if (!IsLoaded) return;
                清除grid();
            }

            private void dt記帳日起_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
            {
                if (!IsLoaded) return;
                清除grid();
            }

            private void dt記帳日迄_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
            {
                if (!IsLoaded) return;
                清除grid();
            }

            private void 清除grid()
            {
                grid倉租結帳.ItemsSource = null;
                grid板租計價.ItemsSource = null;
                grid出入庫計價.ItemsSource = null;
                grid雜項單計價.ItemsSource = null;
            }

            private void btn計算_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    string 客戶編號 = GetComboSelectedValue(cbo客戶編號);
                    if (string.IsNullOrWhiteSpace(客戶編號))
                    {
                        MessageBox.Show("尚未選擇客戶編號!", "通知!", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (!dt記帳日起.SelectedDate.HasValue || !dt記帳日迄.SelectedDate.HasValue)
                    {
                        MessageBox.Show("請選擇記帳日起迄!", "通知!", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    TimeSpan difference = dt記帳日迄.SelectedDate.Value.Date - dt記帳日起.SelectedDate.Value.Date;
                    if (difference.Days < 0)
                    {
                        MessageBox.Show("記帳日迄需大於記帳日起!", "通知!", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    new記帳日起 = new DateTime(
                        dt記帳日起.SelectedDate.Value.Year,
                        dt記帳日起.SelectedDate.Value.Month,
                        dt記帳日起.SelectedDate.Value.Day,
                        0, 0, 0);

                    new記帳日迄 = new DateTime(
                        dt記帳日迄.SelectedDate.Value.Year,
                        dt記帳日迄.SelectedDate.Value.Month,
                        dt記帳日迄.SelectedDate.Value.Day,
                        23, 59, 59);

                    dt倉租 = mysql.getBillingView(客戶編號, cbo合約編號.Text, new記帳日起, new記帳日迄);
                    dt板租 = mysql.GetPalletRentalOutStatistics(客戶編號, new記帳日起, new記帳日迄);
                    dt雜項單 = mysql.GetMiscellaneousListOrders(
                        "",
                        客戶編號,
                        "",
                        0,
                        new記帳日起.ToString("yyyy-MM-dd HH:mm:ss"),
                        new記帳日迄.ToString("yyyy-MM-dd HH:mm:ss"));

                    SettingGrid倉租結帳();
                    SettingGrid出入庫計價();
                    SettingGrid板租計價();
                    SettingGrid雜項單計價();
                    計算總金額();
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void SettingGrid倉租結帳()
            {
                grid倉租結帳.ItemsSource = dt倉租?.DefaultView;

                if (grid倉租結帳.Columns.Count == 0) return;

                SetColumnVisible(grid倉租結帳, "Id", false);
                SetColumnVisible(grid倉租結帳, "貨品數量", true);
                SetColumnVisible(grid倉租結帳, "倉租單價", true);
                SetColumnVisible(grid倉租結帳, "棧板租金", false);
                SetColumnVisible(grid倉租結帳, "板租費用", false);
                SetColumnVisible(grid倉租結帳, "板租數量", false);
                SetColumnVisible(grid倉租結帳, "入庫單價", false);
                SetColumnVisible(grid倉租結帳, "出庫單價", false);
                SetColumnVisible(grid倉租結帳, "入庫費用", false);
                SetColumnVisible(grid倉租結帳, "出庫費用", false);
                SetColumnVisible(grid倉租結帳, "入庫次數", false);
                SetColumnVisible(grid倉租結帳, "出庫次數", false);
                SetColumnVisible(grid倉租結帳, "入庫貨品數量", false);
                SetColumnVisible(grid倉租結帳, "出庫貨品數量", false);
                SetColumnVisible(grid倉租結帳, "入庫板數", false);
                SetColumnVisible(grid倉租結帳, "入庫板數半", false);
                SetColumnVisible(grid倉租結帳, "出庫板數", false);
                SetColumnVisible(grid倉租結帳, "出庫板數半", false);
            }

            private void SettingGrid出入庫計價()
            {
                grid出入庫計價.ItemsSource = dt倉租?.DefaultView;

                if (grid出入庫計價.Columns.Count == 0) return;

                SetColumnVisible(grid出入庫計價, "Id", false);
                SetColumnVisible(grid出入庫計價, "貨品數量", false);
                SetColumnVisible(grid出入庫計價, "棧板租金", false);
                SetColumnVisible(grid出入庫計價, "倉租單價", false);
                SetColumnVisible(grid出入庫計價, "倉租費用", false);
                SetColumnVisible(grid出入庫計價, "板租費用", false);
                SetColumnVisible(grid出入庫計價, "板租數量", false);
                SetColumnVisible(grid出入庫計價, "倉租數量", false);
                SetColumnVisible(grid出入庫計價, "入庫貨品數量", false);
                SetColumnVisible(grid出入庫計價, "出庫貨品數量", false);
                SetColumnVisible(grid出入庫計價, "入庫板數", false);
                SetColumnVisible(grid出入庫計價, "入庫板數半", false);
                SetColumnVisible(grid出入庫計價, "出庫板數", true);
                SetColumnVisible(grid出入庫計價, "出庫板數半", true);
            }

            private void SettingGrid板租計價()
            {
                grid板租計價.ItemsSource = dt板租?.DefaultView;
            }

            private void SettingGrid雜項單計價()
            {
                grid雜項單計價.ItemsSource = dt雜項單?.DefaultView;
            }

            private void SetColumnVisible(DataGrid grid, string columnHeader, bool visible)
            {
                foreach (var col in grid.Columns)
                {
                    if (col.Header?.ToString() == columnHeader)
                    {
                        col.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
                        break;
                    }
                }
            }

            private void 計算總金額()
            {
                總倉租 = 0;
                總入庫費用 = 0;
                總出庫費用 = 0;
                總板租費用 = 0;
                總雜項費用 = 0;

                if (dt倉租 != null)
                {
                    foreach (DataRow row in dt倉租.Rows)
                    {
                        總倉租 += SafeDecimal(row["倉租費用"]);
                        總入庫費用 += SafeDecimal(row["入庫費用"]);
                        總出庫費用 += SafeDecimal(row["出庫費用"]);
                    }
                }

                if (dt板租 != null)
                {
                    foreach (DataRow row in dt板租.Rows)
                    {
                        總板租費用 += SafeDecimal(row["板租費用"]);
                    }
                }

                if (dt雜項單 != null)
                {
                    foreach (DataRow row in dt雜項單.Rows)
                    {
                        總雜項費用 += SafeDecimal(row["總金額"]);
                    }
                }

                總金額 = 總倉租 + 總入庫費用 + 總出庫費用 + 總板租費用 + 總雜項費用;
                txt總金額.Text = 總金額.ToString();
                txt總金額.IsReadOnly = true;
            }

            private decimal SafeDecimal(object value)
            {
                if (value == null || value == DBNull.Value) return 0m;
                decimal.TryParse(value.ToString(), out decimal result);
                return result;
            }

            private async void btn確定_Click(object sender, RoutedEventArgs e)
            {
                if (!btn確定.IsEnabled) return;
                btn確定.IsEnabled = false;

                try
                {
                    cancled = true;

                    string 客戶編號 = GetComboSelectedValue(cbo客戶編號);
                    if (string.IsNullOrWhiteSpace(客戶編號))
                    {
                        MessageBox.Show("尚未選擇客戶編號!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(cbo貨幣名稱.Text))
                    {
                        MessageBox.Show("尚未選擇貨幣!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (!dt記帳日起.SelectedDate.HasValue || !dt記帳日迄.SelectedDate.HasValue)
                    {
                        MessageBox.Show("請選擇記帳日起迄!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    DateTime t結帳日起 = dt記帳日起.SelectedDate.Value;
                    DateTime t結帳日迄 = dt記帳日迄.SelectedDate.Value;

                    using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                    {
                        bool 重疊 = db.BillingLists.Where(s =>
                            s.客戶編號.Equals(客戶編號) &&
                            !s.結帳單號.Equals(txt結帳單編號.Text) &&
                            (
                                (s.結帳日起 <= t結帳日起 && s.結帳日迄 >= t結帳日起) ||
                                (s.結帳日起 <= t結帳日迄 && s.結帳日迄 >= t結帳日迄)
                            )
                        ).Any();

                        if (重疊)
                        {
                            MessageBoxResult dr = MessageBox.Show(
                                "此結帳區間與現有的結帳單區間重複!仍要建立?",
                                "警告!",
                                MessageBoxButton.OKCancel,
                                MessageBoxImage.Warning);

                            if (dr == MessageBoxResult.Cancel)
                                return;
                        }

                        _執行用_結帳單號 = txt結帳單編號.Text;
                        _執行用_結帳日起 = t結帳日起.ToString("yyyy-MM-dd HH:mm:ss");
                        _執行用_結帳日迄 = new記帳日迄.ToString("yyyy-MM-dd HH:mm:ss");
                        _執行用_客戶編號 = 客戶編號;
                        _執行用_客戶簡稱 = db.Customers
                            .Where(s => s.客戶編號.Equals(客戶編號))
                            .Select(s => s.客戶名)
                            .FirstOrDefault();

                        _執行用_合約編號 = cbo合約編號.Text;
                        _執行用_貨幣編號 = cbo貨幣名稱.Text;
                        _執行用_發票號碼 = txt發票號碼.Text;
                        _執行用_收款狀態 = cbo狀態.Text;
                        _執行用_備註 = txt備註.Text;
                    }

                    await Task.Run(() => Run執行());

                    Run結束();
                }
                catch (Exception ex)
                {
                    cancled = true;
                    LogWriter.ShowErrMsg(ex);
                }
                finally
                {
                    btn確定.IsEnabled = true;
                }
            }

            private void Run結束()
            {
                U結帳單管理.更新雜項單與棧板租賃單狀態(
                    mysql,
                    txt結帳單編號.Text,
                    MISCELLANEOUE_STATUS.SOLVED,
                    PALLET_ORDER_STATUS.SOLVED);

                MessageBox.Show("結帳單紀錄成功!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);

                cancled = false;

                if (mInformClosing != null)
                    mInformClosing();

                Close();
            }

            private void Run執行()
            {
                try
                {
                    mysql.GetLocationTableLockKey();
                    mysql.Initialize();
                    mysql.SetTransType(SQLDB.TransactionType.Enabled);
                    mysql.BeginTransaction();

                    string 結帳單號 = _執行用_結帳單號;
                    string 建單日期 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string 結帳日起 = _執行用_結帳日起;
                    string 結帳日迄 = _執行用_結帳日迄;
                    string 客戶編號 = _執行用_客戶編號;
                    string 客戶簡稱 = _執行用_客戶簡稱;
                    string 合約編號 = _執行用_合約編號;
                    string 貨幣編號 = _執行用_貨幣編號;
                    string 發票號碼 = _執行用_發票號碼;
                    string 收款狀態 = _執行用_收款狀態;
                    string 備註 = _執行用_備註;

                    decimal 倉租總額 = 總倉租;
                    decimal 出入庫總額 = 總入庫費用 + 總出庫費用;
                    decimal 板租總額 = 總板租費用;
                    decimal 雜項總額 = 總雜項費用;

                    if (mode == 0)
                    {
                        DataTable dtTmp = mysql.GetBillingList(結帳單號);
                        if (dtTmp.Rows.Count > 0)
                            throw new Exception("此結帳單號已存在!");

                        mysql.InsertBillingList(
                            結帳單號, 建單日期, 結帳日起, 結帳日迄, 客戶編號, 客戶簡稱,
                            合約編號, 貨幣編號, 發票號碼, 收款狀態,
                            倉租總額, 出入庫總額, 板租總額, 雜項總額, 總金額, 備註);
                    }
                    else if (mode == 1)
                    {
                        mysql.UpdateBillingList(
                            結帳單號, 結帳日起, 結帳日迄, 客戶編號, 客戶簡稱,
                            合約編號, 貨幣編號, 發票號碼, 收款狀態,
                            倉租總額, 出入庫總額, 板租總額, 雜項總額, 總金額, 備註);

                        mysql.DeleteBillingListDetails_Mis(結帳單號);
                        mysql.DeleteBillingListDetails_Rent(結帳單號);
                        mysql.DeleteBillingListDetails_PalletRent(結帳單號);
                        mysql.DeleteBillingListDetailsRentByContractDetails(結帳單號);
                    }

                    if (dt倉租 != null)
                    {
                        for (int i = 0; i < dt倉租.Rows.Count; i++)
                        {
                            DataRow row = dt倉租.Rows[i];

                            string 記帳日期 = row["記帳日"].ToString();
                            string row合約編號 = row["合約編號"].ToString();
                            string 合約明細名稱 = row["合約明細名稱"].ToString();
                            string 物料編號 = row["物料編號"].ToString();
                            string 物料名稱 = row["物料名稱"].ToString();

                            int 倉租數量 = SafeInt(row["倉租數量"]);
                            int 貨品數量 = SafeInt(row["貨品數量"]);
                            decimal 倉租單價 = SafeDecimal(row["倉租單價"]);
                            decimal 倉租費用 = SafeDecimal(row["倉租費用"]);
                            decimal 入庫單價 = SafeDecimal(row["入庫單價"]);
                            decimal 入庫費用 = SafeDecimal(row["入庫費用"]);
                            decimal 出庫單價 = SafeDecimal(row["出庫單價"]);
                            decimal 出庫費用 = SafeDecimal(row["出庫費用"]);
                            int 入庫次數 = SafeInt(row["入庫次數"]);
                            int 出庫次數 = SafeInt(row["出庫次數"]);
                            int 入庫板數 = SafeInt(row["入庫板數"]);
                            int 入庫板數半 = SafeInt(row["入庫板數半"]);
                            int 出庫板數 = SafeInt(row["出庫板數"]);
                            int 出庫板數半 = SafeInt(row["出庫板數半"]);
                            int 入庫貨品數量 = SafeInt(row["入庫貨品數量"]);
                            int 出庫貨品數量 = SafeInt(row["出庫貨品數量"]);

                            mysql.InsertBillingListDetails_Rent(
                                結帳單號, 記帳日期, row合約編號, 合約明細名稱, 物料編號, 物料名稱,
                                倉租數量, 貨品數量,
                                入庫次數, 出庫次數,
                                入庫板數, 入庫板數半, 出庫板數, 出庫板數半,
                                入庫貨品數量, 出庫貨品數量,
                                倉租單價, 倉租費用, 入庫單價, 入庫費用, 出庫單價, 出庫費用);
                        }

                        DataTable dt合約明細列表 = dt倉租.DefaultView.ToTable(true, "合約編號", "合約明細名稱", "記帳日");
                        for (int i = 0; i < dt合約明細列表.Rows.Count; i++)
                        {
                            string _合約編號 = dt合約明細列表.Rows[i]["合約編號"].ToString();
                            string 合約明細名稱 = dt合約明細列表.Rows[i]["合約明細名稱"].ToString();
                            string 記帳日 = dt合約明細列表.Rows[i]["記帳日"].ToString();

                            DataRow[] rows = dt倉租.Select(
                                $"合約編號='{_合約編號}' and 合約明細名稱='{合約明細名稱}' and 記帳日='{記帳日}'");

                            if (rows.Length == 0) continue;

                            DataTable dt該合約明細下的所有物料 = rows.CopyToDataTable();

                            int 倉租數量 = SafeComputeInt(dt該合約明細下的所有物料, "SUM(倉租數量)");
                            int 貨品數量 = SafeComputeInt(dt該合約明細下的所有物料, "SUM(貨品數量)");
                            decimal 倉租單價 = SafeDecimal(dt該合約明細下的所有物料.Rows[0]["倉租單價"]);
                            decimal 倉租費用 = SafeComputeDecimal(dt該合約明細下的所有物料, "SUM(倉租費用)");
                            decimal 入庫單價 = SafeDecimal(dt該合約明細下的所有物料.Rows[0]["入庫單價"]);
                            decimal 入庫費用 = SafeComputeDecimal(dt該合約明細下的所有物料, "SUM(入庫費用)");
                            decimal 出庫單價 = SafeDecimal(dt該合約明細下的所有物料.Rows[0]["出庫單價"]);
                            decimal 出庫費用 = SafeComputeDecimal(dt該合約明細下的所有物料, "SUM(出庫費用)");
                            int 出庫次數 = SafeComputeInt(dt該合約明細下的所有物料, "SUM(出庫次數)");
                            int 入庫次數 = SafeComputeInt(dt該合約明細下的所有物料, "SUM(入庫次數)");
                            int 出庫板數 = SafeComputeInt(dt該合約明細下的所有物料, "SUM(出庫板數)");
                            int 入庫板數 = SafeComputeInt(dt該合約明細下的所有物料, "SUM(入庫板數)");
                            int 出庫板數半 = SafeComputeInt(dt該合約明細下的所有物料, "SUM(出庫板數半)");
                            int 入庫板數半 = SafeComputeInt(dt該合約明細下的所有物料, "SUM(入庫板數半)");
                            int 出庫貨品數量 = SafeComputeInt(dt該合約明細下的所有物料, "SUM(出庫貨品數量)");
                            int 入庫貨品數量 = SafeComputeInt(dt該合約明細下的所有物料, "SUM(入庫貨品數量)");

                            mysql.insertBillingListDetailsRentByContractDetails(
                                結帳單號, 記帳日, _合約編號, 合約明細名稱,
                                倉租數量, 貨品數量,
                                入庫次數, 出庫次數,
                                入庫板數, 入庫板數半, 出庫板數, 出庫板數半,
                                入庫貨品數量, 出庫貨品數量,
                                倉租單價, 倉租費用, 入庫單價, 入庫費用, 出庫單價, 出庫費用);
                        }
                    }

                    if (dt板租 != null)
                    {
                        for (int i = 0; i < dt板租.Rows.Count; i++)
                        {
                            DataRow row = dt板租.Rows[i];

                            mysql.InsertBillingListDetails_PalletRent(
                                txt結帳單編號.Text,
                                DateTime.Parse(row["記帳日"].ToString()).ToString("yyyy-MM-dd HH:mm:ss"),
                                row["客戶編號"].ToString(),
                                row["當日外租板數"].ToString(),
                                row["當日退還板數"].ToString(),
                                row["結存外租板數"].ToString(),
                                row["結存內租板數"].ToString(),
                                row["結存總租賃板數"].ToString(),
                                row["板租單價"].ToString(),
                                row["板租費用"].ToString());
                        }
                    }

                    if (dt雜項單 != null)
                    {
                        for (int i = 0; i < dt雜項單.Rows.Count; i++)
                        {
                            DataRow row = dt雜項單.Rows[i];

                            mysql.InsertBillingListDetails_Mis(
                                txt結帳單編號.Text,
                                row["單號"].ToString(),
                                DateTime.Parse(row["記帳日期"].ToString()).ToString("yyyy-MM-dd HH:mm:ss"),
                                row["客戶編號"].ToString(),
                                row["客戶名"].ToString(),
                                row["雜項編號"].ToString(),
                                row["雜項名稱"].ToString(),
                                SafeInt(row["數量"]),
                                SafeDecimal(row["單價"]),
                                SafeDecimal(row["總金額"]));
                        }
                    }

                    mysql.CommitTransaction();
                }
                catch
                {
                    cancled = true;
                    mysql.RollbackTransaction();
                    throw;
                }
                finally
                {
                    mysql.SetTransType(SQLDB.TransactionType.Disabled);
                    mysql.Finalize();
                    mysql.ReleaseLocationTableLockKey();
                }
            }

            private int SafeInt(object value)
            {
                if (value == null || value == DBNull.Value) return 0;
                int.TryParse(value.ToString(), out int result);
                return result;
            }

            private int SafeComputeInt(DataTable dt, string expr)
            {
                object o = dt.Compute(expr, string.Empty);
                return o == DBNull.Value ? 0 : SafeInt(o);
            }

            private decimal SafeComputeDecimal(DataTable dt, string expr)
            {
                object o = dt.Compute(expr, string.Empty);
                return o == DBNull.Value ? 0 : SafeDecimal(o);
            }

            private void btn取消_Click(object sender, RoutedEventArgs e)
            {
                cancled = false;
                Close();
            }

            private void Window_Closing(object sender, CancelEventArgs e)
            {
                e.Cancel = cancled;
            }

            private void Window_Closed(object sender, EventArgs e)
            {
                檢查退還單號序號();
            }

            private void 檢查退還單號序號()
            {
                if (mysql.Check單號Exists(txt結帳單編號.Text, RCMD.BILLING_NO) == false)
                {
                    mysql.Rtrn單號序號(單號種類.BILLING, txt結帳單編號.Text.Trim());
                }
            }
        }
    }