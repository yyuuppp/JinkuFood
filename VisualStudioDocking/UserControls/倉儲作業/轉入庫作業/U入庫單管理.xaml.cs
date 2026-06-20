using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
using VisualStudioDocking.UserControls.修改作業;
using VisualStudioDocking.UserControls.基本資料設定;
using VisualStudioDocking.UserControls.轉出庫作業;

namespace VisualStudioDocking.UserControls.轉入庫作業
{
    /// <summary>
    /// Interaction logic for U入庫單管理.xaml
    /// </summary>
    public partial class U入庫單管理 : UserControl, INotifyPropertyChanged
    {

        private string _title = "";

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value))
                return false;

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }

        private RCMD mRCMD;
        private SQLDB mysql = new SQLDB();
        private bool onload = false;
        private DataTable dt客戶名;
        private DataTable dt物料品名;

         
        public U入庫單管理(PaneViewModel pane)
        {
            InitializeComponent();
            //mRCMD = rcmd;

            if (pane.Header.Contains(HelpFul_Enum.GetDescript(RCMD.STKIN)))
            {
                mRCMD = RCMD.STKIN;
                this.Title = HelpFul_Enum.GetDescript(RCMD.STKIN) ;
            }
            else
            {
                mRCMD = RCMD.STKOT;
                this.Title = HelpFul_Enum.GetDescript(RCMD.STKOT) ;
            }
            Loaded += Win倉儲作業_入庫單管理_Loaded;
            this.DataContext = this; 
        }

        public void ChangeRCMD(RCMD rcmd)
        {
            mRCMD = rcmd;
        }

        private void Win倉儲作業_入庫單管理_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadingData();
                Loading客戶名();

                this.Title = "入庫單管理";

                if (mRCMD == RCMD.STKOT)
                {
                    btn修改棧板租借.IsEnabled = false;
                    this.Title = "出庫單管理";
                }

                onload = true;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void LoadingData()
        {
            try
            {
                dt開始時間.SelectedDate = DateTime.Now.AddDays(-7);
                dt結束時間.SelectedDate = DateTime.Now;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading客戶名()
        {
            dt客戶名 = mysql.GetCustomerInfo();

            if (dt客戶名 == null) return;

            var dtSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名");
            cbo客戶編號.ItemsSource = dtSource.DefaultView;
            cbo客戶編號.SelectedIndex = -1;
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!dt開始時間.SelectedDate.HasValue || !dt結束時間.SelectedDate.HasValue)
                {
                    MessageBox.Show("請選擇開始與結束時間!", "通知", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                TimeSpan difference = dt結束時間.SelectedDate.Value.Date - dt開始時間.SelectedDate.Value.Date;
                int differenceInDays = difference.Days;

                if (differenceInDays < 0)
                {
                    MessageBox.Show("結束時間需大於開始時間!", "通知", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                DateTime new記帳日起 = dt開始時間.SelectedDate.Value.Date;
                DateTime new記帳日迄 = dt結束時間.SelectedDate.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

                string 客戶編號 = "";
                if (cbo客戶編號.SelectedValue != null)
                    客戶編號 = cbo客戶編號.SelectedValue.ToString();
                else if (cbo客戶編號.Text != null)
                    客戶編號 = cbo客戶編號.Text.Trim();

                string 入庫編號 = txt入庫編號.Text.Trim();
                string 物料編號 = txt物料編號.Text.Trim();

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    if (mRCMD == RCMD.STKIN)
                    {
                        string 換約作業 = "換約作業";
                        string 庫存移轉 = "庫存移轉";

                        List<StockInListHistory> list = db.StockInListHistories
                            .Where(s => s.入庫日期 >= new記帳日起 && s.入庫日期 <= new記帳日迄)
                            .ToList();

                        if (!string.IsNullOrEmpty(客戶編號))
                            list = list.Where(s => s.客戶編號 == 客戶編號).ToList();

                        List<StockInListPalletHistory> pallets = db.StockInListPalletHistories
                            .Where(s => s.入庫日期 >= new記帳日起 && s.入庫日期 <= new記帳日迄)
                            .ToList();

                        if (!string.IsNullOrEmpty(物料編號))
                            pallets = pallets.Where(s => s.物料編號 == 物料編號).ToList();

                        if (!string.IsNullOrEmpty(入庫編號))
                            pallets = pallets.Where(s => s.入庫編號 == 入庫編號).ToList();

                        HashSet<string> pallet單號 = new HashSet<string>(pallets.Select(p => p.單號));
                        list = list.Where(s => pallet單號.Contains(s.單號)).ToList();
                        list = list.Where(s => s.備註 != 換約作業 && s.備註 != 庫存移轉).ToList();

                        if (list.Count <= 0)
                        {
                            gridResult.ItemsSource = null;
                        }
                        else
                        {
                            gridResult.ItemsSource = list
                                .Select(s => new
                                {
                                    s.單號,
                                    s.客戶編號,
                                    s.合約編號,
                                    s.狀態,
                                    s.創建人員,
                                    s.收貨日期,
                                    s.入庫日期
                                })
                                .Distinct()
                                .ToList();
                        }
                    }
                    else if (mRCMD == RCMD.STKOT)
                    {
                        string 換約作業 = "換約作業";
                        string 庫存移轉 = "庫存移轉";

                        List<StockOutListHistory> list = db.StockOutListHistories
                            .Where(s => s.出庫日期 >= new記帳日起 && s.出庫日期 <= new記帳日迄)
                            .ToList();

                        if (!string.IsNullOrEmpty(客戶編號))
                            list = list.Where(s => s.客戶編號 == 客戶編號).ToList();

                        List<StockOutListPalletHistory> pallets = db.StockOutListPalletHistories
                            .Where(s => s.出庫日期 >= new記帳日起 && s.出庫日期 <= new記帳日迄)
                            .ToList();

                        if (!string.IsNullOrEmpty(物料編號))
                            pallets = pallets.Where(s => s.物料編號 == 物料編號).ToList();

                        if (!string.IsNullOrEmpty(入庫編號))
                            pallets = pallets.Where(s => s.入庫編號 == 入庫編號).ToList();

                        HashSet<string> pallet單號 = new HashSet<string>(pallets.Select(p => p.單號));
                        list = list.Where(s => pallet單號.Contains(s.單號)).ToList();
                        list = list.Where(s => s.備註 != 換約作業 && s.備註 != 庫存移轉).ToList();

                        if (list.Count <= 0)
                        {
                            gridResult.ItemsSource = null;
                        }
                        else
                        {
                            gridResult.ItemsSource = list
                                .Select(s => new
                                {
                                    s.單號,
                                    s.客戶編號,
                                    s.狀態,
                                    s.創建人員,
                                    s.出庫日期
                                })
                                .Distinct()
                                .ToList();
                        }
                    }
                }

                UpdateGridOrderDetails();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void gridResult_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateGridOrderDetails();
        }

        private void UpdateGridOrderDetails()
        {
            try
            {
                if (gridResult.SelectedItem == null)
                {
                    gridOrderDetails.ItemsSource = null;
                    return;
                }

                dynamic row = gridResult.SelectedItem;
                string 單號 = row.單號;

                if (mRCMD == RCMD.STKIN)
                {
                    DataTable dtTmp = mysql.GetStockInListPalletHistory(單號);
                    gridOrderDetails.ItemsSource = dtTmp?.DefaultView;
                }
                else
                {
                    DataTable dtTmp = mysql.GetStockOutListPalletHistory(單號);
                    gridOrderDetails.ItemsSource = dtTmp?.DefaultView;
                }
            }
            catch
            {
                gridOrderDetails.ItemsSource = null;
            }
        }

        private void btn修改數量_Click(object sender, RoutedEventArgs e)
        {
            // 可不可以挪位後修改數量 ?
            // 如果入庫單已經挪位且數量還正確，原版其實仍擋掉
            // 如果出庫單庫存該位置仍和出庫單一致(有可能庫存為0)才可改

            if (gridOrderDetails.SelectedItem == null)
            {
                MessageBox.Show("尚未選定入庫單!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!btn修改數量.IsEnabled) return;
            btn修改數量.IsEnabled = false;

            try
            {
                mysql.GetLocationTableLockKey();

                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                DataRowView row = gridOrderDetails.SelectedItem as DataRowView;
                if (row == null)
                {
                    MessageBox.Show("尚未選擇入庫單子項目!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    goto LeaveSend;
                }

                dynamic masterRow = gridResult.SelectedItem;

                string 單號 = row["單號"]?.ToString() ?? "";
                string 客戶編號 = row["客戶編號"]?.ToString() ?? "";
                string 入庫編號 = row["入庫編號"]?.ToString() ?? "";
                string 物料編號 = row["物料編號"]?.ToString() ?? "";
                string 物料品名 = row["物料品名"]?.ToString() ?? "";
                string 合約編號 = row["合約編號"]?.ToString() ?? "";
                string 合約明細名稱 = row["合約明細名稱"]?.ToString() ?? "";
                string 狀態 = row["狀態"]?.ToString() ?? "";
                string 位置 = row["位置"]?.ToString() ?? "";
                int 單上數量 = int.Parse(row["數量"]?.ToString() ?? "0");

                string 執行日期 = mRCMD == RCMD.STKIN
                    ? DateTime.Parse(masterRow.入庫日期.ToString()).ToString("yyyy-MM-dd HH:mm:ss")
                    : DateTime.Parse(masterRow.出庫日期.ToString()).ToString("yyyy-MM-dd HH:mm:ss");

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    if (!db.MaterialInfoes.Any(s => s.客戶編號 == 客戶編號 && s.物料編號 == 物料編號 && s.物料品名 == 物料品名))
                    {
                        MessageBox.Show($"此物料編號[{物料編號}]和物料品名[{物料品名}]已不存在於物料建構!不可修改!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        goto LeaveSend;
                    }

                    if (!db.ContractGoods.Any(s => s.客戶編號 == 客戶編號 && s.物料編號 == 物料編號))
                    {
                        MessageBox.Show($"此物料編號[{物料編號}]和物料品名[{物料品名}]已不存在於合約!不可修改!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        goto LeaveSend;
                    }

                    if (狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.REVOKED)))
                    {
                        MessageBox.Show("狀態已撤銷,不可修改!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                        goto LeaveSend;
                    }

                    DataTable dt庫存 = mysql.GetMaterial("", "", "", "", "", 入庫編號, "", "", false);
                    if (dt庫存.Rows.Count <= 0)
                    {
                        MessageBox.Show($"物料(Material)中,無此入庫編號=[{入庫編號}]的紀錄!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                        goto LeaveSend;
                    }

                    DateTime _入庫日期 = DateTime.Parse(執行日期);
                    if (db.BillingLists.Any(s => s.客戶編號 == 客戶編號 && s.結帳日起 <= _入庫日期 && s.結帳日迄 >= _入庫日期))
                    {
                        MessageBox.Show("此客戶在此日期已建立結帳單,不可修改數量!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        goto LeaveSend;
                    }

                    int 庫存數量 = int.Parse(dt庫存.Rows[0]["數量"].ToString());
                    string 庫存位置 = dt庫存.Rows[0]["位置"].ToString();

                    DataTable dtTmped = mysql.GetStockInListPalletHistory("", "", "", "", "", 入庫編號);
                    if (dtTmped.Rows.Count <= 0)
                    {
                        MessageBox.Show($"歷史資料中(StockInListPalletHistory),無此入庫編號=[{入庫編號}]的紀錄!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                        goto LeaveSend;
                    }

                    string 入庫單租賃棧板 = dtTmped.Rows[0]["租賃棧板"].ToString();
                    string 執行人員 = MyLogin.LoginUserName;

                    if (mRCMD == RCMD.STKIN)
                    {
                        if (mysql.GetStockOutListPallet("", "", "", "", 入庫編號).Rows.Count > 0)
                        {
                            MessageBox.Show("此入庫子單已有物料<預備出庫>(StockOutList) , 不可修改數量!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        if (mysql.GetStockOutListPalletHistory("", "", HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED), "", "", 入庫編號).Rows.Count > 0)
                        {
                            MessageBox.Show("此入庫子單<已有物料出庫>(StockOutListHistory) , 不可修改數量!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        if (庫存數量 != 單上數量)
                        {
                            MessageBox.Show($"此入庫編號=[{入庫編號}]的數量[{單上數量}]與庫存量[{庫存數量}]不一致, 不可修改數量!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        if (庫存位置 != 位置)
                        {
                            MessageBox.Show($"此入庫編號=[{入庫編號}]的位置[{位置}]與庫存位置[{庫存位置}]不一致, 不可修改數量!(可能已挪位)", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        if (db.MaterialsTransferDetails.Any(s => s.入庫編號 == 入庫編號))
                        {
                            MessageBox.Show($"此入庫編號=[{入庫編號}]已經設定庫存移轉!不可修改!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        Win輸入數量 f = new Win輸入數量();
                        var dr = f.ShowDialog();
                        if (dr !=  true) goto LeaveSend;
                            
                        int 愈更新數量 = Win輸入數量.愈更新數量;

                        mysql.UpdateMaterialAmountTotalFrom入庫編號和位置(入庫編號, 位置, 愈更新數量.ToString(), "0");
                        mysql.UpdateStkInListPalletHistory_數量(單號, 入庫編號, 愈更新數量.ToString());

                        mysql.InsertStockInListChgLog(
                            單號, 入庫編號, 執行人員, 物料編號, 物料品名,
                            合約編號, 合約明細名稱, 客戶編號,
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            "更新數量 " + 單上數量 + "->" + 愈更新數量);

                        DataTable dtTmp = mysql.GetStorageTransactionLog("", "", 入庫編號, 執行日期);
                        if (dtTmp.Rows.Count > 0)
                        {
                            int 入庫滿板一板貨品數量 = int.Parse(dtTmp.Rows[0]["入庫滿板一板貨品數量"].ToString());
                            int 入庫不滿板貨品數量 = int.Parse(dtTmp.Rows[0]["入庫不滿板貨品數量"].ToString());

                            if (入庫滿板一板貨品數量 != 0)
                                mysql.UpdateStorageTransactionLog入庫數量(入庫編號, 執行日期, 愈更新數量.ToString(), "0");
                            else if (入庫不滿板貨品數量 != 0)
                                mysql.UpdateStorageTransactionLog入庫數量(入庫編號, 執行日期, "0", 愈更新數量.ToString());
                        }

                        MessageBox.Show("更新成功!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else if (mRCMD == RCMD.STKOT)
                    {
                        string 出庫編號 = row["出庫編號"]?.ToString() ?? "";
                        int 原始出庫數量 = int.Parse(row["數量"]?.ToString() ?? "0");

                        if (庫存位置 != 位置)
                        {
                            MessageBox.Show($"此入庫編號=[{入庫編號}]的位置[{位置}]與庫存位置[{庫存位置}]不一致, 不可修改數量!(可能已挪位)", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        if (db.MaterialsTransferDetails.Any(s => s.入庫編號 == 入庫編號))
                        {
                            MessageBox.Show($"此入庫編號=[{入庫編號}]已經設定庫存移轉!不可修改!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        Win輸入數量 f = new Win輸入數量(庫存數量, 原始出庫數量);
                        var dr = f.ShowDialog();
                        if (dr != true) goto LeaveSend;

                        int 愈更新出庫數量 = Win輸入數量.愈更新數量;

                        if (庫存數量 < (愈更新出庫數量 - 原始出庫數量))
                        {
                            MessageBox.Show("庫存數量不夠提供愈更新的數量!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        int 修正差額 = 愈更新出庫數量 - 原始出庫數量;
                        int 最後數量 = 庫存數量 - 修正差額;

                        if (最後數量 == 0)
                        {
                            var confirm = MessageBox.Show("此棧板出庫後貨品數量為0, 若有租賃棧板會自動退租棧板", "警告", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                            if (confirm != MessageBoxResult.OK) goto LeaveSend;
                        }

                        mysql.UpdateMaterialAmountTotalFrom入庫編號和位置(入庫編號, 位置, 最後數量.ToString(), "0");

                        if (最後數量 == 0 && 入庫單租賃棧板 == "Y")
                        {
                            mysql.UpdateStorageTransactionLog出庫數量(出庫編號, 入庫編號, 執行日期, 愈更新出庫數量.ToString(), "0", "-1");
                            mysql.UpdateStkOutListPalletHistory_租賃棧板("", 入庫編號, "R");

                            mysql.InsertStockOutListChgLog(
                                單號, 出庫編號, 入庫編號, 執行人員, 物料編號, 物料品名,
                                合約編號, 合約明細名稱, 客戶編號,
                                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                "租賃棧板=R");
                        }
                        else
                        {
                            mysql.UpdateStorageTransactionLog出庫數量(出庫編號, 入庫編號, 執行日期, 愈更新出庫數量.ToString(), "0", "0");
                        }

                        mysql.UpdateStkOutListPalletHistory_數量(單號, 出庫編號, 愈更新出庫數量.ToString());

                        mysql.InsertStockOutListChgLog(
                            單號, 出庫編號, 入庫編號, 執行人員, 物料編號, 物料品名,
                            合約編號, 合約明細名稱, 客戶編號,
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            "更新數量 " + 原始出庫數量 + "->" + 愈更新出庫數量);

                        if (最後數量 == 0)
                        {
                            DataTable dtTmp = mysql.GetStockOutListPalletHistory("", "", HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED), "", "", 入庫編號);
                            dtTmp.DefaultView.Sort = "出庫日期 DESC";
                            string 最後執行日期 = dtTmp.Rows[0]["出庫日期"].ToString();
                            // LocationOccupyLog 已廢除，原版這裡只留註解
                        }
                        else
                        {
                            // LocationOccupyLog 已廢除，原版這裡只留註解
                        }

                        MessageBox.Show("更新成功!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }

            LeaveSend:
                mysql.CommitTransaction();
                btn修改數量.IsEnabled = true;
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

                btn修改數量.IsEnabled = true;
                UpdateGridOrderDetails();
            }
        }

        private void btn修改棧板租借_Click(object sender, RoutedEventArgs e)
        {
            if (gridOrderDetails.SelectedItem == null)
            {
                MessageBox.Show("尚未選定入庫單!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!btn修改棧板租借.IsEnabled) return;
            btn修改棧板租借.IsEnabled = false;

            try
            {
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                DataRowView row = gridOrderDetails.SelectedItem as DataRowView;
                if (row == null) goto LeaveSend;

                dynamic masterRow = gridResult.SelectedItem;

                string 單號 = row["單號"]?.ToString() ?? "";
                string 客戶編號 = row["客戶編號"]?.ToString() ?? "";
                string 入庫編號 = row["入庫編號"]?.ToString() ?? "";
                string 物料編號 = row["物料編號"]?.ToString() ?? "";
                string 物料品名 = row["物料品名"]?.ToString() ?? "";
                string 合約編號 = row["合約編號"]?.ToString() ?? "";
                string 合約明細名稱 = row["合約明細名稱"]?.ToString() ?? "";
                string 執行人員 = MyLogin.LoginUserName;
                string 狀態 = row["狀態"]?.ToString() ?? "";
                string 位置 = row["位置"]?.ToString() ?? "";
                string 租賃棧板 = row["租賃棧板"]?.ToString() ?? "";
                int 單上數量 = int.Parse(row["數量"]?.ToString() ?? "0");

                string 執行日期 = mRCMD == RCMD.STKIN
                    ? DateTime.Parse(masterRow.入庫日期.ToString()).ToString("yyyy-MM-dd HH:mm:ss")
                    : DateTime.Parse(masterRow.出庫日期.ToString()).ToString("yyyy-MM-dd HH:mm:ss");

                if (狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.REVOKED)))
                {
                    MessageBox.Show("狀態已撤銷,不可修改!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                    goto LeaveSend;
                }

                DataTable dt庫存 = mysql.GetMaterial("", "", "", "", "", 入庫編號, 位置, "", false);
                if (dt庫存.Rows.Count <= 0)
                {
                    MessageBox.Show($"此儲位[{位置}]已無此庫存!入庫編號=[{入庫編號}]", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                    goto LeaveSend;
                }

                int 庫存數量 = int.Parse(dt庫存.Rows[0]["數量"].ToString());

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    if (mRCMD == RCMD.STKIN)
                    {
                        if (庫存數量 != 單上數量)
                        {
                            MessageBox.Show($"此入庫編號=[{入庫編號}]的數量[{單上數量}]與庫存量[{庫存數量}]不一致, 不可修改租借棧板!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        if (mysql.GetStockOutListPallet("", "", "", "", 入庫編號).Rows.Count > 0)
                        {
                            MessageBox.Show("此入庫子單已有<物料預定出庫>(StockOutList) , 不可修改租賃棧板!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        if (mysql.GetStockOutListPalletHistory("", "", HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED), "", "", 入庫編號).Rows.Count > 0)
                        {
                            MessageBox.Show("此入庫子單<已有物料出庫>(StockOutListHistory) , 不可修改租賃棧板!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        if (db.MaterialsTransferDetails.Any(s => s.入庫編號 == 入庫編號))
                        {
                            MessageBox.Show($"此入庫編號=[{入庫編號}]已經設定庫存移轉!不可修改租賃棧板!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        if (租賃棧板 == "Y")
                        {
                            var dr = MessageBox.Show("欲修改為未租賃棧板?", "警告", MessageBoxButton.YesNo, MessageBoxImage.Question);
                            if (dr != MessageBoxResult.Yes) goto LeaveSend;

                            mysql.UpdateMaterail租賃棧板(入庫編號, 位置, "N");
                            mysql.UpdateStkInListPalletHistory_租賃棧板(單號, 入庫編號, "N");
                            mysql.UpdateStorageTransactionLog(入庫編號, 執行日期, 0);

                            mysql.InsertStockInListChgLog(
                                單號, 入庫編號, 執行人員, 物料編號, 物料品名,
                                合約編號, 合約明細名稱, 客戶編號,
                                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                "修改為未租賃棧板");
                        }
                        else
                        {
                            var dr = MessageBox.Show("欲修改為租賃棧板?", "警告", MessageBoxButton.YesNo, MessageBoxImage.Question);
                            if (dr != MessageBoxResult.Yes) goto LeaveSend;

                            DataTable dtTmp = mysql.GetMaterial("", "", "", "", "", "", 位置, "", true);
                            for (int i = 0; i < dtTmp.Rows.Count; i++)
                            {
                                if (dtTmp.Rows[i]["租賃棧板"].ToString() == "Y")
                                {
                                    MessageBox.Show("此位置已有物料租賃棧板!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                                    goto LeaveSend;
                                }
                            }

                            mysql.UpdateMaterail租賃棧板(入庫編號, 位置, "Y");
                            mysql.UpdateStkInListPalletHistory_租賃棧板(單號, 入庫編號, "Y");
                            mysql.UpdateStorageTransactionLog(入庫編號, 執行日期, 1);

                            mysql.InsertStockInListChgLog(
                                單號, 入庫編號, 執行人員, 物料編號, 物料品名,
                                合約編號, 合約明細名稱, 客戶編號,
                                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                "修改為租賃棧板");
                        }

                        MessageBox.Show("租賃棧板成功!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }

            LeaveSend:
                mysql.CommitTransaction();
                btn修改棧板租借.IsEnabled = true;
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

                btn修改棧板租借.IsEnabled = true;
                UpdateGridOrderDetails();
            }
        }

        private void btn修改說明_Click(object sender, RoutedEventArgs e)
        {
            if (gridOrderDetails.SelectedItem == null)
            {
                MessageBox.Show("尚未選定入庫單!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                DataRowView row = gridOrderDetails.SelectedItem as DataRowView;
                if (row == null) return;

                if (mRCMD == RCMD.STKIN)
                {
                    string 入庫編號 = row["入庫編號"]?.ToString() ?? "";

                    using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                    {
                        StockInListPalletHistory a = db.StockInListPalletHistories
                            .FirstOrDefault(s => s.入庫編號 == 入庫編號);

                        Win輸入更改說明 f = new Win輸入更改說明();
                        var dr = f.ShowDialog();
                        if (dr != true) goto LeaveSend;

                        string 說明 = Win輸入更改說明.說明;
                        if (a != null) a.說明 = 說明;

                        Material m = db.Materials.FirstOrDefault(s => s.入庫編號 == 入庫編號);
                        if (m != null) m.說明 = 說明;

                        db.SaveChanges();
                    }
                }
                else if (mRCMD == RCMD.STKOT)
                {
                    string 出庫編號 = row["出庫編號"]?.ToString() ?? "";

                    using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                    {
                        StockOutListPalletHistory a = db.StockOutListPalletHistories
                            .FirstOrDefault(s => s.出庫編號 == 出庫編號);

                        Win輸入更改說明 f = new Win輸入更改說明();
                        var dr = f.ShowDialog();
                        if (dr != true) goto LeaveSend;

                        string 說明 = Win輸入更改說明.說明;
                        if (a != null) a.說明 = 說明;

                        db.SaveChanges();
                    }
                }

            LeaveSend:
                ;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
            finally
            {
                UpdateGridOrderDetails();
            }
        }

        private void btn刪除選取子單_Click(object sender, RoutedEventArgs e)
        {
            if (gridOrderDetails.SelectedItem == null)
            {
                MessageBox.Show("尚未選擇入庫單子項目!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!btn刪除此單.IsEnabled) return;
            btn刪除此單.IsEnabled = false;

            try
            {
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                DataRowView row = gridOrderDetails.SelectedItem as DataRowView;
                dynamic masterRow = gridResult.SelectedItem;

                string 單號 = row["單號"]?.ToString() ?? "";
                string 客戶編號 = row["客戶編號"]?.ToString() ?? "";
                string 入庫編號 = row["入庫編號"]?.ToString() ?? "";
                string 物料編號 = row["物料編號"]?.ToString() ?? "";
                string 物料品名 = row["物料品名"]?.ToString() ?? "";
                string 合約編號 = row["合約編號"]?.ToString() ?? "";
                string 合約明細名稱 = row["合約明細名稱"]?.ToString() ?? "";
                string 執行人員 = MyLogin.LoginUserName;
                string 狀態 = row["狀態"]?.ToString() ?? "";
                string 位置 = row["位置"]?.ToString() ?? "";
                int 單上數量 = int.Parse(row["數量"]?.ToString() ?? "0");

                string 執行日期 = mRCMD == RCMD.STKIN
                    ? DateTime.Parse(masterRow.入庫日期.ToString()).ToString("yyyy-MM-dd HH:mm:ss")
                    : DateTime.Parse(masterRow.出庫日期.ToString()).ToString("yyyy-MM-dd HH:mm:ss");

                if (狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.REVOKED)))
                {
                    MessageBox.Show("狀態已撤銷,不可刪除!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                    goto LeaveSend;
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    DateTime _入庫日期 = DateTime.Parse(執行日期);

                    if (db.BillingLists.Any(s => s.客戶編號 == 客戶編號 && s.結帳日起 <= _入庫日期 && s.結帳日迄 >= _入庫日期))
                    {
                        MessageBox.Show("此客戶在此日期已建立結帳單,不可刪除此單!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        goto LeaveSend;
                    }

                    DataTable dt庫存 = mysql.GetMaterial("", "", "", "", "", 入庫編號, 位置, "", false);

                    if (mRCMD == RCMD.STKIN)
                    {
                        var confirm = MessageBox.Show($"確定要刪除此入庫單子單? 入庫編號=[{入庫編號}]", "確認", MessageBoxButton.YesNo, MessageBoxImage.Question);
                        if (confirm != MessageBoxResult.Yes) goto LeaveSend;

                        if (mysql.GetStockOutListPallet("", "", "", "", 入庫編號).Rows.Count > 0)
                        {
                            MessageBox.Show("此入庫單已有物料<預定出庫>(StockOutList) , 不可刪單!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        if (mysql.GetStockOutListPalletHistory("", "", HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED), "", "", 入庫編號).Rows.Count > 0)
                        {
                            MessageBox.Show("此入庫單已有<物料出庫>(StockOutListHistory) , 不可刪單!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        if (dt庫存.Rows.Count <= 0)
                        {
                            MessageBox.Show("此物料已不在此儲位 , 不可刪單!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        int 庫存數量 = int.Parse(dt庫存.Rows[0]["數量"].ToString());
                        if (庫存數量 != 單上數量)
                        {
                            MessageBox.Show($"此入庫編號=[{入庫編號}]的數量[{單上數量}]與庫存量[{庫存數量}]不一致, 不可刪單!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        if (db.MaterialsTransferDetails.Any(s => s.入庫編號 == 入庫編號))
                        {
                            MessageBox.Show($"此入庫編號=[{入庫編號}]已經設定庫存移轉!不可刪除!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        mysql.InsertStockInListChgLog(單號, 入庫編號, 執行人員, 物料編號, 物料品名, 合約編號, 合約明細名稱, 客戶編號, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "刪除此單");
                        mysql.DeleteMaterial(入庫編號, 位置);
                        mysql.UpdateStockInListPalletHistoryStatus(單號, 入庫編號, HelpFul_Enum.GetDescript(STOCK_STATUS.REVOKED));
                        mysql.DeleteStorageTransactionLog("", "", 入庫編號, 執行日期, "");

                        MessageBox.Show("刪除成功!狀態變更為撤銷", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        string 出庫編號 = row["出庫編號"]?.ToString() ?? "";
                        string 數量 = row["數量"]?.ToString() ?? "0";

                        if (db.MaterialsTransferDetails.Any(s => s.入庫編號 == 入庫編號))
                        {
                            MessageBox.Show($"此入庫編號=[{入庫編號}]已經設定庫存移轉!不可刪除!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        var confirm = MessageBox.Show($"確定要刪除此出庫單子單? 出庫編號=[{出庫編號}]", "確認", MessageBoxButton.YesNo, MessageBoxImage.Question);
                        if (confirm != MessageBoxResult.Yes) goto LeaveSend;

                        if (dt庫存.Rows.Count <= 0)
                        {
                            MessageBox.Show("此物料最後安置儲位非此位置 , 不可刪單!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                            goto LeaveSend;
                        }

                        mysql.InsertStockOutListChgLog(單號, 出庫編號, 入庫編號, 執行人員, 物料編號, 物料品名, 合約編號, 合約明細名稱, 客戶編號, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "刪除此單");

                        int 庫存數量 = int.Parse(dt庫存.Rows[0]["數量"].ToString());
                        庫存數量 += int.Parse(數量);
                        mysql.UpdateMaterialAmountTotalFrom入庫編號和位置(入庫編號, 位置, 庫存數量.ToString(), "0");

                        DataTable dtTmp = mysql.GetStockInListPalletHistory("", HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED), "", "", "", 入庫編號, 位置);
                        string 租賃棧板 = dtTmp.Rows[0]["租賃棧板"].ToString();
                        if (租賃棧板 == "Y")
                            mysql.UpdateMaterail租賃棧板(入庫編號, 位置, "Y");

                        mysql.UpdateStockOutListPalletHistoryStatus(單號, 出庫編號, HelpFul_Enum.GetDescript(STOCK_STATUS.REVOKED));
                        mysql.DeleteStorageTransactionLog("", "", 入庫編號, 執行日期, 出庫編號);

                        MessageBox.Show("此子單狀態已變更為撤銷!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }

            LeaveSend:
                mysql.CommitTransaction();
                btn刪除此單.IsEnabled = true;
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

                btn刪除此單.IsEnabled = true;
                UpdateGridOrderDetails();
            }
        }

        private void btn匯出簽收單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (gridResult.SelectedItem == null)
                {
                    if (mRCMD == RCMD.STKIN)
                        MessageBox.Show("需先選取入庫單!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    else
                        MessageBox.Show("需先選取出庫單!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                dynamic row = gridResult.SelectedItem;
                string 單號 = row.單號;

                if (mRCMD == RCMD.STKIN)
                    U入庫單建立.列印入庫簽收單(單號);
                else if (mRCMD == RCMD.STKOT)
                    U出庫單建立.列印出庫簽收單(單號);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void 刪除全部子單()
        {
            if (gridResult.SelectedItem == null)
            {
                MessageBox.Show("尚未選擇入庫單!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                dynamic row = gridResult.SelectedItem;
                string 單號 = row.單號;

                var confirm = MessageBox.Show($"確定要刪除此單全部? 單號=[{單號}]", "確認", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirm != MessageBoxResult.Yes) goto LeaveSend;

                if (mRCMD == RCMD.STKIN)
                {
                    if (!檢查刪除全部子單_for入庫()) goto LeaveSend;
                }
                else if (mRCMD == RCMD.STKOT)
                {
                    if (!檢查刪除全部子單_for出庫()) goto LeaveSend;
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    if (mRCMD == RCMD.STKIN)
                    {
                        List<StockInListPalletHistory> palletlist = db.StockInListPalletHistories.Where(s => s.單號 == 單號).ToList();
                        foreach (var pallet in palletlist)
                        {
                            string 客戶編號 = pallet.客戶編號;
                            string 入庫編號 = pallet.入庫編號;
                            string 物料編號 = pallet.物料編號;
                            string 物料品名 = pallet.物料品名;
                            string 合約編號 = pallet.合約編號;
                            string 合約明細名稱 = pallet.合約明細名稱;
                            string 執行人員 = MyLogin.LoginUserName;
                            string 執行日期 = ((DateTime)pallet.入庫日期).ToString("yyyy-MM-dd HH:mm:ss");
                            string 位置 = pallet.位置;

                            mysql.InsertStockInListChgLog(單號, 入庫編號, 執行人員, 物料編號, 物料品名, 合約編號, 合約明細名稱, 客戶編號, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "刪除全部");
                            mysql.DeleteMaterial(入庫編號, 位置);
                            mysql.UpdateStockInListPalletHistoryStatus(單號, 入庫編號, HelpFul_Enum.GetDescript(STOCK_STATUS.REVOKED));
                            mysql.DeleteStorageTransactionLog("", "", 入庫編號, 執行日期, "");
                        }
                    }
                    else if (mRCMD == RCMD.STKOT)
                    {
                        List<StockOutListPalletHistory> palletlist = db.StockOutListPalletHistories.Where(s => s.單號 == 單號).ToList();
                        foreach (var pallet in palletlist)
                        {
                            string 出庫編號 = pallet.出庫編號;
                            string 客戶編號 = pallet.客戶編號;
                            string 入庫編號 = pallet.入庫編號;
                            string 物料編號 = pallet.物料編號;
                            string 物料品名 = pallet.物料品名;
                            string 合約編號 = pallet.合約編號;
                            string 合約明細名稱 = pallet.合約明細名稱;
                            string 執行人員 = MyLogin.LoginUserName;
                            string 執行日期 = ((DateTime)pallet.出庫日期).ToString("yyyy-MM-dd HH:mm:ss");
                            string 位置 = pallet.位置;
                            int 單上數量 = (int)pallet.數量;

                            mysql.InsertStockOutListChgLog(單號, 出庫編號, 入庫編號, 執行人員, 物料編號, 物料品名, 合約編號, 合約明細名稱, 客戶編號, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "刪除全部");

                            int 庫存數量 = 0;
                            DataTable dtMat = mysql.GetMaterial("", "", "", "", "", 入庫編號, "", "", false);
                            if (dtMat.Rows.Count > 0)
                                庫存數量 = int.Parse(dtMat.Rows[0]["數量"].ToString());

                            庫存數量 += 單上數量;
                            mysql.UpdateMaterialAmountTotalFrom入庫編號和位置(入庫編號, 位置, 庫存數量.ToString(), "0");

                            DataTable dtTmp = mysql.GetStockInListPalletHistory("", HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED), "", "", "", 入庫編號, 位置);
                            string 租賃棧板 = dtTmp.Rows[0]["租賃棧板"].ToString();
                            if (租賃棧板 == "Y")
                                mysql.UpdateMaterail租賃棧板(入庫編號, 位置, "Y");

                            mysql.UpdateStockOutListPalletHistoryStatus(單號, 出庫編號, HelpFul_Enum.GetDescript(STOCK_STATUS.REVOKED));
                            mysql.DeleteStorageTransactionLog("", "", 入庫編號, 執行日期, 出庫編號);
                        }
                    }
                }

            LeaveSend:
                mysql.CommitTransaction();
                btn刪除全部.IsEnabled = true;
            }
            catch (Exception ex)
            {
                mysql.RollbackTransaction();
                LogWriter.ShowErrMsg(ex);
                btn刪除全部.IsEnabled = true;
            }
            finally
            {
                mysql.SetTransType(SQLDB.TransactionType.Disabled);
                mysql.Finalize();
                mysql.ReleaseLocationTableLockKey();

                btn刪除全部.IsEnabled = true;
                UpdateGridOrderDetails();
            }
        }

        private bool 檢查刪除全部子單_for出庫()
        {
            if (gridResult.SelectedItem == null) return false;

            dynamic row = gridResult.SelectedItem;
            string 單號 = row.單號;

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                List<StockOutListPalletHistory> palletlist = db.StockOutListPalletHistories
                    .Where(s => s.單號 == 單號).ToList();

                for (int i = 0; i < palletlist.Count; i++)
                {
                    string 客戶編號 = palletlist[i].客戶編號;
                    string 入庫編號 = palletlist[i].入庫編號;
                    string 狀態 = palletlist[i].狀態;
                    DateTime 出庫日期 = (DateTime)palletlist[i].出庫日期;
                    string 位置 = palletlist[i].位置;

                    if (狀態 == HelpFul_Enum.GetDescript(STOCK_STATUS.REVOKED))
                    {
                        MessageBox.Show($"此入庫編號=[{入庫編號}], 狀態已經為已撤銷,不可刪除全部!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }

                    if (db.MaterialsTransferDetails.Any(s => s.入庫編號 == 入庫編號))
                    {
                        MessageBox.Show($"此入庫編號=[{入庫編號}]已經設定庫存移轉!不可刪除!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }

                    Material mat = db.Materials.FirstOrDefault(s => s.入庫編號 == 入庫編號);
                    string 資料庫位置 = mat?.位置 ?? "";
                    if (位置.Trim() != 資料庫位置.Trim())
                    {
                        MessageBox.Show($"此入庫編號[{入庫編號}]已不在儲位位置[{位置.Trim()}] , 不可刪單!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }

                    if (db.BillingLists.Any(s => s.客戶編號 == 客戶編號 && s.結帳日起 <= 出庫日期 && s.結帳日迄 >= 出庫日期))
                    {
                        MessageBox.Show("此客戶在此日期已建立結帳單,不可刪除此單!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }
            }

            return true;
        }

        private bool 檢查刪除全部子單_for入庫()
        {
            if (gridResult.SelectedItem == null) return false;

            dynamic row = gridResult.SelectedItem;
            string 單號 = row.單號;

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                List<StockInListPalletHistory> palletlist = db.StockInListPalletHistories
                    .Where(s => s.單號 == 單號).ToList();

                for (int i = 0; i < palletlist.Count; i++)
                {
                    string 入庫編號 = palletlist[i].入庫編號;
                    string 位置 = palletlist[i].位置;
                    int 數量 = (int)palletlist[i].數量;
                    string 狀態 = palletlist[i].狀態;
                    string 客戶編號 = palletlist[i].客戶編號;
                    DateTime _入庫日期 = (DateTime)palletlist[i].入庫日期;

                    if (狀態 == HelpFul_Enum.GetDescript(STOCK_STATUS.REVOKED))
                    {
                        MessageBox.Show($"此入庫編號=[{入庫編號}], 狀態已經為已撤銷,不可刪除全部!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }

                    if (db.BillingLists.Any(s => s.客戶編號 == 客戶編號 && s.結帳日起 <= _入庫日期 && s.結帳日迄 >= _入庫日期))
                    {
                        MessageBox.Show("此客戶在此日期已建立結帳單,不可刪除此單!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }

                    if (palletlist[i].狀態 == HelpFul_Enum.GetDescript(ORDER_STATUS.REVOKED))
                    {
                        MessageBox.Show($"入庫編號[{入庫編號}]狀態已撤銷,不可刪除!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }

                    if (db.StockOutListPallets.Any(s => s.入庫編號.Contains(入庫編號)))
                    {
                        MessageBox.Show($"此入庫編號[{入庫編號}]已<預定出庫>(StockOutList) , 不可刪單!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }

                    Material mat = db.Materials.FirstOrDefault(s => s.入庫編號 == 入庫編號);
                    if (mat == null)
                    {
                        MessageBox.Show($"此入庫編號[{入庫編號}]已不存在於倉儲!, 不可刪單!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }

                    string 資料庫位置 = mat.位置;
                    int 資料庫數量 = (int)mat.數量;

                    if (位置 != 資料庫位置)
                    {
                        MessageBox.Show($"此入庫編號[{入庫編號}]已不在儲位位置[{位置}] , 不可刪單!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }

                    if (mRCMD == RCMD.STKIN && 資料庫數量 != 數量)
                    {
                        MessageBox.Show($"此入庫編號=[{入庫編號}]的數量[{數量}]與庫存量[{資料庫數量}]不一致, 不可刪單!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }

                    if (db.MaterialsTransferDetails.Any(s => s.入庫編號 == 入庫編號))
                    {
                        MessageBox.Show($"此入庫編號=[{入庫編號}]已經設定庫存移轉!不可刪除!", "警告", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }
            }

            MessageBox.Show("刪除成功!狀態變更為撤銷", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
            return true;
        }

        private void btn刪除全部_Click(object sender, RoutedEventArgs e)
        {
            刪除全部子單();
        }

        private void DataGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            string header = e.PropertyName ?? string.Empty;

            if (header == "PDA掃描上傳" || header == "派送日期" || header == "派送人員")
            {
                e.Cancel = true;
            }
        }

        private void btn樣板匯出_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataView view = gridOrderDetails.ItemsSource as DataView;

                if (view == null || view.Count <= 0)
                {
                    MessageBox.Show("沒有明細資料可以匯出!");
                    return;
                }

                DataTable sourceTable = view.ToTable();

                string sourceTableName = mRCMD == RCMD.STKIN
                    ? "StockInListPalletHistory"
                    : "StockOutListPalletHistory";

                W選擇列印模板 win = new W選擇列印模板(sourceTableName);
                win.Owner = Window.GetWindow(this);

                bool? result = win.ShowDialog();

                if (result != true)
                    return;

                List<ExportTemplateColumnInfo> templateColumns = ExportTemplateHelper.GetTemplateColumns(win.SelectedTemplateId);

                if (templateColumns == null || templateColumns.Count == 0)
                {
                    MessageBox.Show("此模板沒有設定任何欄位!");
                    return;
                }

                DataTable exportTable = ExportTemplateHelper.BuildExportTableByTemplate(sourceTable, templateColumns);

                if (exportTable.Columns.Count == 0)
                {
                    MessageBox.Show("模板欄位與明細資料欄位不相符，無法匯出!");
                    return;
                }

                ExcelHelpers.ExportToExcel(exportTable, win.SelectedTemplateName);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
    }
}