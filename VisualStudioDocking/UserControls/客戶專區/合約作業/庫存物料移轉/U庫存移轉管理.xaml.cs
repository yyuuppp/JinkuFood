using Newtonsoft.Json;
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

namespace VisualStudioDocking.UserControls.客戶端作業
{
    /// <summary>
    /// Interaction logic for U庫存移轉管理.xaml
    /// </summary>
    public partial class U庫存移轉管理 : UserControl
    {



        private DataTable dt客戶名 = null;
        private DataTable dtMaterialInfo = null;
        private SQLDB mysql = new SQLDB();

        public U庫存移轉管理()
        {
            InitializeComponent();
            Loaded += Win客戶端_庫存移轉管理_Loaded;
        }

        private void Win客戶端_庫存移轉管理_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                dt日期迄.SelectedDate = DateTime.Now;
                dt日期起.SelectedDate = DateTime.Now.AddDays(-30);

                Loading客戶名();
                Loading狀態();
                Loading物料編號();

                UpdateGrid庫存物料移轉();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading客戶名()
        {
            dt客戶名 = mysql.GetCustomerInfo();
            DataTable dt = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名");

            cbo客戶編號.ItemsSource = dt.DefaultView;
            cbo客戶編號.DisplayMemberPath = "客戶編號";
            cbo客戶編號.SelectedValuePath = "客戶編號";
            cbo客戶編號.SelectedIndex = -1;
        }

        private void Loading狀態()
        {
            cbo狀態.ItemsSource = new List<string>
            {
                HelpFul_Enum.GetDescript(MATERIALS_TRANSFER_STATUS.CREATED),
                HelpFul_Enum.GetDescript(MATERIALS_TRANSFER_STATUS.EXECUTED)
            };

            cbo狀態.SelectedIndex = -1;
        }

        private void Loading物料編號()
        {
            if (cbo客戶編號.SelectedValue == null)
            {
                cbo物料編號.ItemsSource = null;
                return;
            }

            string 客戶編號 = cbo客戶編號.SelectedValue.ToString();
            dtMaterialInfo = mysql.GetContractGoods(
                HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED),
                客戶編號);

            DataTable tmp = dtMaterialInfo.DefaultView.ToTable(true, "物料編號", "物料品名");

            cbo物料編號.ItemsSource = tmp.DefaultView;
            cbo物料編號.DisplayMemberPath = "物料編號";
            cbo物料編號.SelectedValuePath = "物料編號";
            cbo物料編號.SelectedIndex = -1;
        }

        private void UpdateGrid庫存物料移轉()
        {
            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                string 客戶編號 = cbo客戶編號.SelectedValue?.ToString() ?? "";
                string 狀態 = cbo狀態.SelectedItem?.ToString() ?? "";
                DateTime 日期起 = dt日期起.SelectedDate ?? DateTime.MinValue;
                DateTime 日期迄 = dt日期迄.SelectedDate ?? DateTime.MaxValue;

                List<MaterialsTransfer> list = db.MaterialsTransfers.ToList();

                if (!string.IsNullOrEmpty(客戶編號))
                    list = list.Where(s => s.舊客戶編號 == 客戶編號).ToList();

                if (!string.IsNullOrEmpty(狀態))
                    list = list.Where(s => s.狀態 == 狀態).ToList();

                list = list
                    .Where(s => s.物料舊合約結束日 >= 日期起 && s.物料舊合約結束日 <= 日期迄)
                    .ToList();

                grid庫存物料移轉.ItemsSource = list;
            }
        }

        private void UpdateGrid庫存物料移轉明細()
        {
            var selected = grid庫存物料移轉.SelectedItem as MaterialsTransfer;
            if (selected == null)
            {
                grid庫存物料移轉明細.ItemsSource = null;
                return;
            }

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                string 單號 = selected.單號;
                List<MaterialsTransferDetail> list = db.MaterialsTransferDetails
                    .Where(s => s.單號 == 單號)
                    .ToList();

                grid庫存物料移轉明細.ItemsSource = list;
            }
        }

        private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Loading物料編號();
        }

        private void grid庫存物料移轉_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateGrid庫存物料移轉明細();
        }

        private void btn搜尋_Click(object sender, RoutedEventArgs e)
        {
            UpdateGrid庫存物料移轉();
            UpdateGrid庫存物料移轉明細();

            if (grid庫存物料移轉.Items.Count <= 0)
            {
                MessageBox.Show("查無資料!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btn新增庫存移轉_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var uc = new U庫存移轉新增();

                var win = new Window
                {
                    Title = "新增庫存移轉",
                    Width = 1000,
                    Height = 700,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                    Content = uc
                };

                bool? dr = win.ShowDialog();
                if (dr == true)
                {
                    UpdateGrid庫存物料移轉();
                    UpdateGrid庫存物料移轉明細();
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
                var row = grid庫存物料移轉.SelectedItem as MaterialsTransfer;
                if (row == null)
                {
                    MessageBox.Show("尚未選取庫存移轉單!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int id = row.ID;
                string 單號 = row.單號;

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    bool existed = db.MaterialsTransfers.Any(s => s.ID == id);
                    if (existed)
                    {
                        string 狀態 = db.MaterialsTransfers
                            .Where(s => s.ID == id)
                            .Select(s => s.狀態)
                            .FirstOrDefault();

                        if (狀態 == HelpFul_Enum.GetDescript(MATERIALS_TRANSFER_STATUS.EXECUTED))
                        {
                            MessageBox.Show("此庫存移轉單已經執行,不能刪除!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }

                    var dr = MessageBox.Show(
                        $"確定要刪除庫存移轉單[{單號}]? 此下所有物料移轉設定將被刪除!",
                        "警告!",
                        MessageBoxButton.OKCancel,
                        MessageBoxImage.Warning);

                    if (dr != MessageBoxResult.OK) return;

                    List<MaterialsTransfer> t = db.MaterialsTransfers
                        .Where(s => s.單號 == 單號 && s.ID == id)
                        .ToList();

                    db.MaterialsTransfers.RemoveRange(t);
                    db.SaveChanges();

                    List<MaterialsTransferDetail> dlist = db.MaterialsTransferDetails
                        .Where(s => s.單號 == 單號)
                        .ToList();

                    db.MaterialsTransferDetails.RemoveRange(dlist);
                    db.SaveChanges();
                }

                MessageBox.Show($"刪除庫存移轉單[{單號}]成功!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);

                UpdateGrid庫存物料移轉();
                UpdateGrid庫存物料移轉明細();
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

        private void btn執行庫存移轉_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var row = grid庫存物料移轉.SelectedItem as MaterialsTransfer;
                if (row == null)
                {
                    MessageBox.Show("尚未選取庫存物料移轉!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int ID = row.ID;
                string 舊客戶編號 = row.舊客戶編號;
                string 物料編號 = row.物料編號;
                string 單號 = row.單號;

                var dr = MessageBox.Show(
                    $"確定要將此物料[{物料編號}]做庫存移轉? 所有物料將出庫並以新合約身分入庫, 此動作不可復原!",
                    "警告!",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Warning);

                if (dr != MessageBoxResult.OK)
                    return;

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    MaterialsTransfer f = db.MaterialsTransfers.FirstOrDefault(s => s.ID == ID);
                    if (f == null)
                    {
                        MessageBox.Show("找不到庫存移轉資料!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    DateTime 物料舊合約結束日 = f.物料舊合約結束日;
                    string 新合約編號 = f.新合約編號;
                    string 新合約明細名稱 = f.新合約明細名稱;
                    string 新物料編號 = f.新物料編號;
                    string 新客戶編號 = f.新客戶編號;
                    DateTime 物料新合約起始日 = f.物料新合約起始日;

                    string 已執行 = HelpFul_Enum.GetDescript(MATERIALS_TRANSFER_STATUS.EXECUTED);
                    bool existed = db.MaterialsTransfers.Any(s1 => s1.ID == ID && s1.狀態 == 已執行);

                    if (existed)
                    {
                        MessageBox.Show($"此單[{單號}]的庫存轉移已執行過!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    bool 新物料存在於合約 = db.ContractGoodsViews.Any(s =>
                        s.客戶編號 == 新客戶編號 &&
                        s.合約編號 == 新合約編號 &&
                        s.合約明細名稱 == 新合約明細名稱 &&
                        s.物料編號 == 新物料編號 &&
                        s.合約起始日 <= 物料新合約起始日 &&
                        s.合約結束日 >= 物料新合約起始日);

                    if (!新物料存在於合約)
                    {
                        MessageBox.Show(
                            $"此單[{單號}]的新物料[{新物料編號}]在起始日無合約執行中!新合約編號=[{新合約編號}]在物料新合約起始日[{物料新合約起始日:yyyy-MM-dd}]並無執行!",
                            "警告!",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    List<MaterialsTransferDetail> details = db.MaterialsTransferDetails
                        .Where(s => s.單號 == 單號)
                        .ToList();

                    foreach (MaterialsTransferDetail d in details)
                    {
                        string 入庫編號 = d.入庫編號;
                        string 舊合約編號 = d.舊合約編號;
                        string 舊合約明細名稱 = d.舊合約明細名稱;
                        string 租賃棧板 = d.租賃棧板;
                        int 數量 = (int)d.數量;
                        string 位置 = d.位置;

                        bool 舊物料存在於合約 = db.ContractGoodsViews.Any(s =>
                            s.合約編號 == 舊合約編號 &&
                            s.合約明細名稱 == 舊合約明細名稱 &&
                            s.客戶編號 == 舊客戶編號 &&
                            s.物料編號 == 物料編號 &&
                            s.合約起始日 <= 物料舊合約結束日 &&
                            s.合約結束日 >= 物料舊合約結束日);

                        if (!舊物料存在於合約)
                        {
                            MessageBox.Show(
                                $"此入庫編號[{入庫編號}]的物料[{物料編號}]在結束日無合約執行中!舊合約編號=[{舊合約編號}]在物料舊合約結束日[{物料舊合約結束日:yyyy-MM-dd}]已無執行!",
                                "警告!",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }

                        if (租賃棧板 == "Y")
                        {
                            bool 新客戶有對應的棧板租賃 = db.PalletRentContracts.Any(s =>
                                s.客戶編號 == 新客戶編號 &&
                                s.合約起始日 <= 物料新合約起始日 &&
                                s.合約結束日 >= 物料新合約起始日);

                            if (!新客戶有對應的棧板租賃)
                            {
                                MessageBox.Show(
                                    $"此入庫編號[{入庫編號}]有棧板租賃, 新客戶在物料新合約起始日[{物料新合約起始日:yyyy-MM-dd}]並無棧板租賃合約!",
                                    "警告!",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                                return;
                            }
                        }

                        bool 物料數量位置正確 = db.Materials.Any(s =>
                            s.入庫編號 == 入庫編號 &&
                            s.位置 == 位置 &&
                            s.數量 == 數量);

                        if (!物料數量位置正確)
                        {
                            bool 仍存在 = db.Materials.Any(s => s.入庫編號 == 入庫編號);

                            if (仍存在)
                            {
                                string 庫存位置 = db.Materials.Where(s => s.入庫編號 == 入庫編號).Select(s => s.位置).FirstOrDefault();
                                int 庫存數量 = (int)db.Materials.Where(s => s.入庫編號 == 入庫編號).Select(s => s.數量).FirstOrDefault();

                                MessageBox.Show(
                                    $"此入庫編號[{入庫編號}]的數量[{數量}]和位置[{位置}]已異動! 庫存位置=[{庫存位置}],庫存數量=[{庫存數量}]",
                                    "警告!",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                            }
                            else
                            {
                                MessageBox.Show(
                                    $"此入庫編號[{入庫編號}]已不存在!",
                                    "警告!",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                            }

                            return;
                        }

                        string 已創建 = HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED);
                        string 已結單 = HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED);

                        bool 移轉日之後有出庫單 = db.StockOutListPallets.Any(s =>
                            s.入庫編號 == 入庫編號 &&
                            (s.狀態 == 已創建 || s.狀態 == 已結單) &&
                            s.出庫日期 >= 物料舊合約結束日);

                        if (移轉日之後有出庫單)
                        {
                            string 出庫單編號 = db.StockOutListPallets
                                .Where(s => s.入庫編號 == 入庫編號 &&
                                            (s.狀態 == 已創建 || s.狀態 == 已結單) &&
                                            s.出庫日期 >= 物料舊合約結束日)
                                .Select(s => s.出庫編號)
                                .FirstOrDefault();

                            MessageBox.Show(
                                $"此入庫編號[{入庫編號}]在移轉日之後仍有出庫單! 出庫單編號=[{出庫單編號}]",
                                "警告!",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }

                        if (物料舊合約結束日.Date > DateTime.Now.Date)
                        {
                            MessageBox.Show(
                                $"尚未到達物料舊合約結束日[{物料舊合約結束日}]!",
                                "警告!",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }
                    }

                    StockOutListHistory outList = 取得StockOutList(f);
                    db.StockOutListHistories.Add(outList);

                    StockInListHistory inList = 取得StockInList(f);
                    db.StockInListHistories.Add(inList);

                    int i = 0;
                    foreach (MaterialsTransferDetail d in details)
                    {
                        i++;

                        float 舊合約倉租單價;
                        float 舊合約入庫單價;
                        float 舊合約出庫單價;
                        float 新合約倉租單價;
                        float 新合約入庫單價;
                        float 新合約出庫單價;

                        取得合約單價(
                            f, d,
                            out 舊合約倉租單價,
                            out 舊合約入庫單價,
                            out 舊合約出庫單價,
                            out 新合約倉租單價,
                            out 新合約入庫單價,
                            out 新合約出庫單價);

                        Material m = db.Materials.FirstOrDefault(a => a.入庫編號 == d.入庫編號);
                        if (m == null) continue;

                        StockOutListPalletHistory p = 取得StockOutListPallet(outList, m, i);
                        StockInListPalletHistory p2 = 取得StockInListPallet(f, inList, m, i);

                        Material mb = Clone(m);
                        m.數量 = 0;
                        m.租賃棧板 = m.租賃棧板 == "Y" ? "N" : m.租賃棧板;

                        mb.客戶編號 = f.新客戶編號;
                        mb.物料編號 = f.新物料編號;
                        mb.物料品名 = f.新物料品名;
                        mb.合約編號 = f.新合約編號;
                        mb.合約明細名稱 = f.新合約明細名稱;
                        mb.入庫編號 = p2.入庫編號;
                        mb.入庫日期 = inList.入庫日期;

                        db.Materials.Add(mb);

                        StorageTransactionLog logOut = 取得StorageTransactionLog(p, 舊合約倉租單價);
                        StorageTransactionLog logIn = 取得StorageTransactionLog(p2, 新合約倉租單價);

                        db.StorageTransactionLogs.Add(logOut);
                        db.StorageTransactionLogs.Add(logIn);

                        db.StockOutListPalletHistories.Add(p);
                        db.StockInListPalletHistories.Add(p2);

                        f.狀態 = HelpFul_Enum.GetDescript(CONTRACT_GOOD_TRANSFER_STATUS.EXECUTED);
                    }

                    db.SaveChanges();
                }

                MessageBox.Show($"庫存移轉[{單號},{物料編號}]成功!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);

                UpdateGrid庫存物料移轉();
                UpdateGrid庫存物料移轉明細();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn刪除物料移轉_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var row = grid庫存物料移轉明細.SelectedItem as MaterialsTransferDetail;
                if (row == null)
                {
                    MessageBox.Show("尚未選取欲刪除的庫存物料移轉明細!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string 入庫編號 = row.入庫編號;
                string 單號 = row.單號;

                var dr = MessageBox.Show(
                    $"確定要刪除此入庫編號[{入庫編號}]的物料庫存移轉單?",
                    "警告!",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Warning);

                if (dr != MessageBoxResult.OK) return;

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    List<MaterialsTransferDetail> t = db.MaterialsTransferDetails
                        .Where(s => s.單號 == 單號 && s.入庫編號 == 入庫編號)
                        .ToList();

                    db.MaterialsTransferDetails.RemoveRange(t);
                    db.SaveChanges();
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    if (!db.MaterialsTransferDetails.Any(s => s.單號 == 單號))
                    {
                        List<MaterialsTransfer> list = db.MaterialsTransfers
                            .Where(s => s.單號 == 單號)
                            .ToList();

                        db.MaterialsTransfers.RemoveRange(list);
                        db.SaveChanges();
                    }
                }

                MessageBox.Show(
                    $"刪除此入庫編號[{入庫編號}]的物料庫存移轉單成功!",
                    "通知!",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                UpdateGrid庫存物料移轉();
                UpdateGrid庫存物料移轉明細();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void 取得合約單價(
            MaterialsTransfer f,
            MaterialsTransferDetail d,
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

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                string 已創建 = HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED);

                ContractListDetailView z1 = db.ContractListDetailViews.FirstOrDefault(s =>
                    s.合約狀態 == 已創建 &&
                    s.合約編號 == d.舊合約編號 &&
                    s.合約明細名稱 == d.舊合約明細名稱);

                if (z1 != null && z1.倉租單價 != null)
                {
                    舊合約倉租單價 = (float)z1.倉租單價;
                    舊合約入庫單價 = (float)z1.入庫單價;
                    舊合約出庫單價 = (float)z1.出庫單價;
                }

                ContractListDetailView z2 = db.ContractListDetailViews.FirstOrDefault(s =>
                    s.合約狀態 == 已創建 &&
                    s.合約編號 == f.新合約編號 &&
                    s.合約明細名稱 == f.新合約明細名稱);

                if (z2 != null && z2.倉租單價 != null)
                {
                    新合約倉租單價 = (float)z2.倉租單價;
                    新合約入庫單價 = (float)z2.入庫單價;
                    新合約出庫單價 = (float)z2.出庫單價;
                }
            }
        }

        private StockOutListHistory 取得StockOutList(MaterialsTransfer f)
        {
            return new StockOutListHistory
            {
                單號 = mysql.Get單號序號(單號種類.STKOT),
                狀態 = HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED),
                備註 = "庫存移轉",
                客戶編號 = f.舊客戶編號,
                客戶名 = f.舊客戶簡稱,
                創建人員 = MyLogin.LoginUserName,
                出庫日期 = f.物料新合約起始日
            };
        }

        private StockInListHistory 取得StockInList(MaterialsTransfer f)
        {
            return new StockInListHistory
            {
                單號 = mysql.Get單號序號(單號種類.STKIN),
                合約編號 = f.新合約編號,
                狀態 = HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED),
                備註 = "庫存移轉",
                客戶編號 = f.新客戶編號,
                客戶名稱 = f.新客戶簡稱,
                創建人員 = MyLogin.LoginUserName,
                入庫日期 = f.物料新合約起始日,
                收貨日期 = f.物料新合約起始日
            };
        }

        private StockOutListPalletHistory 取得StockOutListPallet(StockOutListHistory outList, Material m, int i)
        {
            return new StockOutListPalletHistory
            {
                單號 = outList.單號,
                序號 = 1,
                次序號 = i,
                出庫編號 = outList.單號 + "_1_" + i,
                入庫編號 = m.入庫編號,
                物料編號 = m.物料編號,
                物料品名 = m.物料品名,
                位置 = m.位置,
                單位 = m.單位,
                數量 = (int)m.數量,
                板數 = 1,
                棧板類型 = m.棧板類型,
                租賃棧板 = m.租賃棧板 == "Y" ? "R" : "",
                客戶編號 = m.客戶編號,
                合約編號 = m.合約編號,
                合約明細名稱 = m.合約明細名稱,
                入庫日期 = m.入庫日期,
                收貨日期 = m.收貨日期,
                有效期限 = m.有效期限,
                管制碼 = m.管制碼,
                說明 = m.說明,
                狀態 = outList.狀態,
                出庫日期 = outList.出庫日期
            };
        }

        private StockInListPalletHistory 取得StockInListPallet(MaterialsTransfer f, StockInListHistory inList, Material m, int i)
        {
            return new StockInListPalletHistory
            {
                單號 = inList.單號,
                序號 = 1,
                次序號 = i,
                入庫編號 = inList.單號 + "_1_" + i,
                物料編號 = f.新物料編號,
                物料品名 = f.新物料品名,
                位置 = m.位置,
                單位 = m.單位,
                數量 = (int)m.數量,
                棧板類型 = m.棧板類型,
                租賃棧板 = m.租賃棧板,
                客戶編號 = f.新客戶編號,
                合約編號 = inList.合約編號,
                合約明細名稱 = f.新合約明細名稱,
                有效期限 = m.有效期限,
                到期通知 = m.到期通知,
                製造日期 = null,
                管制碼 = m.管制碼,
                說明 = m.說明,
                狀態 = inList.狀態,
                入庫日期 = inList.入庫日期
            };
        }

        private StorageTransactionLog 取得StorageTransactionLog(StockOutListPalletHistory p, double 舊合約倉租單價)
        {
            return new StorageTransactionLog
            {
                客戶編號 = p.客戶編號,
                入庫編號 = p.入庫編號,
                物料編號 = p.物料編號,
                合約編號 = p.合約編號,
                合約明細名稱 = p.合約明細名稱,
                紀錄時間 = (DateTime)p.出庫日期,
                入庫滿板一板貨品數量 = 0,
                出庫滿板一板貨品數量 = 0,
                入庫不滿板貨品數量 = 0,
                出庫不滿板貨品數量 = 0,
                虛擬出庫滿板貨品數量 = (int)p.數量,
                虛擬入庫滿板貨品數量 = 0,
                棧板租還 = p.租賃棧板 == "R" ? -1 : 0,
                倉租單價 = 舊合約倉租單價,
                入庫單價 = 0,
                出庫單價 = 0
            };
        }

        private StorageTransactionLog 取得StorageTransactionLog(StockInListPalletHistory p2, double 新合約倉租單價)
        {
            return new StorageTransactionLog
            {
                客戶編號 = p2.客戶編號,
                入庫編號 = p2.入庫編號,
                物料編號 = p2.物料編號,
                合約編號 = p2.合約編號,
                合約明細名稱 = p2.合約明細名稱,
                紀錄時間 = (DateTime)p2.入庫日期,
                入庫滿板一板貨品數量 = 0,
                出庫滿板一板貨品數量 = 0,
                入庫不滿板貨品數量 = 0,
                出庫不滿板貨品數量 = 0,
                虛擬入庫滿板貨品數量 = (int)p2.數量,
                虛擬出庫滿板貨品數量 = 0,
                棧板租還 = p2.租賃棧板 == "Y" ? 1 : 0,
                倉租單價 = 新合約倉租單價,
                入庫單價 = 0,
                出庫單價 = 0
            };
        }
    }
}