using Spire.Xls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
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
using VisualStudioDocking.UserControls.General;

namespace VisualStudioDocking.UserControls.轉入庫作業
{
    /// <summary>
    /// Interaction logic for U入庫單建立.xaml
    /// </summary>
    public partial class U入庫單建立 : UserControl, INotifyPropertyChanged
    {

        //private string _title = "";

        //public string Title
        //{
        //    get => _title;
        //    set => SetProperty(ref _title, value);
        //}

        public event PropertyChangedEventHandler PropertyChanged;

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value))
                return false;

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }

        private readonly SQLDB mysql = new SQLDB();
        private DataTable dt客戶名 = null;
        private bool _initialized;
        private bool interLock添加物料 = false;
        private bool 交易紀錄成功 = false;
        private Win背景執行進度表 mProgress = null;


        public U入庫單建立()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (_initialized) return;
            _initialized = true;

            Loading客戶名();

            cbo狀態.Items.Clear();
            cbo狀態.Items.Add(HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL));
            cbo狀態.SelectedIndex = 0;

            col添加物料.Visibility = Visibility.Visible;
            col刪除.Visibility = Visibility.Visible;
            col配位.Visibility = Visibility.Visible;

            UpdateGrid入庫單();
            UpdateGrid入庫單內容();
            UpdateGrid棧板();
        }

        private void Loading客戶名()
        {
            dt客戶名 = mysql.GetCustomerInfo();
            var dtSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名");
            cbo客戶編號.ItemsSource = dtSource.DefaultView;
            cbo客戶編號.SelectedIndex = -1;
        }

        public void UpdateGrid入庫單()
        {
            string 狀態 = cbo狀態.Text ?? string.Empty;
            string 客戶編號 = cbo客戶編號.SelectedValue?.ToString() ?? string.Empty;

            DataTable dtTmp = mysql.GetStockInList("", 客戶編號, 狀態);
            DataTable dtShow = dtTmp.DefaultView.ToTable(true, "單號", "客戶編號", "客戶名稱", "合約編號", "創建人員", "收貨日期", "入庫日期", "狀態");
            dg入庫單.ItemsSource = dtShow.DefaultView;

            bool canAddMaterial = 狀態.Equals(HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED));
            col添加物料.Visibility = canAddMaterial ? Visibility.Visible : Visibility.Collapsed;

            if (dg入庫單.Items.Count > 0 && dg入庫單.SelectedIndex < 0)
                dg入庫單.SelectedIndex = 0;
        }

        private void UpdateGrid入庫單內容()
        {
            string 狀態 = cbo狀態.Text ?? string.Empty;
            string 單號 = GetSelectedValue(dg入庫單, "單號");

            if (string.IsNullOrWhiteSpace(單號))
            {
                dg入庫單內容.ItemsSource = null;
                return;
            }

            DataTable dtTmp = mysql.GetStockInListMaterial(單號);
            dg入庫單內容.ItemsSource = dtTmp.DefaultView;

            bool canEdit = 狀態.Equals(HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED));
            col刪除.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            col配位.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;

            if (dg入庫單內容.Items.Count > 0 && dg入庫單內容.SelectedIndex < 0)
                dg入庫單內容.SelectedIndex = 0;
        }

        private void UpdateGrid棧板()
        {
            string 單號 = GetSelectedValue(dg入庫單, "單號");
            string 序號 = GetSelectedValue(dg入庫單內容, "序號");

            if (string.IsNullOrWhiteSpace(單號) || string.IsNullOrWhiteSpace(序號))
            {
                dg棧板.ItemsSource = null;
                txtPalletSummary.Text = string.Empty;
                return;
            }

            DataTable dtTmp = mysql.GetStockInListPallet(單號, 序號);
            dg棧板.ItemsSource = dtTmp.DefaultView;

            decimal total = 0;
            foreach (DataRow row in dtTmp.Rows)
            {
                if (decimal.TryParse(row["數量"]?.ToString(), out decimal qty))
                    total += qty;
            }
            txtPalletSummary.Text = $"總數量 = {total}";
        }

        private void dg入庫單_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateGrid入庫單內容();
            UpdateGrid棧板();
        }

        private void dg入庫單內容_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateGrid棧板();
        }

        private void btn過濾_Click(object sender, RoutedEventArgs e)
        {
            UpdateGrid入庫單();
            UpdateGrid入庫單內容();
            UpdateGrid棧板();
        }

        private void btn重新整理_Click(object sender, RoutedEventArgs e)
        {
            UpdateGrid入庫單();
            UpdateGrid入庫單內容();
            UpdateGrid棧板();
        }

        private void cbo狀態_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_initialized) return;
            UpdateGrid入庫單();
            UpdateGrid入庫單內容();
            UpdateGrid棧板();
        }

        private void btn建立入庫單_Click(object sender, RoutedEventArgs e)
        {
            var f = new W入庫單新增表頭();
            if (f.ShowDialog() == true)
                UpdateGrid入庫單();
        }

        private void Btn添加物料_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (interLock添加物料) return;
                interLock添加物料 = true;

                DataRowView row = GetRowViewFromSender(sender);
                if (row == null) return;

                string 單號 = row["單號"].ToString();
                string 客戶編號 = row["客戶編號"].ToString();
                string 合約編號 = row["合約編號"].ToString();

                if (mysql.GetStockInList(單號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此入庫單號已不存在![{單號}]", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                dg入庫單.SelectedItem = row;

                var f = new W入庫單新增多物料(單號, 客戶編號, 合約編號);
                if (f.ShowDialog() == true)
                    UpdateGrid入庫單內容();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
            finally
            {
                interLock添加物料 = false;
            }
        }

        private void Btn刪除物料_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataRowView row = GetRowViewFromSender(sender);
                if (row == null) return;

                string 單號 = GetSelectedValue(dg入庫單, "單號");
                string 序號 = row["序號"].ToString();

                if (string.IsNullOrWhiteSpace(單號)) return;

                if (mysql.GetStockInList(單號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此入庫單號已不存在![{單號}]", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (mysql.GetStockInListMaterial(單號, "", 序號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此序號已不存在![{序號}]", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (MessageBox.Show("確定要刪除此物料?", "警告!", MessageBoxButton.OKCancel, MessageBoxImage.Warning) != MessageBoxResult.OK)
                    return;

                int i序號 = int.Parse(序號);

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    List<StockInListPallet> plist = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.序號 == i序號).ToList();
                    foreach (StockInListPallet p in plist)
                    {
                        Loc c = db.Locs.FirstOrDefault(s => s.位置.Equals(p.位置));
                        if (c != null) c.狀態 = "";
                    }
                    db.SaveChanges();
                }

                mysql.DeleteStockInListMaterial(單號, 序號);
                mysql.DeleteStockInListPallet(單號, 序號);

                int 序號j = 0;
                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    List<StockInListMaterial> mlist = db.StockInListMaterials.Where(s => s.單號.Equals(單號)).OrderBy(s => s.序號).ToList();
                    foreach (StockInListMaterial m in mlist)
                    {
                        int 舊序號 = m.序號;
                        int 新序號 = ++序號j;
                        mysql.UpdateStockInListMaterial(單號, 舊序號, 新序號);
                        mysql.UpdateStockInListPallet(單號, 舊序號, 新序號);
                    }
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    foreach (StockInListPallet p in db.StockInListPallets.Where(s => s.單號.Equals(單號)).ToList())
                    {
                        p.入庫編號 = 單號 + "_" + p.序號 + "_" + p.次序號;
                    }
                    db.SaveChanges();
                }

                UpdateGrid入庫單內容();
                UpdateGrid棧板();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Btn配位_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataRowView row = GetRowViewFromSender(sender);
                if (row == null) return;

                string 單號 = GetSelectedValue(dg入庫單, "單號");
                string 客戶編號 = GetSelectedValue(dg入庫單, "客戶編號");
                string 合約編號 = GetSelectedValue(dg入庫單, "合約編號");
                string 序號 = row["序號"].ToString();

                if (mysql.GetStockInList(單號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此入庫單號已不存在![{單號}]", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (mysql.GetStockInListMaterial(單號, "", 序號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此序號已不存在![{序號}]", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string 物料編號 = row["物料編號"].ToString();
                string 物料品名 = row["物料品名"].ToString();
                int 總板數 = int.Parse(row["總板數"].ToString());
                int 總數量 = int.Parse(row["總數量"].ToString());

                dg入庫單內容.SelectedItem = row;

                var f = new W入庫單新增棧板(單號, 序號, 客戶編號, 合約編號, 物料編號, 物料品名, 總板數, 總數量);
                if (f.ShowDialog() == true)
                    UpdateGrid棧板();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn修改入庫單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string 單號 = GetSelectedValue(dg入庫單, "單號");
                string 狀態 = GetSelectedValue(dg入庫單, "狀態");
                if (string.IsNullOrWhiteSpace(單號)) return;

                if (mysql.GetStockInList(單號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此入庫單號已不存在![{單號}]", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!狀態.Equals(HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED)))
                {
                    MessageBox.Show("此單狀態非已創建,不可修改", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var f = new W入庫單新增表頭(單號);
                if (f.ShowDialog() == true)
                    UpdateGrid入庫單();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn刪除入庫單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string 單號 = GetSelectedValue(dg入庫單, "單號");
                string 狀態 = GetSelectedValue(dg入庫單, "狀態");
                if (string.IsNullOrWhiteSpace(單號)) return;

                if (mysql.GetStockInList(單號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此入庫單號已不存在![{單號}]", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (狀態 == HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED))
                {
                    MessageBox.Show("此單已結單 需從歷史資料刪除!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (MessageBox.Show("確定要刪除此入庫單?", "警告!", MessageBoxButton.OKCancel, MessageBoxImage.Warning) != MessageBoxResult.OK)
                    return;

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    List<StockInList> s = db.StockInLists.Where(x => x.單號.Equals(單號)).ToList();
                    List<StockInListMaterial> materials = db.StockInListMaterials.Where(x => x.單號.Equals(單號)).ToList();
                    List<StockInListPallet> pallets = db.StockInListPallets.Where(x => x.單號.Equals(單號)).ToList();

                    foreach (StockInListPallet p in pallets)
                    {
                        Loc c = db.Locs.FirstOrDefault(x => x.位置.Equals(p.位置));
                        if (c != null) c.狀態 = "";
                    }

                    db.StockInLists.RemoveRange(s);
                    db.StockInListMaterials.RemoveRange(materials);
                    db.StockInListPallets.RemoveRange(pallets);
                    db.SaveChanges();
                }

                btn重新整理_Click(sender, e);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private async void btn執行_Click(object sender, RoutedEventArgs e)
        {
            string 單號 = GetSelectedValue(dg入庫單, "單號");
            if (string.IsNullOrWhiteSpace(單號))
            {
                MessageBox.Show("尚未選擇入庫單", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!btn執行.IsEnabled) return;
            btn執行.IsEnabled = false;

            try
            {
                mProgress = new Win背景執行進度表();
                mProgress.bw.DoWork += Run執行;
                mProgress.bw.RunWorkerCompleted += Run結束;
                mProgress.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                mProgress.Show();
                mProgress.bw.RunWorkerAsync(單號);
            }
            catch
            {
                btn執行.IsEnabled = true;
                throw;
            }
        }

        private void Run結束(object sender, RunWorkerCompletedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                btn執行.IsEnabled = true;
                MessageBox.Show(交易紀錄成功 ? "交易紀錄成功!" : "交易紀錄失敗!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
            });
        }

        private void Run執行(object sender, DoWorkEventArgs e)
        {
            string 單號 = e.Argument?.ToString() ?? string.Empty;

            try
            {
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                if (!檢查即時資料正確(單號))
                {
                    交易紀錄成功 = false;
                    goto LeaveSend;
                }

                交易紀錄成功 = true;

                Confirm入庫(單號);
                mysql.UpdateStockInListStatus(單號, HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED));
                mysql.UpdateStockInListPalletStatus(單號, HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED));
                mysql.MoveToHistoryTable(單號, RCMD.STKIN);

                Dispatcher.Invoke(() =>
                {
                    UpdateGrid入庫單();
                    UpdateGrid入庫單內容();
                    UpdateGrid棧板();
                });

            LeaveSend:
                mysql.CommitTransaction();
            }
            catch (Exception ex)
            {
                交易紀錄成功 = false;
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

        private bool 檢查即時資料正確(string 單號)
        {
            DataTable dt入庫單 = mysql.GetStockInList(單號);
            if (dt入庫單.Rows.Count <= 0)
            {
                DataTable dt歷史入庫單 = mysql.GetStockInListHistory(單號);
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show(
                        dt歷史入庫單.Rows.Count <= 0
                            ? $"此入庫單號已不存在![{單號}]"
                            : "此入庫單號已結束作業,進入歷史表單!",
                        "警告!",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                });
                return false;
            }

            string 入庫日期 = DateTime.Parse(dt入庫單.Rows[0]["入庫日期"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
            int diffdays = (DateTime.Parse(入庫日期).Date - DateTime.Now.Date).Days;
            if (diffdays > 0)
            {
                Dispatcher.Invoke(() => MessageBox.Show($"尚未到入庫日期! 尚有[{diffdays}]天", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning));
                return false;
            }

            string 客戶編號 = dt入庫單.Rows[0]["客戶編號"].ToString();
            string 合約編號 = dt入庫單.Rows[0][MaterialType.合約編號].ToString();

            if (mysql.GetCustomerInfo(客戶編號).Rows.Count <= 0)
            {
                Dispatcher.Invoke(() => MessageBox.Show($"此客戶編號已不存在![{客戶編號}]", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning));
                return false;
            }
            if (mysql.GetContractList(合約編號, 客戶編號, HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED)).Rows.Count <= 0)
            {
                Dispatcher.Invoke(() => MessageBox.Show($"此合約編號未執行![{合約編號}]", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning));
                return false;
            }

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                DateTime _入庫日期 = DateTime.Parse(入庫日期);
                DataTable dtContractList = mysql.GetContractList(合約編號, "", "", _入庫日期);
                if (dtContractList.Rows.Count <= 0)
                {
                    Dispatcher.Invoke(() => MessageBox.Show($"此入庫日期[{入庫日期}]無此合約編號![{合約編號}]", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning));
                    return false;
                }

                if (db.BillingLists.Any(s => s.客戶編號.Equals(客戶編號) && s.結帳日起 <= _入庫日期 && s.結帳日迄 >= _入庫日期))
                {
                    Dispatcher.Invoke(() => MessageBox.Show("此客戶在此日期已建立結帳單,不可新增入庫單!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error));
                    return false;
                }

                
                Dictionary<string, string> dic位置 = new Dictionary<string, string>();
                DataTable dt入庫單內容 = mysql.GetStockInListMaterial(單號);

                if (dt入庫單內容.Rows.Count == 0)
                {
                    Dispatcher.Invoke(() => MessageBox.Show("入庫單內容為空!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error));
                    return false;
                }

              
                for (int i = 0; i < dt入庫單內容.Rows.Count; i++)
                {
                    string 物料編號 = dt入庫單內容.Rows[i]["物料編號"].ToString();
                    string 物料品名 = dt入庫單內容.Rows[i]["物料品名"].ToString();
                    string 序號 = dt入庫單內容.Rows[i]["序號"].ToString();

                    if (!db.MaterialInfoes.Any(s => s.客戶編號.Equals(客戶編號) && s.物料編號.Equals(物料編號) && s.物料品名.Equals(物料品名)))
                    {
                        Dispatcher.Invoke(() => MessageBox.Show($"此物料編號[{物料編號}]和物料品名[{物料品名}]已不存在於物料建構!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error));
                        return false;
                    }
                    if (!db.ContractGoods.Any(s => s.客戶編號.Equals(客戶編號) && s.物料編號.Equals(物料編號)))
                    {
                        Dispatcher.Invoke(() => MessageBox.Show($"此物料編號[{物料編號}]和物料品名[{物料品名}]已不存在於合約!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error));
                        return false;
                    }

                    int 總數量 = int.Parse(dt入庫單內容.Rows[i]["總數量"].ToString());
                    int 總板數 = int.Parse(dt入庫單內容.Rows[i]["總板數"].ToString());
                    DataTable dt棧板 = mysql.GetStockInListPallet(單號, 序號, 物料編號);

                    if (dt棧板.Rows.Count != 總板數)
                    {
                        Dispatcher.Invoke(() => MessageBox.Show($"物料編號[{物料編號}]的棧板數不相符!總板數=[{總板數}],實際棧板數=[{dt棧板.Rows.Count}]", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning));
                        return false;
                    }
                    if (dt棧板.Rows.Count ==0 )
                    {
                        Dispatcher.Invoke(() => MessageBox.Show($"物料編號[{物料編號}]的棧板數為0", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning));
                        return false;
                    }

                    int sum = 0;
                    bool 棧板檢測 = false;
                    for (int j = 0; j < dt棧板.Rows.Count; j++)
                    {
                        string 合約明細名稱 = dt棧板.Rows[j]["合約明細名稱"].ToString();
                        string 位置 = dt棧板.Rows[j]["位置"].ToString();
                        string 單位 = dt棧板.Rows[j]["單位"].ToString();
                        string 租賃棧板 = dt棧板.Rows[j]["租賃棧板"].ToString();
                        int 數量 = int.Parse(dt棧板.Rows[j]["數量"].ToString());

                        if (mysql.GetLocationInfo(位置).Rows.Count <= 0)
                        {
                            Dispatcher.Invoke(() => MessageBox.Show($"此儲位已不存在![{位置}]", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error));
                            return false;
                        }
                        if (租賃棧板.Equals("Y") && !棧板檢測)
                        {
                            DataTable dtTmp = mysql.GetPalletRentContract(客戶編號, HelpFul_Enum.GetDescript(PALLET_CONTRACT_STATUS.CREATED), 入庫日期);
                            if (dtTmp.Rows.Count <= 0)
                            {
                                Dispatcher.Invoke(() => MessageBox.Show("此客戶於此入庫日期無訂定棧板合約!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error));
                                return false;
                            }
                            棧板檢測 = true;
                        }

                        DataTable dtMaterialInfo = mysql.GetMaterialInfo(物料編號, "", 客戶編號);
                        if (dtMaterialInfo.Rows.Count <= 0)
                        {
                            Dispatcher.Invoke(() => MessageBox.Show($"此物料編號[{物料編號}]無單位!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error));
                            return false;
                        }
                        if (!dtMaterialInfo.Rows[0]["單位"].ToString().Equals(單位))
                        {
                            Dispatcher.Invoke(() => MessageBox.Show($"此物料編號[{物料編號}]的單位不相符! 預設=[{dtMaterialInfo.Rows[0]["單位"]}],實際=[{單位}]", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error));
                            return false;
                        }
                        if (mysql.GetContractListDetail(合約編號, "", 合約明細名稱).Rows.Count <= 0)
                        {
                            Dispatcher.Invoke(() => MessageBox.Show($"此合約明細名稱[{合約明細名稱}]已不存在!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error));
                            return false;
                        }
                        if (mysql.GetMaterial("", "", "", "", "", "", 位置, "", true).Rows.Count > 0)
                        {
                            Dispatcher.Invoke(() => MessageBox.Show($"此位置[{位置}]已存在物料!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error));
                            return false;
                        }
                        if (dic位置.ContainsKey(位置))
                        {
                            Dispatcher.Invoke(() => MessageBox.Show($"儲位重複![{位置}]", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error));
                            return false;
                        }
                        dic位置.Add(位置, 位置);
                        sum += 數量;
                    }

                    if (總數量 != sum)
                    {
                        Dispatcher.Invoke(() => MessageBox.Show($"物料編號[{物料編號}]的總數量不相符!總數量=[{總數量}],實際數量=[{sum}]", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning));
                        return false;
                    }

                    if (_入庫日期.Date == DateTime.Now.Date)
                    {
                        string 已執行 = HelpFul_Enum.GetDescript(CONTRACT_GOOD_TRANSFER_STATUS.EXECUTED);
                        DateTime 今日結束時間 = DateTime.Parse(DateTime.Now.Date.ToString("yyyy-MM-dd") + " 23:59:59");
                        if (mysql.GetContractGoodsTransfers(物料編號, 已執行, 今日結束時間).Rows.Count > 0)
                        {
                            Dispatcher.Invoke(() => MessageBox.Show($"此物料編號[{物料編號}]今日已執行換約,不可再入庫!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning));
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        private bool Confirm入庫(string 單號)
        {
            try
            {
                DataTable dtStkInList = mysql.GetStockInList(單號);
                string 收貨日期 = DateTime.Parse(dtStkInList.Rows[0]["收貨日期"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
                string 入庫日期 = DateTime.Parse(dtStkInList.Rows[0]["入庫日期"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
                string 創建人員 = dtStkInList.Rows[0]["創建人員"].ToString();
                string 紀錄時間 = 入庫日期;

                DataTable dtPallet = mysql.GetStockInListPallet(單號);
                if (mProgress != null)
                    mProgress.records_count = dtPallet.Rows.Count;

                for (int i = 0; i < dtPallet.Rows.Count; i++)
                {
                    string 客戶編號 = dtPallet.Rows[i]["客戶編號"].ToString();
                    string 入庫編號 = dtPallet.Rows[i]["入庫編號"].ToString();
                    string 物料編號 = dtPallet.Rows[i]["物料編號"].ToString();
                    string 物料品名 = dtPallet.Rows[i]["物料品名"].ToString();
                    string 合約編號 = dtPallet.Rows[i]["合約編號"].ToString();
                    string 合約明細名稱 = dtPallet.Rows[i]["合約明細名稱"].ToString();
                    string 棧板類型 = dtPallet.Rows[i]["棧板類型"].ToString();
                    string 管制碼 = dtPallet.Rows[i]["管制碼"].ToString();
                    string 位置 = dtPallet.Rows[i]["位置"].ToString();
                    string 單位 = dtPallet.Rows[i]["單位"].ToString();
                    string 有效期限 = DateTime.Parse(dtPallet.Rows[i]["有效期限"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
                    string 製造日期 = DateTime.Parse(dtPallet.Rows[i]["製造日期"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
                    string 說明 = dtPallet.Rows[i]["說明"].ToString();
                    int 到期通知 = (int)dtPallet.Rows[i]["到期通知"];

                    if (mProgress != null)
                    {
                        mProgress.current_record = i + 1;
                        mProgress.bw.ReportProgress((int)((double)mProgress.current_record / Math.Max(1, mProgress.records_count) * 100));
                        mProgress.目前工作項目 = 物料編號 + ":" + 物料品名;
                    }

                    DataTable dtPrice = mysql.GetContractListDetail(合約編號, "", 合約明細名稱);
                    string 倉租單價 = dtPrice.Rows[0]["倉租單價"].ToString();
                    string 入庫單價 = dtPrice.Rows[0]["入庫單價"].ToString();
                    string 出庫單價 = dtPrice.Rows[0]["出庫單價"].ToString();

                    int 入庫滿板一板貨品數量 = int.Parse(dtPallet.Rows[i]["數量"].ToString());
                    int 出庫滿板一板貨品數量 = 0;
                    int 入庫不滿板貨品數量 = 0;
                    int 出庫不滿板貨品數量 = 0;
                    int 棧板租還 = dtPallet.Rows[i]["租賃棧板"].ToString().Equals("Y") ? 1 : 0;

                    mysql.InsertStorageTransactionLog(
                        客戶編號, 入庫編號, "", 物料編號, 合約編號, 合約明細名稱,
                        紀錄時間,
                        入庫滿板一板貨品數量, 出庫滿板一板貨品數量,
                        入庫不滿板貨品數量, 出庫不滿板貨品數量, 棧板租還,
                        float.Parse(倉租單價), float.Parse(入庫單價), float.Parse(出庫單價), 0, 0);

                    mysql.InsertMaterial(
                        物料編號, 入庫編號, 物料品名,
                        合約編號, 合約明細名稱, 棧板類型, dtPallet.Rows[i]["租賃棧板"].ToString(), 管制碼, 位置,
                        客戶編號, 入庫滿板一板貨品數量.ToString(), "0",
                        單位,
                        收貨日期,
                        入庫日期,
                        製造日期,
                        有效期限,
                        到期通知,
                        說明,
                        "", "");

                    mysql.InsertStockInListChgLog(
                        單號, 入庫編號, 創建人員, 物料編號, 物料品名,
                        合約編號, 合約明細名稱, 客戶編號,
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "新建入庫");

                    mysql.UpdateStockInListPalletStatus(單號, HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED));
                }

                return true;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw;
            }
        }

        private void btn匯出簽收單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string 單號 = GetSelectedValue(dg入庫單, "單號");
                if (string.IsNullOrWhiteSpace(單號)) return;

                if (mysql.GetStockInList(單號).Rows.Count <= 0)
                {
                    MessageBox.Show($"此入庫單號已不存在![{單號}]", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (mysql.GetStockInListMaterial(單號).Rows.Count <= 0)
                {
                    MessageBox.Show("此單號的所有物料已不存在! 請重新整理!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                列印入庫簽收單(單號);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        public static void 列印入庫簽收單(string 單號)
        {
            SQLDB mysql = new SQLDB();
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            StockInList inLinst = new StockInList();
            List<StockInListMaterial> materials = new List<StockInListMaterial>();
            DateTime 入庫日期;

            if (db.StockInLists.Any(s => s.單號.Equals(單號)))
            {
                inLinst = db.StockInLists.First(s => s.單號.Equals(單號));
                入庫日期 = (DateTime)inLinst.入庫日期;
                materials = db.StockInListMaterials.Where(b => b.單號.Equals(inLinst.單號)).ToList();
            }
            else if (db.StockInListHistories.Any(s => s.單號.Equals(單號)))
            {
                StockInListHistory t = db.StockInListHistories.First(s => s.單號.Equals(單號));
                入庫日期 = (DateTime)t.入庫日期;
                List<StockInListMaterialHistory> mhis = db.StockInListMaterialHistories.Where(s => s.單號.Equals(單號)).ToList();
                MyClone.CloneDifferentClass(t, inLinst);
                foreach (StockInListMaterialHistory d in mhis)
                {
                    StockInListMaterial tmp = new StockInListMaterial();
                    MyClone.CloneDifferentClass(d, tmp);
                    materials.Add(tmp);
                }
            }
            else
            {
                MessageBox.Show("此單號已不存在入庫單編輯或入庫單歷史! 請重新整理!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string pth入庫簽單 = mysql.GetEnvFolderPath() + SQLDB.入庫簽單;
            Workbook workbook = new Workbook();
            workbook.LoadFromFile(pth入庫簽單);
            Worksheet sheet = workbook.Worksheets[0];

            if (MyStaticValues.login_公司別 == 登入公司別.TsunChuA ||
                MyStaticValues.login_公司別 == 登入公司別.TsunChuB ||
                MyStaticValues.login_公司別 == 登入公司別.TsunChuC ||
                MyStaticValues.login_公司別 == 登入公司別.JAHer)
            {
                sheet.Range["G2"].Text = "客戶編號:" + inLinst.客戶編號;
                sheet.Range["G3"].Text = "客戶名稱:" + inLinst.客戶名稱;
                sheet.Range["M2"].Text = "入貨單號:" + inLinst.單號;
                sheet.Range["M3"].Text = "入貨日期:" + DateTime.Now.ToString("yyyy/MM/dd");
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.Taijinn)
            {
                sheet.Range["G3"].Text = "客戶編號:" + inLinst.客戶編號;
                sheet.Range["G5"].Text = "客戶名稱:" + inLinst.客戶名稱;
                sheet.Range["M3"].Text = "入貨單號:" + inLinst.單號;
                sheet.Range["M5"].Text = "入貨日期:" + DateTime.Now.ToString("yyyy/MM/dd");
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.GinXian)
            {
                sheet.Range["G3"].Text = "客戶編號:" + inLinst.客戶編號;
                sheet.Range["G4"].Text = "客戶名稱:" + inLinst.客戶名稱;
                sheet.Range["M3"].Text = "入貨單號:" + inLinst.單號;
                sheet.Range["M4"].Text = "入貨日期:" + 入庫日期.ToString("yyyy/MM/dd");
            }

            if (MyStaticValues.login_公司別 == 登入公司別.TsunChuA)
            {
                sheet.Range["H1"].Text = "A倉";
                sheet.Range["A3"].Text = "TEL:04-8893666   FAX:04-8890700";
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.TsunChuB)
            {
                sheet.Range["H1"].Text = "B倉";
                sheet.Range["A3"].Text = "TEL:04-8893666   FAX:04-8890600";
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.TsunChuC)
            {
                sheet.Range["H1"].Text = "C倉";
                sheet.Range["A3"].Text = "TEL:04-8893666   FAX:04-8890500";
            }

            int excelRow = 6;
            if (MyStaticValues.login_公司別 == 登入公司別.Taijinn)
                excelRow = 9;

            foreach (StockInListMaterial m in materials)
            {
                int lastColumn = sheet.LastColumn;
                int firstColumn = sheet.FirstColumn;
                sheet.InsertRow(excelRow + 1, 1);

                CellRange originDataRang = sheet.Range[excelRow, firstColumn, excelRow, lastColumn];
                CellRange targetDataRang = sheet.Range[excelRow + 1, firstColumn, excelRow + 1, lastColumn];
                sheet.Copy(originDataRang, targetDataRang, true);
                targetDataRang.Clear(ExcelClearOptions.ClearContent);

                for (int j = firstColumn; j < lastColumn; j++)
                {
                    if (originDataRang[excelRow, j].HasMerged)
                    {
                        CellRange area = originDataRang[excelRow, j].MergeArea;
                        sheet.Range[area.Row + 1, area.Column, area.Row + 1, area.Column + area.ColumnCount - 1].Merge();
                    }
                }

                string 序號 = m.序號.ToString();
                string 物料編號 = m.物料編號;
                string 物料品名 = m.物料品名;
                string 總數量 = m.總數量.ToString();
                string 總板數 = m.總板數.ToString();
                string 備註 = m.備註?.ToString() ?? string.Empty;

                //DataTable dtTmp = mysql.GetMaterialInfo(物料編號, "", inLinst.客戶編號);
                //string 單位 = dtTmp != null && dtTmp.Rows.Count > 0
                //            ? dtTmp.Rows[0]["單位"]?.ToString() ?? ""
                //            : "";

                sheet.Range["A" + excelRow].Text = 序號;
                sheet.Range["C" + excelRow].Text = 物料編號;
                sheet.Range["F" + excelRow].Text = 物料品名;
                sheet.Range["J" + excelRow].Text = 總數量;
                sheet.Range["L" + excelRow].Text = 總板數;
                sheet.Range["N" + excelRow].Text = 備註;

                sheet.Range["A" + excelRow].Style.Font.Size = 12;
                sheet.Range["C" + excelRow].Style.Font.Size = 12;
                sheet.Range["F" + excelRow].Style.Font.Size = 12;
                sheet.Range["J" + excelRow].Style.Font.Size = 12;
                sheet.Range["L" + excelRow].Style.Font.Size = 12;
                sheet.Range["N" + excelRow + ":O" + excelRow].Style.Font.Size = 12;

                sheet.Range["C" + excelRow].AutoFitColumns();
                sheet.Range["F" + excelRow].AutoFitColumns();

                excelRow += 1;
            }

            sheet.Range[excelRow, 1, excelRow + 1, 15].Clear(ExcelClearOptions.ClearAll);
            string saveFile = mysql.GetEnvFolderPath() + DateTime.Now.ToString("yyyyMMddHHmmss") + "-入庫簽收單.xlsx";
            workbook.SaveToFile(saveFile, ExcelVersion.Version2016);
            Process.Start(saveFile);
        }
        private void DataGrid_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            e.Handled = true;

            var eventArg = new MouseWheelEventArgs(
                e.MouseDevice,
                e.Timestamp,
                e.Delta);

            eventArg.RoutedEvent = UIElement.MouseWheelEvent;
            eventArg.Source = sender;

            if (Parent is UIElement parent)
            {
                parent.RaiseEvent(eventArg);
            }
        }
        private void DataGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            string header = e.PropertyName ?? string.Empty;

            if (header == "PDA掃描上傳" || header == "派送日期" || header == "派送人員")
            {
                e.Cancel = true;
            }
            if (header == "收貨日期" || header == "入庫日期" || header == "出庫日期" || header == "有效期限" || header == "製造日期" || header == "有限期限")
            {
                if (e.Column is DataGridTextColumn textColumn && textColumn.Binding is Binding binding)
                    binding.StringFormat = "yyyy/MM/dd";
            }
            // 只處理 dg入庫單內容
            if (sender is DataGrid dg && dg.Name == "dg入庫單內容")
            {
                //e.Column.CellStyle = (Style)FindResource("ForceCenterCellStyle");

                //if (e.Column is DataGridBoundColumn boundColumn)
                //{
                //    boundColumn.ElementStyle = (Style)FindResource("DataGridTextCenterStyle");
                //}
            }
        }

        private static DataRowView GetRowViewFromSender(object sender)
        {
            return (sender as FrameworkElement)?.DataContext as DataRowView;
        }

        private static string GetSelectedValue(DataGrid grid, string columnName)
        {
            if (grid?.SelectedItem is DataRowView row && row.Row.Table.Columns.Contains(columnName))
                return row[columnName]?.ToString() ?? string.Empty;
            return string.Empty;
        }
    }
}
