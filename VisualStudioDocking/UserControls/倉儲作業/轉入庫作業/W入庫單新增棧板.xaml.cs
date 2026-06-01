using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Entity.Validation;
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

namespace VisualStudioDocking.UserControls.轉入庫作業
{
    /// <summary>
    /// Interaction logic for W入庫單新增棧板.xaml
    /// </summary>
    public partial class W入庫單新增棧板 : Window
    {

        private string 單號 = "";
        private string 序號 = "";
        private string 客戶編號 = "";
        private string 合約編號 = "";
        private string 物料編號 = "";
        private string 物料品名 = "";
        private int 板數 = -1;
        private int 總數量 = -1;

        private readonly SQLDB mysql = new SQLDB();
        private readonly TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        private bool canceled = false;

        private DataTable dt合約明細名稱 = null;
        private DataTable dt棧板類型 = null;

        private ObservableCollection<PalletLocationItem> _items = new ObservableCollection<PalletLocationItem>();

        public W入庫單新增棧板()
        {
            InitializeComponent();
            Loaded += frm倉儲作業_入庫單新增棧板_Load;
            Closing += frm倉儲作業_入庫單新增棧板_Closing;
        }

        public W入庫單新增棧板(
            string 單號,
            string 序號,
            string 客戶編號,
            string 合約編號,
            string 物料編號,
            string 物料品名,
            int 板數,
            int 總數量) : this()
        {
            this.單號 = 單號;
            this.序號 = 序號;
            this.客戶編號 = 客戶編號;
            this.合約編號 = 合約編號;
            this.物料編號 = 物料編號;
            this.物料品名 = 物料品名;
            this.板數 = 板數;
            this.總數量 = 總數量;
        }

        private void Loading合約明細名稱()
        {
            try
            {
                dt合約明細名稱 = mysql.GetContractGoods(
                    HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED),
                    客戶編號, 合約編號, "", "", 物料編號, "");

                dt合約明細名稱 = dt合約明細名稱.DefaultView.ToTable(true, "合約明細名稱");

                cbo合約明細名稱.ItemsSource = dt合約明細名稱.DefaultView;
                cbo合約明細名稱.SelectedValuePath = "合約明細名稱";
                cbo合約明細名稱.DisplayMemberPath = "合約明細名稱";

                if (dt合約明細名稱.Rows.Count == 1)
                    cbo合約明細名稱.SelectedIndex = 0;
                else
                    cbo合約明細名稱.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading棧板()
        {
            try
            {
                dt棧板類型 = mysql.GetPalletQuantity(客戶編號, 物料編號);

                cbo棧板類型.ItemsSource = dt棧板類型.DefaultView.ToTable(true, "棧板類型").DefaultView;
                cbo棧板類型.SelectedValuePath = "棧板類型";
                cbo棧板類型.DisplayMemberPath = "棧板類型";
                cbo棧板類型.SelectedIndex = -1;

                txt預設數量.Text = "";

                if (dt棧板類型.Rows.Count <= 0)
                {
                    MessageBox.Show("此物料尚未設定棧板類型!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);

                    if (!string.IsNullOrEmpty(txt物品總數量.Text) && !string.IsNullOrEmpty(txt板數.Text))
                    {
                        txt預設數量.Text = (int.Parse(txt物品總數量.Text) / int.Parse(txt板數.Text)).ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void frm倉儲作業_入庫單新增棧板_Load(object sender, RoutedEventArgs e)
        {
            try
            {
                dt有效日.SelectedDate = DateTime.Now.Date;
                dt製造日期.SelectedDate = DateTime.Now.Date;

                txt板數.Text = 板數.ToString();
                txt物料品名.Text = 物料品名;
                txt物料編號.Text = 物料編號;
                txt物品總數量.Text = 總數量.ToString();

                Loading合約明細名稱();
                Loading棧板();

                DataTable dtTmp = mysql.GetMaterialInfo(物料編號, "", 客戶編號);
                if (dtTmp.Rows.Count <= 0)
                {
                    MessageBox.Show("此物料編號不存在!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                txt單位.Text = dtTmp.Rows[0]["單位"].ToString();
                txt到期通知.Text = dtTmp.Rows[0]["到期通知"].ToString();

                grid多儲位.ItemsSource = _items;
                LoadingPalletInfo();
                SetupGrid多儲位Summary();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void LoadingPalletInfo()
        {
            try
            {
                DataTable dtTmp = mysql.GetStockInListPallet(單號, 序號);
                if (dtTmp.Rows.Count <= 0) return;

                cbo棧板類型.Text = dtTmp.Rows[0]["棧板類型"].ToString();
                cbo合約明細名稱.Text = dtTmp.Rows[0]["合約明細名稱"].ToString();

                dt有效日.SelectedDate = DateTime.Parse(dtTmp.Rows[0]["有效期限"].ToString());
                dt製造日期.SelectedDate = DateTime.Parse(dtTmp.Rows[0]["製造日期"].ToString());
                txt說明.Text = dtTmp.Rows[0]["說明"].ToString();

                _items.Clear();

                for (int i = 0; i < dtTmp.Rows.Count; i++)
                {
                    _items.Add(new PalletLocationItem
                    {
                        編號 = i + 1,
                        數量 = Convert.ToInt32(dtTmp.Rows[i]["數量"]),
                        位置 = dtTmp.Rows[i]["位置"].ToString(),
                        管制碼 = dtTmp.Rows[i]["管制碼"].ToString(),
                        租棧板 = dtTmp.Rows[i]["租賃棧板"].ToString(),
                        有效期限 = DateTime.Parse(dtTmp.Rows[i]["有效期限"].ToString()).ToString("yyyy/MM/dd"),
                        製造日期 = DateTime.Parse(dtTmp.Rows[i]["製造日期"].ToString()).ToString("yyyy/MM/dd"),
                        說明 = dtTmp.Rows[i]["說明"].ToString()
                    });
                }

                SetupGrid多儲位Summary();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void SetupGrid多儲位Summary()
        {
            try
            {
                int 總量 = _items.Sum(x => x.數量);
                int 差量 = int.Parse(txt物品總數量.Text) - 總量;
                txtSummary.Text = $"總數量={總量}, 尚差={差量}";
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void cbo棧板類型_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (cbo棧板類型.SelectedValue == null) return;

                DataTable dtTmp = mysql.GetPalletQuantity(客戶編號, 物料編號, cbo棧板類型.SelectedValue.ToString());
                string 商品數量 = dtTmp.Rows[0]["商品數量"].ToString();
                txt預設數量.Text = 商品數量;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn選擇多儲位_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txt板數.Text))
                {
                    MessageBox.Show("尚未輸入板數!板數為空", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(txt預設數量.Text))
                    txt預設數量.Text = "0";

                // 這裡先沿用你原本的選擇視窗
                W入庫單選擇多儲位 f = null;

                if (_items.Count > 0)
                {
                    Dictionary<string, string> dt位置 = new Dictionary<string, string>();

                    foreach (var item in _items)
                    {
                        dt位置.Add(item.位置,
                            item.數量 + "|" +
                            item.管制碼.Trim() + " " + "|" +
                            item.租棧板 + "|" +
                            item.有效期限 + "|" +
                            item.製造日期 + "|" +
                            item.說明);
                    }

                    f = new W入庫單選擇多儲位(
                        dt位置,
                        dt有效日.SelectedDate ?? DateTime.Now,
                        dt製造日期.SelectedDate ?? DateTime.Now,
                        txt說明.Text);
                }
                else
                {
                    f = new W入庫單選擇多儲位(
                        int.Parse(txt板數.Text),
                        int.Parse(txt預設數量.Text),
                        dt有效日.SelectedDate ?? DateTime.Now,
                        dt製造日期.SelectedDate ?? DateTime.Now,
                        txt說明.Text);
                }

                bool? dr = f.ShowDialog();

                if (dr == true)
                {
                    _items.Clear();

                    int 編號 = 0;
                    foreach (KeyValuePair<string, string> item in f.dt位置)
                    {
                        編號 += 1;
                        string[] splits = item.Value.Split('|');
                        string 租棧板 = splits[1].Equals("Y") ? "Y" : "N";
                        string 有效期限 = splits[2];
                        string 製造日期 = splits[3];
                        string 說明 = splits[4];
                        string 管制碼 = splits[5];

                        _items.Add(new PalletLocationItem
                        {
                            編號 = 編號,
                            數量 = int.Parse(splits[0]),
                            位置 = item.Key,
                            管制碼 = 管制碼,
                            租棧板 = 租棧板,
                            有效期限 = 有效期限,
                            製造日期 = 製造日期,
                            說明 = 說明
                        });
                    }

                    SetupGrid多儲位Summary();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;

            if (!btn確認.IsEnabled)
            {
                canceled = true;
                return;
            }

            btn確認.IsEnabled = false;

            int 總數量加總 = 0;
            string 單位 = txt單位.Text;

            //if (string.IsNullOrEmpty(單位))
            //{
            //    MessageBox.Show("此物料尚未設置單位!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
            //    canceled = true;
            //    btn確認.IsEnabled = true;
            //    return;
            //}

            if (_items.Count <= 0)
            {
                MessageBox.Show("尚未選擇儲位!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                btn確認.IsEnabled = true;
                return;
            }

            foreach (var item in _items)
            {
                總數量加總 += item.數量;
            }

            if (!int.TryParse(txt物品總數量.Text, out int 物品總數量))
            {
                MessageBox.Show("物品總數量非數字", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                btn確認.IsEnabled = true;
                return;
            }

            if (物品總數量 != 總數量加總)
            {
                MessageBox.Show("總數量不相等!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                btn確認.IsEnabled = true;
                return;
            }

            if (string.IsNullOrEmpty(cbo合約明細名稱.Text) || cbo合約明細名稱.SelectedValue == null)
            {
                MessageBox.Show("合約明細名稱為空或不正確!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                btn確認.IsEnabled = true;
                return;
            }

            if (string.IsNullOrEmpty(txt到期通知.Text))
            {
                MessageBox.Show("尚未填寫到期通知!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                btn確認.IsEnabled = true;
                return;
            }

            string 合約明細名稱 = cbo合約明細名稱.SelectedValue.ToString();
            string 棧板類型 = cbo棧板類型.Text;
            string 到期通知 = txt到期通知.Text;

            foreach (var item in _items)
            {
                if (string.IsNullOrEmpty(item.位置))
                {
                    MessageBox.Show($"第{item.編號}項,預定入庫位置為空", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    btn確認.IsEnabled = true;
                    return;
                }

                if (!mysql.CheckLocExist(item.位置))
                {
                    MessageBox.Show($"第{item.編號}項,預定入庫位置不存在", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    btn確認.IsEnabled = true;
                    return;
                }

                DataTable dtTmped = mysql.GetMaterial("", "", "", "", "", "", item.位置, "", true);
                if (dtTmped.Rows.Count > 0)
                {
                    MessageBox.Show($"第{item.編號}項,預定入庫位置已有物料!不可使用此儲位!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    btn確認.IsEnabled = true;
                    return;
                }

                if (item.數量 <= 0)
                {
                    MessageBox.Show($"第{item.編號}項,數量須為正整數!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    btn確認.IsEnabled = true;
                    return;
                }

                if (item.租棧板 != "Y" && item.租棧板 != "N")
                {
                    MessageBox.Show($"第{item.編號}項,租棧板需為Y或N", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    btn確認.IsEnabled = true;
                    return;
                }
            }

            try
            {
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                DataTable dtTmp = mysql.GetStockInList(單號, "", "");
                string 入庫日期 = DateTime.Parse(dtTmp.Rows[0]["入庫日期"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");

                int i序號 = int.Parse(序號);
                var existed = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.序號 == i序號);

                foreach (StockInListPallet item in existed)
                {
                    var loc = db.Locs.Where(s => s.位置.Equals(item.位置)).FirstOrDefault();
                    if (loc != null)
                        loc.狀態 = HelpFul_Enum.GetDescript(LOC_STATUS.無);
                }

                mysql.DeleteStockInListPallet(單號, 序號);

                for (int i = 0; i < _items.Count; i++)
                {
                    var item = _items[i];
                    string 入庫編號 = 單號 + "_" + 序號 + "_" + (i + 1).ToString();

                    mysql.InsertStockInListPallet(
                        單號,
                        序號,
                        (i + 1).ToString(),
                        入庫編號,
                        物料編號,
                        物料品名,
                        item.位置,
                        單位,
                        item.數量,
                        棧板類型,
                        item.租棧板,
                        客戶編號,
                        合約編號,
                        合約明細名稱,
                        item.有效期限,
                        item.製造日期,
                        item.管制碼,
                        item.說明,
                        HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED),
                        入庫日期,
                        到期通知);

                    var loc = db.Locs.Where(s => s.位置.Equals(item.位置)).FirstOrDefault();
                    if (loc != null)
                        loc.狀態 = HelpFul_Enum.GetDescript(LOC_STATUS.入庫中);
                }

                db.SaveChanges();
                mysql.CommitTransaction();
                btn確認.IsEnabled = true;

                DialogResult = true;
                Close();
            }
            catch (DbEntityValidationException e1)
            {
                foreach (var errors in e1.EntityValidationErrors)
                {
                    foreach (var validationError in errors.ValidationErrors)
                    {
                        MessageBox.Show(validationError.ErrorMessage, "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                mysql.RollbackTransaction();
                LogWriter.ShowErrMsg(ex);
                canceled = true;
            }
            finally
            {
                mysql.SetTransType(SQLDB.TransactionType.Disabled);
                mysql.Finalize();
                mysql.ReleaseLocationTableLockKey();
                btn確認.IsEnabled = true;
            }
        }

        private void frm倉儲作業_入庫單新增棧板_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = canceled;
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;
            DialogResult = false;
            Close();
        }

        private void txt數字_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char ch in e.Text)
            {
                if (!char.IsDigit(ch))
                {
                    e.Handled = true;
                    return;
                }
            }
        }
    }

    public class PalletLocationItem
    {
        public int 編號 { get; set; }
        public int 數量 { get; set; }
        public string 位置 { get; set; }
        public string 管制碼 { get; set; }
        public string 租棧板 { get; set; }
        public string 有效期限 { get; set; }
        public string 製造日期 { get; set; }
        public string 說明 { get; set; }
    }
}