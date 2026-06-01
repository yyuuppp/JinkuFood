using Newtonsoft.Json;

using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows;
using System.Windows.Controls;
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

namespace VisualStudioDocking.UserControls.客戶端作業
{
 
        public partial class U合約移轉管理 : UserControl
        {
            private DataTable dt客戶名 = null;
            private SQLDB mysql = new SQLDB();
            private WinBackgroundProgress mProgress;

            public U合約移轉管理()
            {
                InitializeComponent();
                Loaded += uc客戶端_合約移轉管理_Loaded;
            }

            private void uc客戶端_合約移轉管理_Loaded(object sender, RoutedEventArgs e)
            {
                Loaded -= uc客戶端_合約移轉管理_Loaded;

                try
                {
                    Loading客戶名();
                    UpdateGrid合約列表();
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void Loading客戶名()
            {
                dt客戶名 = mysql.GetCustomerInfo();

                cbo客戶編號.SelectionChanged -= cbo客戶編號_SelectionChanged;
                cbo客戶編號.ItemsSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名").DefaultView;
                cbo客戶編號.SelectionChanged += cbo客戶編號_SelectionChanged;
            }

            private string 取得目前客戶編號()
            {
                if (cbo客戶編號.SelectedValue != null)
                    return cbo客戶編號.SelectedValue.ToString();

                var row = cbo客戶編號.SelectedItem as DataRowView;
                if (row != null)
                    return row["客戶編號"]?.ToString() ?? "";

                return "";
            }

           
            private void btn重新整理_Click(object sender, RoutedEventArgs e)
            {
                UpdateGrid合約列表();
            }

            private void UpdateGrid合約列表()
            {
                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    string 客戶編號 = 取得目前客戶編號();

                    if (string.IsNullOrEmpty(客戶編號))
                    {
                        var result = db.ContractGoodsTransfers
                            .Select(p => new ContractGridRow
                            {
                                客戶編號 = p.客戶編號,
                                客戶簡稱 = p.客戶簡稱,
                                舊合約編號 = p.舊合約編號,
                                舊合約明細名稱 = p.舊合約明細名稱,
                                舊合約結束日 = p.舊合約結束日
                            })
                            .Distinct()
                            .OrderBy(s => s.舊合約結束日)
                            .ToList();

                        grid合約列表.ItemsSource = result;
                    }
                    else
                    {
                        var result = db.ContractGoodsTransfers
                            .Where(s => s.客戶編號 == 客戶編號)
                            .Select(p => new ContractGridRow
                            {
                                客戶編號 = p.客戶編號,
                                客戶簡稱 = p.客戶簡稱,
                                舊合約編號 = p.舊合約編號,
                                舊合約明細名稱 = p.舊合約明細名稱,
                                舊合約結束日 = p.舊合約結束日
                            })
                            .Distinct()
                            .OrderBy(s => s.舊合約結束日)
                            .ToList();

                        grid合約列表.ItemsSource = result;
                    }
                }

                UpdateGrid物料();
            }

            private void UpdateGrid物料()
            {
                var selected = grid合約列表.SelectedItem as ContractGridRow;
                if (selected == null)
                {
                    grid物料列表.ItemsSource = null;
                    return;
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    var result = db.ContractGoodsTransfers
                        .Where(s => s.舊合約編號 == selected.舊合約編號 && s.舊合約明細名稱 == selected.舊合約明細名稱)
                        .Select(p => new MaterialGridRow
                        {
                            狀態 = p.狀態,
                            物料編號 = p.物料編號,
                            物料品名 = p.物料品名,
                            新合約編號 = p.新合約編號,
                            新合約明細名稱 = p.新合約明細名稱,
                            新合約起始日 = p.新合約起始日
                        })
                        .ToList();

                    grid物料列表.ItemsSource = result;
                }
            }

            private void grid合約列表_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                UpdateGrid物料();
            }

            private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                if (!IsLoaded) return;
                UpdateGrid合約列表();
            }

            private void btn修改_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    var selected = grid合約列表.SelectedItem as ContractGridRow;
                    if (selected == null)
                    {
                        MessageBox.Show("尚未選取合約!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    string 已執行 = HelpFul_Enum.GetDescript(CONTRACT_GOOD_TRANSFER_STATUS.EXECUTED);

                    using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                    {
                        bool existed = db.ContractGoodsTransfers.Any(s1 =>
                            s1.舊合約編號 == selected.舊合約編號 &&
                            s1.舊合約明細名稱 == selected.舊合約明細名稱 &&
                            s1.狀態 == 已執行);

                        if (existed)
                        {
                            MessageBox.Show("此合約已有執行完成項目!不可修改!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        List<ContractGoodsTransfer> t = db.ContractGoodsTransfers
                            .Where(s => s.舊合約編號 == selected.舊合約編號 && s.舊合約明細名稱 == selected.舊合約明細名稱)
                            .ToList();

                        //U合約移轉新增 f = new U合約移轉新增(t);
                        //bool? dr = f.ShowDialog();
                        //if (dr == true)
                        //{
                        //    UpdateGrid物料();
                        //}
                    }
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void btn刪除_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    var selected = grid合約列表.SelectedItem as ContractGridRow;
                    if (selected == null)
                    {
                        MessageBox.Show("尚未選取合約!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    string 已創建 = HelpFul_Enum.GetDescript(CONTRACT_GOOD_TRANSFER_STATUS.CREATED);
                    string 已執行 = HelpFul_Enum.GetDescript(CONTRACT_GOOD_TRANSFER_STATUS.EXECUTED);

                    using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                    {
                        if (db.ContractGoodsTransfers.Any(s1 =>
                            s1.舊合約編號 == selected.舊合約編號 &&
                            s1.舊合約明細名稱 == selected.舊合約明細名稱 &&
                            s1.狀態 == 已執行))
                        {
                            MessageBox.Show("此合約移轉已執行,不可刪除!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        bool existed = db.ContractGoodsTransfers.Any(s1 =>
                            s1.舊合約編號 == selected.舊合約編號 &&
                            s1.舊合約明細名稱 == selected.舊合約明細名稱 &&
                            s1.狀態 == 已創建);

                        MessageBoxResult dr;
                        if (existed)
                        {
                            dr = MessageBox.Show("此合約尚有未執行完成項目!仍要刪除此合約?", "警告!", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                        }
                        else
                        {
                            dr = MessageBox.Show(
                                $"確定要刪除此合約移轉[{selected.舊合約編號},{selected.舊合約明細名稱}]!",
                                "警告!",
                                MessageBoxButton.OKCancel,
                                MessageBoxImage.Warning);
                        }

                        if (dr != MessageBoxResult.OK) return;

                        List<ContractGoodsTransfer> t = db.ContractGoodsTransfers
                            .Where(s => s.舊合約編號 == selected.舊合約編號 && s.舊合約明細名稱 == selected.舊合約明細名稱)
                            .ToList();

                        db.ContractGoodsTransfers.RemoveRange(t);
                        db.SaveChanges();
                    }

                    UpdateGrid合約列表();
                    MessageBox.Show(
                        $"刪除合約移轉[{selected.舊合約編號},{selected.舊合約明細名稱}]成功!",
                        "通知!",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            public Material Clone(Material src)
            {
                var clonedJson = JsonConvert.SerializeObject(src);
                return JsonConvert.DeserializeObject<Material>(clonedJson);
            }

            private void 取得合約單價(TaiJinnEntities db, ContractGoodsTransfer f,
                out float 舊合約倉租單價,
                out float 舊合約入庫單價,
                out float 舊合約出庫單價,
                out float 新合約倉租單價,
                out float 新合約入庫單價,
                out float 新合約出庫單價)
            {
                舊合約倉租單價 = 0;
                舊合約入庫單價 = 0;
                舊合約出庫單價 = 0;
                新合約倉租單價 = 0;
                新合約入庫單價 = 0;
                新合約出庫單價 = 0;

                string 已創建 = HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED);

                ContractListDetailView z1 = db.ContractListDetailViews
                    .FirstOrDefault(s => s.合約狀態 == 已創建
                                      && s.合約編號 == f.舊合約編號
                                      && s.合約明細名稱 == f.舊合約明細名稱);

                if (z1 != null && z1.倉租單價 != null)
                {
                    舊合約倉租單價 = (float)z1.倉租單價;
                    舊合約入庫單價 = (float)z1.入庫單價;
                    舊合約出庫單價 = (float)z1.出庫單價;
                }

                ContractListDetailView z2 = db.ContractListDetailViews
                    .FirstOrDefault(s => s.合約狀態 == 已創建
                                      && s.合約編號 == f.新合約編號
                                      && s.合約明細名稱 == f.新合約明細名稱);

                if (z2 != null && z2.倉租單價 != null)
                {
                    新合約倉租單價 = (float)z2.倉租單價;
                    新合約入庫單價 = (float)z2.入庫單價;
                    新合約出庫單價 = (float)z2.出庫單價;
                }
            }

            private StockOutListHistory 取得StockOutList(ContractGoodsTransfer f)
            {
                StockOutListHistory outList = new StockOutListHistory();
                outList.單號 = mysql.Get單號序號(單號種類.STKOT);
                outList.狀態 = HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED);
                outList.備註 = "換約作業";
                outList.客戶編號 = f.客戶編號;
                outList.客戶名 = f.客戶簡稱;
                outList.創建人員 = MyLogin.LoginUserName;
                outList.出庫日期 = f.舊合約結束日.AddDays(1);
                return outList;
            }

            private StockInListHistory 取得StockInList(ContractGoodsTransfer f)
            {
                StockInListHistory inList = new StockInListHistory();
                inList.單號 = mysql.Get單號序號(單號種類.STKIN);
                inList.合約編號 = f.新合約編號;
                inList.狀態 = HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED);
                inList.備註 = "換約作業";
                inList.客戶編號 = f.客戶編號;
                inList.客戶名稱 = f.客戶簡稱;
                inList.創建人員 = MyLogin.LoginUserName;
                inList.入庫日期 = f.新合約起始日;
                inList.收貨日期 = f.新合約起始日;
                return inList;
            }

            private StockOutListPalletHistory 取得StockOutListPallet(StockOutListHistory outList, Material m, int i)
            {
                StockOutListPalletHistory p = new StockOutListPalletHistory();
                p.單號 = outList.單號;
                p.序號 = 1;
                p.次序號 = i;
                p.出庫編號 = outList.單號 + "_" + p.序號 + "_" + p.次序號;
                p.入庫編號 = m.入庫編號;
                p.物料編號 = m.物料編號;
                p.物料品名 = m.物料品名;
                p.位置 = m.位置;
                p.單位 = m.單位;
                p.數量 = (int)m.數量;
                p.板數 = 1;
                p.棧板類型 = m.棧板類型;
                p.租賃棧板 = m.租賃棧板 == "Y" ? "R" : "";
                p.客戶編號 = m.客戶編號;
                p.合約編號 = m.合約編號;
                p.合約明細名稱 = m.合約明細名稱;
                p.入庫日期 = m.入庫日期;
                p.收貨日期 = m.收貨日期;
                p.有效期限 = m.有效期限;
                p.租賃棧板 = m.管制碼;
                p.說明 = m.說明;
                p.狀態 = outList.狀態;
                p.出庫日期 = outList.出庫日期;
                return p;
            }

            private StockInListPalletHistory 取得StockInListPallet(ContractGoodsTransfer f, StockInListHistory inList, Material m, int i)
            {
                StockInListPalletHistory p2 = new StockInListPalletHistory();
                p2.單號 = inList.單號;
                p2.序號 = 1;
                p2.次序號 = i;
                p2.入庫編號 = p2.單號 + "_" + p2.序號 + "_" + p2.次序號;
                p2.物料編號 = m.物料編號;
                p2.物料品名 = m.物料品名;
                p2.位置 = m.位置;
                p2.單位 = m.單位;
                p2.數量 = (int)m.數量;
                p2.棧板類型 = m.棧板類型;
                p2.租賃棧板 = m.租賃棧板;
                p2.客戶編號 = m.客戶編號;
                p2.合約編號 = inList.合約編號;
                p2.合約明細名稱 = f.新合約明細名稱;
                p2.有效期限 = m.有效期限;
                p2.到期通知 = m.到期通知;
                p2.製造日期 = null;
                p2.管制碼 = m.管制碼;
                p2.說明 = m.說明;
                p2.狀態 = inList.狀態;
                p2.入庫日期 = inList.入庫日期;
                return p2;
            }

            private StorageTransactionLog 取得StorageTransactionLog(StockOutListPalletHistory p, double 舊合約倉租單價)
            {
                StorageTransactionLog logOut = new StorageTransactionLog();
                logOut.客戶編號 = p.客戶編號;
                logOut.入庫編號 = p.入庫編號;
                logOut.物料編號 = p.物料編號;
                logOut.合約編號 = p.合約編號;
                logOut.合約明細名稱 = p.合約明細名稱;
                logOut.紀錄時間 = (DateTime)p.出庫日期;
                logOut.入庫滿板一板貨品數量 = 0;
                logOut.出庫滿板一板貨品數量 = 0;
                logOut.入庫不滿板貨品數量 = 0;
                logOut.出庫不滿板貨品數量 = 0;
                logOut.虛擬出庫滿板貨品數量 = (int)p.數量;
                logOut.虛擬入庫滿板貨品數量 = 0;
                logOut.棧板租還 = p.租賃棧板 == "R" ? -1 : 0;
                logOut.倉租單價 = 舊合約倉租單價;
                logOut.入庫單價 = 0;
                logOut.出庫單價 = 0;
                return logOut;
            }

            private StorageTransactionLog 取得StorageTransactionLog(StockInListPalletHistory p2, double 新合約倉租單價)
            {
                StorageTransactionLog logIn = new StorageTransactionLog();
                logIn.客戶編號 = p2.客戶編號;
                logIn.入庫編號 = p2.入庫編號;
                logIn.物料編號 = p2.物料編號;
                logIn.合約編號 = p2.合約編號;
                logIn.合約明細名稱 = p2.合約明細名稱;
                logIn.紀錄時間 = (DateTime)p2.入庫日期;
                logIn.入庫滿板一板貨品數量 = 0;
                logIn.出庫滿板一板貨品數量 = 0;
                logIn.入庫不滿板貨品數量 = 0;
                logIn.出庫不滿板貨品數量 = 0;
                logIn.虛擬入庫滿板貨品數量 = (int)p2.數量;
                logIn.虛擬出庫滿板貨品數量 = 0;
                logIn.棧板租還 = p2.租賃棧板 == "Y" ? 1 : 0;
                logIn.倉租單價 = 新合約倉租單價;
                logIn.入庫單價 = 0;
                logIn.出庫單價 = 0;
                return logIn;
            }

            private void btn執行合約移轉_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    var selected = grid合約列表.SelectedItem as ContractGridRow;
                    if (selected == null)
                    {
                        MessageBox.Show("尚未選取合約!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    string 客戶編號 = selected.客戶編號;
                    string 客戶簡稱 = selected.客戶簡稱;
                    string 舊合約編號 = selected.舊合約編號;
                    string 舊合約明細名稱 = selected.舊合約明細名稱;
                    DateTime 舊合約結束日 = selected.舊合約結束日;

                    string 已創建 = HelpFul_Enum.GetDescript(CONTRACT_GOOD_TRANSFER_STATUS.CREATED);

                    using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                    {
                        bool existed = db.ContractGoodsTransfers.Any(s1 =>
                            s1.舊合約編號 == 舊合約編號 &&
                            s1.舊合約明細名稱 == 舊合約明細名稱 &&
                            s1.狀態 == 已創建);

                        if (!existed)
                        {
                            MessageBox.Show("此合約轉移已全部執行!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        var contractgoodlist = db.ContractGoods
                            .Where(s => s.客戶編號 == 客戶編號 && s.合約編號 == 舊合約編號 && s.合約明細名稱 == 舊合約明細名稱)
                            .ToList();

                        foreach (var item in contractgoodlist)
                        {
                            if (!db.ContractGoodsTransfers.Any(s1 =>
                                s1.舊合約編號 == 舊合約編號 &&
                                s1.舊合約明細名稱 == 舊合約明細名稱 &&
                                s1.狀態 == 已創建 &&
                                s1.物料編號 == item.物料編號))
                            {
                                MessageBox.Show($"物料編號=[{item.物料編號}]無定義合約轉移,不可執行!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return;
                            }
                        }

                        if (db.MaterialsTransferDetailsViews.Any(s => s.舊合約編號 == 舊合約編號 && s.狀態 == 已創建))
                        {
                            MessageBox.Show("此舊合約物料有設定庫存移轉尚未執行!不可執行換約!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        if (db.StockOutListPallets.Any(s => s.合約編號 == 舊合約編號 && s.合約明細名稱 == 舊合約明細名稱))
                        {
                            MessageBox.Show("此舊合約物料有設定出庫尚未執行!不可執行換約!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        if (db.StockInListPallets.Any(s => s.合約編號 == 舊合約編號 && s.合約明細名稱 == 舊合約明細名稱))
                        {
                            MessageBox.Show("此舊合約物料有設定入庫尚未執行!不可執行換約!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }

                    if (舊合約結束日.Date > DateTime.Now.Date)
                    {
                        MessageBox.Show("尚未到達合約結束日期!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    MessageBoxResult dr = MessageBox.Show(
                        $"確定要將此合約移轉[{舊合約編號},{舊合約明細名稱}]? 所有舊合約物料將出庫, 並以新合約身分入庫, 此動作不可復原!",
                        "警告!",
                        MessageBoxButton.OKCancel,
                        MessageBoxImage.Warning);

                    if (dr != MessageBoxResult.OK) return;

                    mProgress = new WinBackgroundProgress();
                    mProgress.bw.DoWork += 執行移轉;
                    string[] parameters = new string[] { 舊合約編號, 舊合約明細名稱 };
                    mProgress.Show();
                    mProgress.bw.RunWorkerAsync(parameters);
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void 執行移轉(object sender, DoWorkEventArgs e)
            {
                string[] parameters = e.Argument as string[];
                string 舊合約編號 = parameters[0];
                string 舊合約明細名稱 = parameters[1];

                float 舊合約倉租單價 = 0;
                float 舊合約入庫單價 = 0;
                float 舊合約出庫單價 = 0;
                float 新合約倉租單價 = 0;
                float 新合約入庫單價 = 0;
                float 新合約出庫單價 = 0;

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                List<ContractGoodsTransfer> list = db.ContractGoodsTransfers
                    .Where(g => g.舊合約編號 == 舊合約編號 && g.舊合約明細名稱 == 舊合約明細名稱)
                    .ToList();

                mProgress.records_count = list.Count;

                mProgress.Dispatcher.Invoke(() =>
                {
                    mProgress.btn取消.Visibility = Visibility.Collapsed;
                    mProgress.btn暫停.Visibility = Visibility.Collapsed;
                });

                //var distinct = list.Distinct(x => x.舊合約編號, x => x.舊合約明細名稱).ToList();

                DateTime 舊合約結束日 = list[0].舊合約結束日;
                string 客戶編號 = list[0].客戶編號;

                var plts到期後用舊合約入庫 = db.StockInListPalletHistories
                    .Where(s => s.合約編號 == 舊合約編號 && s.合約明細名稱 == 舊合約明細名稱 && s.入庫日期 > 舊合約結束日)
                    .ToList();

                foreach (var pallet in plts到期後用舊合約入庫)
                {
                    var lst到期後用舊合約入庫 = db.StockInListHistories.FirstOrDefault(s => s.單號 == pallet.單號);
                    lst到期後用舊合約入庫.合約編號 = list[0].新合約編號;
                    pallet.合約編號 = list[0].新合約編號;
                    pallet.合約明細名稱 = list[0].新合約明細名稱;

                    var stkoutlisthist = db.StockOutListPalletHistories.Where(s => s.入庫編號 == pallet.入庫編號).ToList();
                    stkoutlisthist.ForEach(x => x.合約編號 = list[0].新合約編號);
                    stkoutlisthist.ForEach(x => x.合約明細名稱 = list[0].新合約明細名稱);

                    var trxLogs = db.StorageTransactionLogs.Where(s => s.入庫編號 == pallet.入庫編號).ToList();
                    trxLogs.ForEach(x => x.合約編號 = list[0].新合約編號);
                    trxLogs.ForEach(x => x.合約明細名稱 = list[0].新合約明細名稱);

                    var m = db.Materials.Where(s => s.入庫編號 == pallet.入庫編號).ToList();
                    m.ForEach(x => x.合約編號 = list[0].新合約編號);
                    m.ForEach(x => x.合約明細名稱 = list[0].新合約明細名稱);
                }

                var goods = db.ContractGoods
                    .Where(s => s.合約編號 == 舊合約編號 && s.合約明細名稱 == 舊合約明細名稱 && s.客戶編號 == 客戶編號)
                    .ToList();

                List<Material> oldMaterials = new List<Material>();
                foreach (var g in goods)
                {
                    var mat = db.Materials.Where(s =>
                        s.客戶編號 == 客戶編號 &&
                        s.物料編號 == g.物料編號 &&
                        s.合約編號 == g.合約編號 &&
                        s.合約明細名稱 == g.合約明細名稱 &&
                        s.入庫日期 <= 舊合約結束日).ToList();

                    foreach (var m in mat)
                    {
                        var stockoutlst = db.StockOutListPalletHistories
                            .Where(s => s.入庫編號 == m.入庫編號 && s.出庫日期 > 舊合約結束日)
                            .ToList();

                        int 出庫的數量 = stockoutlst.Count > 0 ? (int)stockoutlst.Sum(s => s.數量) : 0;
                        m.數量 += 出庫的數量;
                    }
                    oldMaterials.AddRange(mat);
                }

                int count = 0;
                foreach (ContractGoodsTransfer f in list)
                {
                    count++;
                    mProgress.current_record = count;
                    mProgress.sht_name = f.舊合約編號 + ":" + f.舊合約明細名稱 + ":" + f.物料編號 + "->" + f.新合約編號 + ":" + f.新合約明細名稱;
                    mProgress.bw.ReportProgress((int)(((double)mProgress.current_record / mProgress.records_count) * 100));

                    if (string.IsNullOrEmpty(f.新合約編號))
                    {
                        f.狀態 = "";
                        continue;
                    }

                    if (f.狀態 == HelpFul_Enum.GetDescript(CONTRACT_GOOD_TRANSFER_STATUS.EXECUTED))
                        continue;

                    取得合約單價(db, f,
                        out 舊合約倉租單價,
                        out 舊合約入庫單價,
                        out 舊合約出庫單價,
                        out 新合約倉租單價,
                        out 新合約入庫單價,
                        out 新合約出庫單價);

                    ContractList 舊合約 = db.ContractLists.FirstOrDefault(s => s.合約編號 == f.舊合約編號 && s.客戶編號 == f.客戶編號);
                    if (舊合約 != null && 舊合約.合約結束日 != f.舊合約結束日)
                    {
                        舊合約.合約結束日 = f.舊合約結束日;
                    }

                    StockOutListHistory outList = 取得StockOutList(f);
                    db.StockOutListHistories.Add(outList);

                    StockInListHistory inList = 取得StockInList(f);
                    db.StockInListHistories.Add(inList);

                    List<Material> materials = oldMaterials.Where(s => s.數量 > 0).ToList();
                    int i = 0;

                    foreach (Material 舊物料 in materials)
                    {
                        i += 1;

                        StockOutListPalletHistory p = 取得StockOutListPallet(outList, 舊物料, i);
                        StockInListPalletHistory p2 = 取得StockInListPallet(f, inList, 舊物料, i);

                        Material 新物料 = Clone(舊物料);
                        舊物料.數量 = 0;
                        舊物料.租賃棧板 = 舊物料.租賃棧板 == "Y" ? "N" : 舊物料.租賃棧板;

                        var mat = db.Materials.FirstOrDefault(s => s.入庫編號 == 舊物料.入庫編號);
                        if (mat != null)
                        {
                            mat.數量 = 0;
                            mat.租賃棧板 = 舊物料.租賃棧板 == "Y" ? "N" : 舊物料.租賃棧板;
                        }

                        新物料.合約編號 = f.新合約編號;
                        新物料.合約明細名稱 = f.新合約明細名稱;
                        新物料.入庫編號 = p2.入庫編號;
                        新物料.入庫日期 = inList.入庫日期;

                        var changeList = db.StockOutListPalletHistories
                            .Where(s => s.入庫編號 == 舊物料.入庫編號 && s.出庫日期 >= f.新合約起始日)
                            .ToList();

                        if (changeList.Count > 0)
                        {
                            var 總出庫量 = changeList.Sum(s => s.數量);
                            新物料.數量 = 新物料.數量 - 總出庫量;
                        }

                        db.Materials.Add(新物料);

                        changeList.ForEach(x => x.合約編號 = f.新合約編號);
                        changeList.ForEach(x => x.合約明細名稱 = f.新合約明細名稱);
                        changeList.ForEach(x => x.入庫編號 = 新物料.入庫編號);

                        var changeTrxList = db.StorageTransactionLogs
                            .Where(s => s.入庫編號 == 舊物料.入庫編號 && s.紀錄時間 >= f.新合約起始日)
                            .ToList();

                        changeTrxList.ForEach(x => x.合約編號 = f.新合約編號);
                        changeTrxList.ForEach(x => x.合約明細名稱 = f.新合約明細名稱);
                        changeTrxList.ForEach(x => x.入庫編號 = 新物料.入庫編號);

                        StorageTransactionLog logOut = 取得StorageTransactionLog(p, 舊合約倉租單價);
                        StorageTransactionLog logIn = 取得StorageTransactionLog(p2, 新合約倉租單價);

                        db.StorageTransactionLogs.Add(logOut);
                        db.StorageTransactionLogs.Add(logIn);
                        db.StockOutListPalletHistories.Add(p);
                        db.StockInListPalletHistories.Add(p2);
                    }

                    f.狀態 = HelpFul_Enum.GetDescript(CONTRACT_GOOD_TRANSFER_STATUS.EXECUTED);
                }

                var changeStorageStatisticsList = db.StorageStatistics
                    .Where(s => s.合約編號 == 舊合約編號 && s.合約明細名稱 == 舊合約明細名稱 && s.記帳日 > 舊合約結束日)
                    .ToList();

                db.StorageStatistics.RemoveRange(changeStorageStatisticsList);
                db.SaveChanges();

                DateTime lastDate = list[0].舊合約結束日;
                SQLDB mysql = new SQLDB();

                mProgress.sht_name = "產生最後一筆到今日的庫存統計表";
                mProgress.bw.ReportProgress(99);
                mysql.ExecDailyProcedure產生最後一筆到今日的庫存統計表(lastDate.ToString("yyyy-MM-dd"));

                mProgress.Dispatcher.Invoke(() =>
                {
                    mProgress.Close();
                });

                MessageBox.Show($"合約移轉[{舊合約編號},{舊合約明細名稱}]成功!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);

                Dispatcher.Invoke(() =>
                {
                    UpdateGrid合約列表();
                });
            }

            public class ContractGridRow
            {
                public string 客戶編號 { get; set; }
                public string 客戶簡稱 { get; set; }
                public string 舊合約編號 { get; set; }
                public string 舊合約明細名稱 { get; set; }
                public DateTime 舊合約結束日 { get; set; }
            }

            public class MaterialGridRow
            {
                public string 狀態 { get; set; }
                public string 物料編號 { get; set; }
                public string 物料品名 { get; set; }
                public string 新合約編號 { get; set; }
                public string 新合約明細名稱 { get; set; }
                public DateTime? 新合約起始日 { get; set; }
            }
        }
    }