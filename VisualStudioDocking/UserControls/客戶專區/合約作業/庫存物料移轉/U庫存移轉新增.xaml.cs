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
    /// Interaction logic for U庫存移轉新增.xaml
    /// </summary>
    public partial class U庫存移轉新增 : UserControl
    {

        private SQLDB mysql = new SQLDB();
        private DataTable dt客戶名 = null;
        private DataTable dtMaterialInfo = null;

        public MaterialsTransfer f = new MaterialsTransfer();
        public List<MaterialsTransferDetail> mtlist = new List<MaterialsTransferDetail>();

        private readonly List<MaterialRowVm> _grid物料Rows = new List<MaterialRowVm>();
        private bool canceled = false;

        public U庫存移轉新增(MaterialsTransfer f, List<MaterialsTransferDetail> mtlist)
        {
            this.f = f;
            this.mtlist = mtlist ?? new List<MaterialsTransferDetail>();
            InitializeComponent();
            Loaded += uc客戶端_庫存移轉新增_Loaded;
            Unloaded += uc客戶端_庫存移轉新增_Unloaded;
        }

        public U庫存移轉新增()
        {
            InitializeComponent();
            Loaded += uc客戶端_庫存移轉新增_Loaded;
            Unloaded += uc客戶端_庫存移轉新增_Unloaded;
        }

        private void uc客戶端_庫存移轉新增_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= uc客戶端_庫存移轉新增_Loaded;

            try
            {
                Loading客戶名();
                Loading物料編號();
                LoadingInitial();
                UpdateGrid庫存移轉();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void uc客戶端_庫存移轉新增_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                檢查退還單號序號();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private string 取得ComboSelectedValue(ComboBox cbo, string fallbackColumn = "")
        {
            if (cbo.SelectedValue != null)
                return cbo.SelectedValue.ToString();

            var row = cbo.SelectedItem as DataRowView;
            if (row != null)
            {
                if (!string.IsNullOrEmpty(fallbackColumn) && row.Row.Table.Columns.Contains(fallbackColumn))
                    return row[fallbackColumn]?.ToString() ?? "";

                if (row.Row.Table.Columns.Count > 0)
                    return row[0]?.ToString() ?? "";
            }

            return string.IsNullOrWhiteSpace(cbo.Text) ? "" : cbo.Text.Trim();
        }

        private void LoadingInitial()
        {
            f = new MaterialsTransfer();
            f.單號 = mysql.Get單號序號(單號種類.MATERIALS_TRANSFER_NO);
            f.狀態 = "";
            mtlist = new List<MaterialsTransferDetail>();
        }

        private void Loading客戶名()
        {
            dt客戶名 = mysql.GetCustomerInfo();

            cbo客戶編號.SelectionChanged -= cbo客戶編號_SelectionChanged;
            cbo客戶編號.ItemsSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名").DefaultView;
            cbo客戶編號.SelectedIndex = -1;
            cbo客戶編號.Text = "";
            cbo客戶編號.SelectionChanged += cbo客戶編號_SelectionChanged;
        }

        private void Loading物料編號()
        {
            string 客戶編號 = 取得ComboSelectedValue(cbo客戶編號, "客戶編號");
            if (string.IsNullOrWhiteSpace(客戶編號))
            {
                cbo物料編號.ItemsSource = null;
                cbo物料編號.Text = "";
                return;
            }

            dtMaterialInfo = mysql.GetContractGoods(HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED), 客戶編號);
            DataTable tmp = dtMaterialInfo.DefaultView.ToTable(true, "物料編號", "物料品名");

            cbo物料編號.SelectionChanged -= cbo物料編號_SelectionChanged;
            cbo物料編號.ItemsSource = tmp.DefaultView;
            cbo物料編號.SelectedIndex = -1;
            cbo物料編號.Text = "";
            cbo物料編號.SelectionChanged += cbo物料編號_SelectionChanged;
        }

        private void LoadingGrid物料()
        {
            string 客戶編號 = 取得ComboSelectedValue(cbo客戶編號, "客戶編號");
            string 物料編號 = 取得ComboSelectedValue(cbo物料編號, "物料編號");

            if (string.IsNullOrWhiteSpace(客戶編號) || string.IsNullOrWhiteSpace(物料編號))
            {
                _grid物料Rows.Clear();
                grid物料.ItemsSource = null;
                return;
            }

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                List<Material> materials = db.Materials
                    .Where(s => s.客戶編號.Equals(客戶編號) && s.物料編號.Equals(物料編號) && s.數量 > 0)
                    .ToList();

                _grid物料Rows.Clear();

                if (materials.Count <= 0)
                {
                    grid物料.ItemsSource = null;
                    return;
                }

                string 已創建 = HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED);

                foreach (var m in materials)
                {
                    bool 出庫中 = db.StockOutListPallets.Any(s => s.入庫編號.Equals(m.入庫編號) && s.狀態.Equals(已創建));

                    var row = new MaterialRowVm
                    {
                        選取 = false,
                        狀態 = 出庫中 ? "出庫中不可移轉" : "",
                        合約編號 = m.合約編號,
                        合約明細名稱 = m.合約明細名稱,
                        入庫編號 = m.入庫編號,
                        數量 = (int)m.數量,
                        位置 = m.位置,
                        收貨日期 = m.收貨日期,
                        有效期限 = m.有效期限,
                        入庫日期 = m.入庫日期,
                        租賃棧板 = m.租賃棧板,
                        選取唯讀 = 出庫中
                    };

                    _grid物料Rows.Add(row);
                }
            }

            grid物料.ItemsSource = null;
            grid物料.ItemsSource = _grid物料Rows;

            UpdateGrid物料();
        }

        private void UpdateGrid物料()
        {
            foreach (var row in _grid物料Rows)
            {
                if (mtlist.Any(s => s.入庫編號.Equals(row.入庫編號)))
                {
                    row.選取唯讀 = true;
                    row.選取 = false;
                    row.狀態 = "已選取";
                }
                else if (row.狀態 != "出庫中不可移轉")
                {
                    row.選取唯讀 = false;
                    row.選取 = false;
                    row.狀態 = "";
                }
            }

            grid物料.ItemsSource = null;
            grid物料.ItemsSource = _grid物料Rows;
        }

        private void btn移轉_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string 客戶編號 = 取得ComboSelectedValue(cbo客戶編號, "客戶編號");
                string 物料編號 = 取得ComboSelectedValue(cbo物料編號, "物料編號");

                if (string.IsNullOrWhiteSpace(客戶編號))
                {
                    MessageBox.Show("尚未選擇客戶編號!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(物料編號))
                {
                    MessageBox.Show("尚未選擇物料編號!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    f.物料編號 = 物料編號;
                    f.舊客戶編號 = 客戶編號;
                    f.舊客戶簡稱 = db.Customers.Where(s => s.客戶編號.Equals(f.舊客戶編號)).Select(s => s.客戶名).FirstOrDefault();
                    f.物料品名 = db.MaterialInfoes.Where(s => s.物料編號.Equals(f.物料編號) && s.客戶編號.Equals(f.舊客戶編號)).Select(s => s.物料品名).FirstOrDefault();

                    int count = 0;

                    foreach (var row in _grid物料Rows)
                    {
                        if (!row.選取) continue;
                        if (row.狀態 == "已選取") continue;

                        count++;

                        MaterialsTransferDetail p = new MaterialsTransferDetail();
                        p.入庫編號 = row.入庫編號;

                        Material m = db.Materials.FirstOrDefault(s1 => s1.入庫編號.Equals(row.入庫編號));

                        p.單號 = f.單號;
                        p.數量 = (int)m.數量;
                        p.位置 = m.位置;
                        p.收貨日期 = m.收貨日期;
                        p.入庫日期 = m.入庫日期;
                        p.有效期限 = m.有效期限;
                        p.租賃棧板 = m.租賃棧板;
                        p.舊合約編號 = m.合約編號;
                        p.舊合約明細名稱 = m.合約明細名稱;

                        if (!mtlist.Any(s1 => s1.入庫編號.Equals(p.入庫編號)))
                            mtlist.Add(p);
                    }

                    if (count == 0)
                    {
                        MessageBox.Show("尚未勾選物料!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    W庫存移轉設定新客戶 x = new W庫存移轉設定新客戶(f, mtlist);
                    bool? dr = x.ShowDialog();

                    if (dr == true)
                    {
                        f = x.f;
                        UpdateGrid物料();
                        UpdateGrid庫存移轉();
                    }
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void UpdateGrid庫存移轉()
        {
            if (mtlist.Count <= 0)
            {
                grid庫存移轉.ItemsSource = null;
                return;
            }

            for (int i = 0; i < mtlist.Count; i++)
            {
                mtlist[i].ID = i + 1;
            }

            var result = mtlist.Select(m => new MaterialsTransferDetailGridRow
            {
                ID = m.ID,
                入庫編號 = m.入庫編號,
                數量 = m.數量,
                位置 = m.位置,
                收貨日期 = m.收貨日期,
                入庫日期 = m.入庫日期,
                有效期限 = m.有效期限,
                租賃棧板 = m.租賃棧板,
                舊合約編號 = m.舊合約編號,
                舊合約明細名稱 = m.舊合約明細名稱,
                狀態 = f.狀態,
                物料舊合約結束日 = f.物料舊合約結束日,
                新物料編號 = f.新物料編號,
                新物料品名 = f.新物料品名,
                新客戶編號 = f.新客戶編號,
                新客戶簡稱 = f.新客戶簡稱,
                新合約編號 = f.新合約編號,
                新合約明細名稱 = f.新合約明細名稱,
                物料新合約起始日 = f.物料新合約起始日
            }).ToList();

            grid庫存移轉.ItemsSource = result;
        }

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                canceled = false;

                if (mtlist.Count <= 0)
                {
                    MessageBox.Show("尚未設置庫存物料移轉!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    return;
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    if (!db.ContractGoods.Any(s => s.物料編號.Equals(f.新物料編號)
                                                && s.客戶編號.Equals(f.新客戶編號)
                                                && s.合約明細名稱.Equals(f.新合約明細名稱)
                                                && s.合約編號.Equals(f.新合約編號)))
                    {
                        MessageBox.Show("新物料編號[" + f.新物料編號 + "]已無對應的新合約編號,請更新此表單!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        canceled = true;
                        return;
                    }

                    foreach (MaterialsTransferDetail m in mtlist)
                    {
                        if (db.Materials.Any(s => s.入庫編號.Equals(m.入庫編號) && s.數量 != m.數量))
                        {
                            int 庫存數量 = (int)db.Materials.Where(s => s.入庫編號.Equals(m.入庫編號)).Select(s1 => s1.數量).FirstOrDefault();
                            MessageBox.Show("入庫編號[" + m.入庫編號 + "]數量為[" + m.數量 + "]與庫存數量[" + 庫存數量 + "]不一致, 請更新此表單!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            canceled = true;
                            return;
                        }

                        if (db.Materials.Any(s => s.入庫編號.Equals(m.入庫編號) && !s.位置.Equals(m.位置)))
                        {
                            string 庫存位置 = db.Materials.Where(s => s.入庫編號.Equals(m.入庫編號)).Select(s1 => s1.位置).FirstOrDefault();
                            MessageBox.Show("入庫編號[" + m.入庫編號 + "]位置為[" + m.位置 + "]與庫存位置[" + 庫存位置 + "]不一致, 請更新此表單!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            canceled = true;
                            return;
                        }

                        if (!db.ContractGoods.Any(s => s.物料編號.Equals(f.物料編號)
                                                    && s.客戶編號.Equals(f.舊客戶編號)
                                                    && s.合約明細名稱.Equals(m.舊合約明細名稱)
                                                    && s.合約編號.Equals(m.舊合約編號)))
                        {
                            MessageBox.Show("物料編號[" + f.物料編號 + "]已無對應的舊合約編號[" + m.舊合約編號 + "],請更新此表單!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            canceled = true;
                            return;
                        }
                    }

                    if (db.MaterialsTransfers.Any(s => s.單號.Equals(f.單號)))
                    {
                        MessageBox.Show("此單號已重複!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        canceled = true;
                        return;
                    }

                    foreach (MaterialsTransferDetail m in mtlist)
                    {
                        string 已創建 = HelpFul_Enum.GetDescript(MATERIALS_TRANSFER_STATUS.CREATED);

                        bool existed = db.MaterialsTransferDetailsViews.Any(s1 =>
                            s1.舊合約編號.Equals(m.舊合約編號) &&
                            s1.入庫編號.Equals(m.入庫編號) &&
                            s1.狀態.Equals(已創建));

                        if (existed)
                        {
                            MessageBox.Show("入庫編號=[" + m.入庫編號 + "]此庫存物料移轉已存在,請先刪除舊庫存物料移轉!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            canceled = true;
                            return;
                        }

                        string 物料編號 = db.Materials.Where(s => s.入庫編號.Equals(m.入庫編號)).Select(s => s.物料編號).FirstOrDefault();

                        if (db.ContractGoodsTransfers.Any(s => s.舊合約編號.Equals(m.舊合約編號)
                                                            && s.舊合約明細名稱.Equals(m.舊合約明細名稱)
                                                            && s.物料編號.Equals(物料編號)
                                                            && s.狀態.Equals(已創建)))
                        {
                            MessageBox.Show("入庫編號=[" + m.入庫編號 + "]此庫存物料[" + 物料編號 + "]已設定換約,請先刪除換約作業!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            canceled = true;
                            return;
                        }
                    }

                    f.狀態 = HelpFul_Enum.GetDescript(MATERIALS_TRANSFER_STATUS.CREATED);
                    db.MaterialsTransfers.Add(f);

                    foreach (MaterialsTransferDetail m in mtlist)
                    {
                        db.MaterialsTransferDetails.Add(m);
                    }

                    db.SaveChanges();
                }

                MessageBox.Show("庫存物料移轉設定成功!", "成功!", MessageBoxButton.OK, MessageBoxImage.Information);

                cbo客戶編號.SelectedIndex = -1;
                cbo物料編號.SelectedIndex = -1;

                LoadingInitial();
                _grid物料Rows.Clear();
                grid物料.ItemsSource = null;
                UpdateGrid庫存移轉();


                Window parentWindow = Window.GetWindow(this);
                if (parentWindow != null)
                {
                    parentWindow.DialogResult = true;
                    parentWindow.Close();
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
                var btn = sender as Button;
                if (btn?.DataContext is not MaterialsTransferDetailGridRow row) return;

                var result = MessageBox.Show("確定要刪除此庫存物料移轉?", "警告!", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                if (result != MessageBoxResult.OK) return;

                MaterialsTransferDetail selected = mtlist.FirstOrDefault(s => s.ID == row.ID);
                if (selected != null)
                    mtlist.Remove(selected);

                if (mtlist.Count <= 0)
                {
                    f.新物料編號 = "";
                    f.新物料品名 = "";
                    f.新客戶編號 = "";
                    f.新客戶簡稱 = "";
                    f.新合約編號 = "";
                    f.新合約明細名稱 = "";
                }

                UpdateGrid物料();
                UpdateGrid庫存移轉();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;

            Window parentWindow = Window.GetWindow(this);
            if (parentWindow != null)
            {
                parentWindow.DialogResult = false;
                parentWindow.Close();
            }

            //Window parentWindow = Window.GetWindow(this);
            //if (parentWindow != null)
            //{
            //    parentWindow.Close();
            //}
            //else
            //{
            //    Visibility = Visibility.Collapsed;
            //}
        }

        private void cbo物料編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadingGrid物料();
        }

        private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Loading物料編號();
            grid物料.ItemsSource = null;
            grid庫存移轉.ItemsSource = null;
            _grid物料Rows.Clear();
        }

        private void 檢查退還單號序號()
        {
            if (mysql.Check單號Exists(f.單號, RCMD.MATERIALS_TRANSFER) == false)
            {
                mysql.Rtrn單號序號(單號種類.MATERIALS_TRANSFER_NO, f.單號);
            }
        }

        public class MaterialRowVm
        {
            public bool 選取 { get; set; }
            public string 狀態 { get; set; }
            public string 合約編號 { get; set; }
            public string 合約明細名稱 { get; set; }
            public string 入庫編號 { get; set; }
            public int 數量 { get; set; }
            public string 位置 { get; set; }
            public DateTime? 收貨日期 { get; set; }
            public DateTime? 有效期限 { get; set; }
            public DateTime? 入庫日期 { get; set; }
            public string 租賃棧板 { get; set; }
            public bool 選取唯讀 { get; set; }
        }

        public class MaterialsTransferDetailGridRow
        {
            public int ID { get; set; }
            public string 狀態 { get; set; }
            public string 入庫編號 { get; set; }
            public int? 數量 { get; set; }
            public string 位置 { get; set; }
            public DateTime? 收貨日期 { get; set; }
            public DateTime? 入庫日期 { get; set; }
            public DateTime? 有效期限 { get; set; }
            public string 租賃棧板 { get; set; }
            public string 舊合約編號 { get; set; }
            public string 舊合約明細名稱 { get; set; }
            public DateTime? 物料舊合約結束日 { get; set; }
            public string 新物料編號 { get; set; }
            public string 新物料品名 { get; set; }
            public string 新客戶編號 { get; set; }
            public string 新客戶簡稱 { get; set; }
            public string 新合約編號 { get; set; }
            public string 新合約明細名稱 { get; set; }
            public DateTime? 物料新合約起始日 { get; set; }
        }
    }
}