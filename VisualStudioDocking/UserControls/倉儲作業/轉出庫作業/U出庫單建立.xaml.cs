using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls.轉出庫作業
{
    /// <summary>
    /// Interaction logic for U出庫單建立.xaml
    /// </summary>
    public partial class U出庫單建立 : UserControl
    {
        private readonly SQLDB mysql = new SQLDB();

        private DataTable dt客戶名 = null;
        private DataTable _dt出庫單 = null;
        private DataTable _dt出庫單內容 = null;
        private DataTable _dt棧板 = null;

        private bool _isLoaded = false;
        private bool _isExecuting = false;

        public U出庫單建立()
        {
            InitializeComponent();
            Loaded += U出庫單建立_Loaded;
        }

        private void U出庫單建立_Loaded(object sender, RoutedEventArgs e)
        {
            if (_isLoaded) return;
            _isLoaded = true;

            try
            {
                cbo狀態.Items.Clear();
                cbo狀態.Items.Add(HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED));
                cbo狀態.Items.Add(HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED));
                cbo狀態.SelectedIndex = 0;

                Loading客戶名();

                UpdateGrid出庫單();
                UpdateGrid出庫單內容();
                UpdateGrid棧板();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading客戶名()
        {
            try
            {
                dt客戶名 = mysql.GetCustomerInfo();

                if (dt客戶名 == null || dt客戶名.Rows.Count <= 0)
                {
                    cbo客戶編號.ItemsSource = null;
                    return;
                }

                cbo客戶編號.ItemsSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名").DefaultView;
                cbo客戶編號.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        public void UpdateGrid出庫單()
        {
            try
            {
                string 狀態 = cbo狀態.Text;
                string 客戶編號 = cbo客戶編號.SelectedValue == null ? "" : cbo客戶編號.SelectedValue.ToString();

                DataTable dtTmp = mysql.GetStockOutList("", 客戶編號, 狀態);
                if (dtTmp == null)
                {
                    _dt出庫單 = null;
                    grid出庫單.ItemsSource = null;
                }
                else
                {
                    _dt出庫單 = dtTmp.DefaultView.ToTable(true, "單號", "客戶編號", "客戶名", "創建人員", "出庫日期", "狀態");
                    grid出庫單.ItemsSource = _dt出庫單.DefaultView;
                }

                bool isCreated = 狀態 == HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED);
                if (col添加物料 != null)
                    col添加物料.Visibility = isCreated ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void UpdateGrid出庫單內容()
        {
            try
            {
                if (grid出庫單.SelectedItem == null)
                {
                    _dt出庫單內容 = null;
                    grid出庫單內容.ItemsSource = null;
                    return;
                }

                DataRowView row = grid出庫單.SelectedItem as DataRowView;
                if (row == null)
                {
                    _dt出庫單內容 = null;
                    grid出庫單內容.ItemsSource = null;
                    return;
                }

                string 單號 = row["單號"]?.ToString() ?? "";
                if (string.IsNullOrWhiteSpace(單號))
                {
                    _dt出庫單內容 = null;
                    grid出庫單內容.ItemsSource = null;
                    return;
                }

                DataTable dtTmp = mysql.GetStockOutListMaterial(單號);
                if (dtTmp == null)
                {
                    _dt出庫單內容 = null;
                    grid出庫單內容.ItemsSource = null;
                    return;
                }

                _dt出庫單內容 = dtTmp.Copy();

                if (!_dt出庫單內容.Columns.Contains("__撿貨"))
                    _dt出庫單內容.Columns.Add("__撿貨");
                if (!_dt出庫單內容.Columns.Contains("__刪除"))
                    _dt出庫單內容.Columns.Add("__刪除");

                foreach (DataRow r in _dt出庫單內容.Rows)
                {
                    r["__撿貨"] = "撿貨";
                    r["__刪除"] = "刪除";
                }

                grid出庫單內容.ItemsSource = _dt出庫單內容.DefaultView;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void UpdateGrid棧板()
        {
            try
            {
                if (grid出庫單.SelectedItem == null || grid出庫單內容.SelectedItem == null)
                {
                    _dt棧板 = null;
                    grid棧板.ItemsSource = null;
                    return;
                }

                DataRowView masterRow = grid出庫單.SelectedItem as DataRowView;
                DataRowView detailRow = grid出庫單內容.SelectedItem as DataRowView;
                if (masterRow == null || detailRow == null)
                {
                    _dt棧板 = null;
                    grid棧板.ItemsSource = null;
                    return;
                }

                string 單號 = masterRow["單號"]?.ToString() ?? "";
                string 序號 = detailRow["序號"]?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(單號) || string.IsNullOrWhiteSpace(序號))
                {
                    _dt棧板 = null;
                    grid棧板.ItemsSource = null;
                    return;
                }

                DataTable dtTmp = mysql.GetStockOutListPallet(單號, 序號);
                _dt棧板 = dtTmp;
                grid棧板.ItemsSource = _dt棧板?.DefaultView;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn建立出庫單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var f = new W出庫單新增();
                bool? dr = f.ShowDialog();
                if (dr == true)
                {
                    UpdateGrid出庫單();
                    UpdateGrid出庫單內容();
                    UpdateGrid棧板();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn修改出庫單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataRowView row = grid出庫單.SelectedItem as DataRowView;
                if (row == null) return;

                string 單號 = row["單號"]?.ToString() ?? "";
                string 狀態 = row["狀態"]?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(單號)) return;

                if (mysql.GetStockOutList(單號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此出庫單號已不存在![{單號}]", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (狀態 != HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED))
                {
                    MessageBox.Show("此單狀態非已創建,不可修改", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var f = new W出庫單新增(單號);
                bool? dr = f.ShowDialog();
                if (dr == true)
                {
                    UpdateGrid出庫單();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn刪除出庫單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataRowView row = grid出庫單.SelectedItem as DataRowView;
                if (row == null) return;

                string 單號 = row["單號"]?.ToString() ?? "";
                string 狀態 = row["狀態"]?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(單號)) return;

                if (mysql.GetStockOutList(單號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此出庫單號已不存在![{單號}]", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (狀態 != HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED))
                {
                    MessageBox.Show("此單已執行不可刪除!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show($"確定要刪除此出庫單?單號=[{單號}]", "警告", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                if (result != MessageBoxResult.OK) return;

                mysql.DeleteStockOutList(單號);
                mysql.DeleteStockOutListMaterial(單號);
                mysql.DeleteStockOutListPallet(單號);

                UpdateGrid出庫單();
                UpdateGrid出庫單內容();
                UpdateGrid棧板();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn重新整理_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UpdateGrid出庫單();
                UpdateGrid出庫單內容();
                UpdateGrid棧板();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void cbo狀態_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (!_isLoaded) return;

                UpdateGrid出庫單();
                UpdateGrid出庫單內容();
                UpdateGrid棧板();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn過濾_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UpdateGrid出庫單();
                UpdateGrid出庫單內容();
                UpdateGrid棧板();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void grid出庫單_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (grid出庫單.SelectedItem == null)
                {
                    grid出庫單內容.ItemsSource = null;
                    grid棧板.ItemsSource = null;
                    return;
                }

                UpdateGrid出庫單內容();
                UpdateGrid棧板();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void grid出庫單內容_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (grid出庫單內容.SelectedItem == null)
                {
                    grid棧板.ItemsSource = null;
                    return;
                }

                UpdateGrid棧板();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn添加物料_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataRowView row = grid出庫單.SelectedItem as DataRowView;
                if (row == null) return;

                string 單號 = row["單號"]?.ToString() ?? "";
                string 客戶編號 = row["客戶編號"]?.ToString() ?? "";

                if (mysql.GetStockOutList(單號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此出庫單號已不存在![{單號}]", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var f = new W出庫單新增多物料(單號, 客戶編號);
                bool? dr = f.ShowDialog();
                if (dr == true)
                {
                    UpdateGrid出庫單內容();
                    UpdateGrid棧板();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn撿貨_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (grid出庫單.SelectedItem == null) return;

                Button btn = sender as Button;
                if (btn == null) return;

                DataRowView detailRow = btn.DataContext as DataRowView;
                if (detailRow == null) return;

                grid出庫單內容.SelectedItem = detailRow;

                DataRowView masterRow = grid出庫單.SelectedItem as DataRowView;
                if (masterRow == null) return;

                string 單號 = masterRow["單號"]?.ToString() ?? "";
                string 客戶編號 = masterRow["客戶編號"]?.ToString() ?? "";
                string 序號 = detailRow["序號"]?.ToString() ?? "";

                DateTime 出庫日期;
                if (!DateTime.TryParse(masterRow["出庫日期"]?.ToString(), out 出庫日期))
                    出庫日期 = DateTime.Now;

                if (mysql.GetStockOutListPallet(單號, 序號).Rows.Count > 0)
                {
                    var result = MessageBox.Show("重新設定撿貨會清除舊有資料!", "警告", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                    if (result != MessageBoxResult.OK) return;
                }

                mysql.DeleteStockOutListPallet(單號, 序號);

                if (mysql.GetStockOutList(單號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此出庫單號已不存在![{單號}]", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (mysql.GetStockOutListMaterial(單號, "", 序號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此序號已不存在![{序號}]", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string 物料編號 = detailRow["物料編號"]?.ToString() ?? "";
                string 物料品名 = detailRow["物料品名"]?.ToString() ?? "";
                int 總數量 = int.Parse(detailRow["總數量"].ToString());
                string 管制碼 = detailRow["管制碼"]?.ToString() ?? "";

                var f = new W出庫單選擇出庫物料(
                    單號,
                    序號,
                    客戶編號,
                    管制碼,
                    物料編號,
                    物料品名,
                    總數量,
                    出庫日期);

                bool? dr = f.ShowDialog();
                if (dr == true)
                {
                    UpdateGrid棧板();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn刪除物料_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (grid出庫單.SelectedItem == null) return;

                Button btn = sender as Button;
                if (btn == null) return;

                DataRowView detailRow = btn.DataContext as DataRowView;
                if (detailRow == null) return;

                grid出庫單內容.SelectedItem = detailRow;

                DataRowView masterRow = grid出庫單.SelectedItem as DataRowView;
                if (masterRow == null) return;

                string 單號 = masterRow["單號"]?.ToString() ?? "";
                string 序號 = detailRow["序號"]?.ToString() ?? "";

                if (mysql.GetStockOutList(單號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此入庫單號已不存在![{單號}]", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (mysql.GetStockOutListMaterial(單號, "", 序號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此序號已不存在![{序號}]", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show("確定要刪除此物料?", "警告", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                if (result != MessageBoxResult.OK) return;

                mysql.DeleteStockOutListMaterial(單號, 序號);
                mysql.DeleteStockOutListPallet(單號, 序號);

                int 序號j = 0;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                List<StockOutListMaterial> mlist = db.StockOutListMaterials
                                                    .Where(s => s.單號.Equals(單號))
                                                    .OrderBy(s => s.序號)
                                                    .ToList();

                foreach (StockOutListMaterial m in mlist)
                {
                    int 舊序號 = m.序號;
                    int 新序號 = ++序號j;
                    mysql.UpdateStockOutListMaterial(單號, 舊序號, 新序號);
                    mysql.UpdateStockOutListPallet(單號, 舊序號, 新序號);
                }

                UpdateGrid出庫單內容();
                UpdateGrid棧板();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private async void btn執行_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (grid出庫單.SelectedItem == null)
                {
                    MessageBox.Show("尚未選擇出庫單", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_isExecuting) return;
                _isExecuting = true;
                btn執行.IsEnabled = false;

                bool ok = 檢查即時資料正確();
                if (!ok) return;

                DataRowView row = grid出庫單.SelectedItem as DataRowView;
                if (row == null) return;

                string 單號 = row["單號"]?.ToString() ?? "";
                if (string.IsNullOrWhiteSpace(單號)) return;

                await Task.Run(() =>
                {
                    try
                    {
                        mysql.GetLocationTableLockKey();
                        mysql.Initialize();
                        mysql.SetTransType(SQLDB.TransactionType.Enabled);
                        mysql.BeginTransaction();

                        Confirm出庫(單號);

                        mysql.UpdateStockOutListStatus(單號, HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED));
                        mysql.UpdateStockOutListPalletStatus(單號, HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED));

                        mysql.MoveToHistoryTable(單號, RCMD.STKOT);

                        mysql.CommitTransaction();
                    }
                    catch
                    {
                        mysql.RollbackTransaction();
                        throw;
                    }
                    finally
                    {
                        mysql.SetTransType(SQLDB.TransactionType.Disabled);
                        mysql.Finalize();
                        mysql.ReleaseLocationTableLockKey();
                    }
                });

                UpdateGrid出庫單();
                UpdateGrid出庫單內容();
                UpdateGrid棧板();

                MessageBox.Show("交易紀錄成功!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
            finally
            {
                _isExecuting = false;
                btn執行.IsEnabled = true;
            }
        }

        private bool Confirm出庫(string 單號)
        {
            try
            {
                DataTable dtStkOutList = mysql.GetStockOutList(單號);
                if (dtStkOutList == null || dtStkOutList.Rows.Count <= 0)
                    throw new Exception($"找不到出庫單資料! [{單號}]");

                string 出庫日期 = DateTime.Parse(dtStkOutList.Rows[0]["出庫日期"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
                string 創建人員 = dtStkOutList.Rows[0]["創建人員"]?.ToString() ?? "";
                string 紀錄時間 = 出庫日期;

                DataTable dtPallet = mysql.GetStockOutListPallet(單號);
                if (dtPallet == null || dtPallet.Rows.Count <= 0)
                    throw new Exception($"此出庫單尚無撿貨資料! [{單號}]");

                for (int i = 0; i < dtPallet.Rows.Count; i++)
                {
                    string loc = dtPallet.Rows[i]["位置"]?.ToString() ?? "";
                    string 客戶編號 = dtPallet.Rows[i]["客戶編號"]?.ToString() ?? "";
                    string 入庫編號 = dtPallet.Rows[i]["入庫編號"]?.ToString() ?? "";
                    string 出庫編號 = dtPallet.Rows[i]["出庫編號"]?.ToString() ?? "";
                    string 物料編號 = dtPallet.Rows[i]["物料編號"]?.ToString() ?? "";
                    string 物料品名 = dtPallet.Rows[i]["物料品名"]?.ToString() ?? "";
                    string 合約編號 = dtPallet.Rows[i]["合約編號"]?.ToString() ?? "";
                    string 合約明細名稱 = dtPallet.Rows[i]["合約明細名稱"]?.ToString() ?? "";
                    string 租賃棧板 = dtPallet.Rows[i]["租賃棧板"]?.ToString() ?? "";

                    int 入庫滿板一板貨品數量 = 0;
                    int 出庫滿板一板貨品數量 = 0;
                    int 入庫不滿板貨品數量 = 0;
                    int 出庫不滿板貨品數量 = 0;
                    int 棧板租還 = 0;

                    DataTable dt = mysql.GetMaterial("", "", "", "", "", 入庫編號, loc, "", true);
                    if (dt == null || dt.Rows.Count <= 0)
                        throw new Exception($"找不到庫存資料! 入庫編號=[{入庫編號}], 位置=[{loc}]");

                    int 庫存的數量 = int.Parse(dt.Rows[0]["數量"].ToString());
                    string 庫存的租賃棧板 = dt.Rows[0]["租賃棧板"]?.ToString() ?? "";

                    int 要出庫的數量 = int.Parse(dtPallet.Rows[i]["數量"].ToString());

                    if ((庫存的數量 - 要出庫的數量) > 0)
                        出庫不滿板貨品數量 = 要出庫的數量;
                    else
                        出庫滿板一板貨品數量 = 要出庫的數量;

                    if (租賃棧板.Equals("R"))
                        棧板租還 = -1;

                    DataTable dtPrice = mysql.GetContractListDetail(合約編號, "", 合約明細名稱);
                    if (dtPrice == null || dtPrice.Rows.Count <= 0)
                        throw new Exception($"找不到合約明細! 合約編號=[{合約編號}], 合約明細名稱=[{合約明細名稱}]");

                    string 倉租單價 = dtPrice.Rows[0]["倉租單價"]?.ToString() ?? "0";
                    string 入庫單價 = dtPrice.Rows[0]["入庫單價"]?.ToString() ?? "0";
                    string 出庫單價 = dtPrice.Rows[0]["出庫單價"]?.ToString() ?? "0";

                    mysql.InsertStorageTransactionLog(
                        客戶編號,
                        入庫編號,
                        出庫編號,
                        物料編號,
                        合約編號,
                        合約明細名稱,
                        紀錄時間,
                        入庫滿板一板貨品數量,
                        出庫滿板一板貨品數量,
                        入庫不滿板貨品數量,
                        出庫不滿板貨品數量,
                        棧板租還,
                        float.Parse(倉租單價),
                        float.Parse(入庫單價),
                        float.Parse(出庫單價),
                        0,
                        0
                    );

                    int 剩餘的物料 = 庫存的數量 - 要出庫的數量;

                    mysql.UpdateMaterialAmountTotalFrom入庫編號和位置(入庫編號, loc, 剩餘的物料.ToString(), "0");

                    if ((剩餘的物料 == 0) && 庫存的租賃棧板.Equals("Y"))
                    {
                        mysql.UpdateMaterail租賃棧板(入庫編號, loc, "N");
                    }

                    mysql.InsertStockOutListChgLog(
                        單號,
                        出庫編號,
                        入庫編號,
                        創建人員,
                        物料編號,
                        物料品名,
                        合約編號,
                        合約明細名稱,
                        客戶編號,
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        "新建出庫"
                    );

                    mysql.UpdateStockOutListPalletStatus(單號, HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED));
                }

                return true;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw;
            }
        }

        private bool 檢查即時資料正確()
        {
            try
            {
                DataRowView masterRow = grid出庫單.SelectedItem as DataRowView;
                if (masterRow == null) return false;

                string 單號 = masterRow["單號"]?.ToString() ?? "";
                string 出庫日期 = masterRow["出庫日期"]?.ToString() ?? "";

                DateTime _出庫日期;
                if (!DateTime.TryParse(masterRow["出庫日期"]?.ToString(), out _出庫日期))
                {
                    MessageBox.Show("出庫日期格式錯誤", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                int diffdays = (DateTime.Parse(出庫日期).Date - DateTime.Now.Date).Days;
                if (diffdays > 0)
                {
                    MessageBox.Show($"尚未到出庫日期! 尚有[{diffdays}]天", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                DataTable dt出庫單 = mysql.GetStockOutList(單號);
                if (dt出庫單.Rows.Count <= 0)
                {
                    DataTable dt歷史出庫單 = mysql.GetStockOutListHistory(單號);
                    if (dt歷史出庫單.Rows.Count <= 0)
                        MessageBox.Show($"此出庫單號已不存在![{單號}]", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    else
                        MessageBox.Show("此出庫單號已結束作業,進入歷史表單!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);

                    return false;
                }

                string 客戶編號 = dt出庫單.Rows[0]["客戶編號"]?.ToString() ?? "";

                DataTable dt客戶 = mysql.GetCustomerInfo(客戶編號);
                if (dt客戶.Rows.Count <= 0)
                {
                    MessageBox.Show($"此客戶編號已不存在![{客戶編號}]", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                DataTable dt出庫單內容 = mysql.GetStockOutListMaterial(單號);
                for (int i = 0; i < dt出庫單內容.Rows.Count; i++)
                {
                    string 物料編號 = dt出庫單內容.Rows[i]["物料編號"]?.ToString() ?? "";
                    string 物料品名 = dt出庫單內容.Rows[i]["物料品名"]?.ToString() ?? "";
                    string 序號 = dt出庫單內容.Rows[i]["序號"]?.ToString() ?? "";

                    DataTable dt物料編號 = mysql.GetMaterialInfo(物料編號, "", 客戶編號);
                    if (dt物料編號.Rows.Count <= 0)
                    {
                        MessageBox.Show($"此物料編號[{物料編號}]和物料品名[{物料品名}]已不存在!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }

                    int 總數量 = int.Parse(dt出庫單內容.Rows[i]["總數量"].ToString());

                    DataTable dt棧板 = mysql.GetStockOutListPallet(單號, 序號, 物料編號);
                    int 相同序號出庫數量 = dt棧板.Rows.Count == 0
                        ? 0
                        : Convert.ToInt32(dt棧板.AsEnumerable().Sum(r => Convert.ToInt32(r["數量"])));

                    if (總數量 != 相同序號出庫數量)
                    {
                        MessageBox.Show(
                            $"序號=[{序號}],物料編號[{物料編號}]的出庫量不相符!總需求量=[{總數量}],實際出庫量=[{相同序號出庫數量}]",
                            "警告",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return false;
                    }

                    for (int j = 0; j < dt棧板.Rows.Count; j++)
                    {
                        string 位置 = dt棧板.Rows[j]["位置"]?.ToString() ?? "";
                        string 單位 = dt棧板.Rows[j]["單位"]?.ToString() ?? "";
                        string 合約編號 = dt棧板.Rows[j]["合約編號"]?.ToString() ?? "";
                        string 合約明細名稱 = dt棧板.Rows[j]["合約明細名稱"]?.ToString() ?? "";
                        string 入庫編號 = dt棧板.Rows[j]["入庫編號"]?.ToString() ?? "";
                        int 需求數量 = int.Parse(dt棧板.Rows[j]["數量"].ToString());

                        if (mysql.GetContractListDetail(合約編號, "", 合約明細名稱).Rows.Count <= 0)
                        {
                            MessageBox.Show($"此物料編號[{物料編號}]的合約明細名稱[{合約明細名稱}]不存在!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }

                        string 合約狀態 = HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED);
                        if (mysql.GetContractGoods(合約狀態, "", 合約編號, "", 合約明細名稱, 物料編號, "").Rows.Count <= 0)
                        {
                            MessageBox.Show($"此物料編號[{物料編號}]的已無正在執行的合約明細名稱[{合約明細名稱}] !", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }

                        DataTable dtMaterialInfo = mysql.GetMaterialInfo(物料編號, "", 客戶編號);
                        if (dtMaterialInfo.Rows.Count <= 0)
                        {
                            MessageBox.Show($"此物料編號[{物料編號}]無單位!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }

                        if (!dtMaterialInfo.Rows[0]["單位"].ToString().Equals(單位))
                        {
                            MessageBox.Show(
                                $"此物料編號[{物料編號}]的單位不相符! 預設=[{dtMaterialInfo.Rows[0]["單位"]}],實際=[{單位}]",
                                "錯誤",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                            return false;
                        }

                        DataTable dt庫存Mat = mysql.GetMaterial("", "", "", "", "", 入庫編號, 位置, "", true);
                        if (dt庫存Mat.Rows.Count <= 0)
                        {
                            MessageBox.Show($"此入庫編號=[{入庫編號}]已不存在!位置=[{位置}],物料編號=[{物料編號}]", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }

                        int 庫存量 = int.Parse(dt庫存Mat.Rows[0]["數量"].ToString());
                        DataTable dt出庫中 = mysql.GetStockOutListPallet("", "", "", "", 入庫編號);
                        int 所有出庫量 = dt出庫中.Rows.Count == 0
                            ? 0
                            : Convert.ToInt32(dt出庫中.AsEnumerable().Sum(r => Convert.ToInt32(r["數量"])));

                        if ((庫存量 - 所有出庫量) < 0)
                        {
                            MessageBox.Show(
                                $"入庫編號[{入庫編號}]的庫存量不夠!庫存量=[{庫存量}],所有出庫中數量=[{所有出庫量}]",
                                "警告",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return false;
                        }

                        string 已創建 = HelpFul_Enum.GetDescript(MATERIALS_TRANSFER_STATUS.CREATED);

                        DataTable dtMD = mysql.GetMaterialsTransferDetails(入庫編號);
                        if (dtMD.Rows.Count > 0)
                        {
                            string _單號 = dtMD.Rows[0]["單號"]?.ToString() ?? "";
                            DataTable dtM = mysql.GetMaterialsTransfer(_單號);
                            if (dtM.Rows.Count > 0)
                            {
                                string 狀態 = dtM.Rows[0]["狀態"]?.ToString() ?? "";
                                if (狀態.Equals(已創建))
                                {
                                    MessageBox.Show($"入庫編號[{入庫編號}]已經設定庫存轉移,不可出庫!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                                    return false;
                                }
                            }
                        }

                        DateTime d出庫日期 = DateTime.Parse(出庫日期).Date;
                        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                        bool b = db.StorageStatistics.Any(s =>
                            s.記帳日.Equals(d出庫日期) &&
                            s.客戶編號.Equals(客戶編號) &&
                            s.物料編號.Equals(物料編號) &&
                            s.合約編號.Equals(合約編號) &&
                            s.合約明細名稱.Equals(合約明細名稱));

                        if (!b)
                        {
                            MessageBox.Show($"此物料編號[{物料編號}]在[{d出庫日期}]尚無庫存!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }
                        else
                        {
                            var t = db.StorageStatistics.FirstOrDefault(s =>
                                s.記帳日.Equals(d出庫日期) &&
                                s.客戶編號.Equals(客戶編號) &&
                                s.物料編號.Equals(物料編號) &&
                                s.合約編號.Equals(合約編號) &&
                                s.合約明細名稱.Equals(合約明細名稱));

                            int 歷史出庫當日的庫存量 = t == null ? 0 : (int)t.結存貨品數量;

                            if ((歷史出庫當日的庫存量 - 所有出庫量) < 0)
                            {
                                MessageBox.Show(
                                    $"入庫編號[{入庫編號}]當日的庫存量不夠!歷史出庫當日的庫存量=[{歷史出庫當日的庫存量}],所有出庫中數量=[{所有出庫量}]",
                                    "警告",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                                return false;
                            }
                        }

                        DataTable dtCL = mysql.GetContractList(合約編號, "", 已創建, _出庫日期);
                        if (dtCL.Rows.Count <= 0)
                        {
                            MessageBox.Show(
                                $"物料編號[{物料編號}]的合約編號[{合約編號}]在[{DateTime.Parse(出庫日期).Date}]未執行!",
                                "錯誤",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                            return false;
                        }

                        if (db.BillingLists.Any(s =>
                            s.客戶編號.Equals(客戶編號) &&
                            s.結帳日起 <= _出庫日期 &&
                            s.結帳日迄 >= _出庫日期))
                        {
                            MessageBox.Show("此客戶在此日期已建立結帳單,不可出庫!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return false;
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                return false;
            }
        }

        private void btn匯出簽收單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataRowView row = grid出庫單.SelectedItem as DataRowView;
                if (row == null) return;

                string 單號 = row["單號"]?.ToString() ?? "";

                if (mysql.GetStockOutList(單號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此出庫單號已不存在![{單號}]", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (mysql.GetStockOutListMaterial(單號).Rows.Count <= 0)
                {
                    MessageBox.Show("此單號的所有物料已不存在! 請重新整理!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                列印出庫簽收單(單號);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        public static void 列印出庫簽收單(string 單號)
        {
            try
            {
                SQLDB mysql = new SQLDB();

                string pth出庫簽單 = mysql.GetEnvFolderPath() + SQLDB.出庫簽單;
                Workbook workbook = new Workbook();
                workbook.LoadFromFile(pth出庫簽單);
                Worksheet sheet = workbook.Worksheets[0];

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                StockOutList list = null;
                List<StockOutListMaterial> materials = new List<StockOutListMaterial>();
                List<StockOutListPallet> pallets = new List<StockOutListPallet>();

                DateTime 出庫日期;

                if (db.StockOutLists.Any(s => s.單號 == 單號))
                {
                    list = db.StockOutLists.FirstOrDefault(s => s.單號 == 單號);
                    出庫日期 = list?.出庫日期 ?? DateTime.Now;
                    materials = db.StockOutListMaterials.Where(s => s.單號 == 單號).ToList();
                    pallets = db.StockOutListPallets.Where(s => s.單號 == 單號).ToList();
                }
                else
                {
                    StockOutListHistory his = db.StockOutListHistories.FirstOrDefault(s => s.單號 == 單號);
                    if (his == null)
                    {
                        MessageBox.Show($"找不到出庫單資料![{單號}]", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    出庫日期 = his.出庫日期 ?? DateTime.Now;

                    list = new StockOutList
                    {
                        單號 = his.單號,
                        客戶編號 = his.客戶編號,
                        客戶名 = his.客戶名,
                        出庫日期 = his.出庫日期
                    };

                    materials = db.StockOutListMaterialHistories
                                  .Where(s => s.單號 == 單號)
                                  .Select(x => new StockOutListMaterial
                                  {
                                      單號 = x.單號,
                                      序號 = x.序號,
                                      物料編號 = x.物料編號,
                                      物料品名 = x.物料品名,
                                      總數量 = x.總數量,
                                      備註 = x.備註
                                  }).ToList();

                    pallets = db.StockOutListPalletHistories
                                .Where(s => s.單號 == 單號)
                                .Select(x => new StockOutListPallet
                                {
                                    單號 = x.單號,
                                    序號 = x.序號,
                                    次序號 = x.次序號,
                                    數量 = x.數量
                                }).ToList();
                }

                sheet.Range["B2"].Text = 單號;
                sheet.Range["J2"].DateTimeValue = 出庫日期;
                sheet.Range["J2"].Style.NumberFormat = "yyyy/MM/dd";

                int excelRow = 5;
                foreach (var m in materials.OrderBy(x => x.序號))
                {
                    int 總板數 = pallets.Count(p => p.序號 == m.序號);

                    sheet.Range["A" + excelRow].Text = m.序號.ToString();
                    sheet.Range["C" + excelRow].Text = m.物料編號 ?? "";
                    sheet.Range["F" + excelRow].Text = m.物料品名 ?? "";
                    sheet.Range["J" + excelRow].Text = Convert.ToString(m.總數量 ?? 0);
                    sheet.Range["L" + excelRow].Text = 總板數.ToString();
                    sheet.Range["N" + excelRow].Text = m.備註 ?? "";

                    excelRow++;
                }

                string saveFile = mysql.GetEnvFolderPath() +
                                  DateTime.Now.ToString("yyyyMMddHHmmss") +
                                  "-出庫簽收單.xlsx";

                workbook.SaveToFile(saveFile, ExcelVersion.Version2016);
                Process.Start(new ProcessStartInfo(saveFile) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void grid出庫單內容_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            try
            {
               

                if (e.PropertyName == "__撿貨")
                {
                    e.Column = CreateButtonColumn("撿貨", btn撿貨_Click);
                    return;
                }

                if (e.PropertyName == "__刪除")
                {
                    e.Column = CreateButtonColumn("刪除", btn刪除物料_Click);
                    return;
                }

                string[] hiddenColumns =
                {
                    "RowError", "RowState", "Table", "ItemArray", "HasErrors"
                };

                if (hiddenColumns.Contains(e.PropertyName))
                {
                    e.Cancel = true;
                    return;
                }

                string[] dateColumns = { "有效期限", "製造日期", "入庫日期", "出庫日期", "收貨日期" };
                if (dateColumns.Contains(e.PropertyName) && e.Column is DataGridTextColumn dateColumn)
                {
                    dateColumn.Binding = new Binding(e.PropertyName)
                    {
                        StringFormat = "yyyy/MM/dd"
                    };
                }

                if (e.Column is DataGridTextColumn textColumn)
                {
                    textColumn.IsReadOnly = true;
                    textColumn.ElementStyle = FindResource("DataGridTextLeftStyle") as Style;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private DataGridTemplateColumn CreateButtonColumn(string header, RoutedEventHandler clickHandler)
        {
            FrameworkElementFactory buttonFactory = new FrameworkElementFactory(typeof(Button));
            buttonFactory.SetValue(Button.ContentProperty, header);
            buttonFactory.SetValue(Button.WidthProperty, 88.0);
            buttonFactory.SetValue(Button.HeightProperty, 34.0);
            buttonFactory.SetValue(Button.PaddingProperty, new Thickness(8, 2, 8, 2));
            buttonFactory.SetValue(Button.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            buttonFactory.SetValue(Button.VerticalAlignmentProperty, VerticalAlignment.Center);

            if (header == "刪除")
                buttonFactory.SetValue(Button.StyleProperty, FindResource("GridDangerButtonStyle"));
            else
                buttonFactory.SetValue(Button.StyleProperty, FindResource("GridActionButtonStyle"));

            buttonFactory.AddHandler(Button.ClickEvent, clickHandler);

            DataTemplate template = new DataTemplate
            {
                VisualTree = buttonFactory
            };

            return new DataGridTemplateColumn
            {
                Header = header,
                CellTemplate = template,
                Width = 110
            };
        }

        private void grid棧板_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            try
            {
                string header = e.PropertyName ?? string.Empty;

                if (header == "PDA掃描上傳" || header == "派送日期" || header == "派送人員")
                {
                    e.Cancel = true;
                }
                string[] hiddenColumns =
                {
                    "RowError", "RowState", "Table", "ItemArray", "HasErrors"
                };

                if (hiddenColumns.Contains(e.PropertyName))
                {
                    e.Cancel = true;
                    return;
                }

                string[] dateColumns = { "有效期限", "製造日期", "入庫日期", "出庫日期", "收貨日期" };
                if (dateColumns.Contains(e.PropertyName) && e.Column is DataGridTextColumn dateColumn)
                {
                    dateColumn.Binding = new Binding(e.PropertyName)
                    {
                        StringFormat = "yyyy/MM/dd"
                    };
                }

                if (e.Column is DataGridTextColumn textColumn)
                {
                    textColumn.IsReadOnly = true;
                    textColumn.ElementStyle = FindResource("DataGridTextLeftStyle") as Style;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
    }
}