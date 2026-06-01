using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Text.RegularExpressions;
namespace VisualStudioDocking.UserControls.轉出庫作業
{
    /// <summary>
    /// Interaction logic for W出庫單選擇出庫物料.xaml
    /// </summary>
    public partial class W出庫單選擇出庫物料 : Window
    {

        private string 單號 = "";
        private string 序號 = "";
        private string 客戶編號 = "";
        private string 管制碼 = "";
        private string 物料編號 = "";
        private string 物料品名 = "";
        private DateTime 出庫日期;
        private int 總數量 = -1;

        private readonly SQLDB mysql = new SQLDB();
        private bool canceled = false;

        private ObservableCollection<出庫物料項目> _items = new ObservableCollection<出庫物料項目>();

        public W出庫單選擇出庫物料()
        {
            InitializeComponent();
            Loaded += frm倉儲作業_出庫單選擇出庫物料_Load;
            Closing += frm倉儲作業_出庫單選擇出庫物料_FormClosing;
        }

        public W出庫單選擇出庫物料(
            string 單號, string 序號, string 客戶編號,
            string 管制碼, string 物料編號, string 物料品名,
            int 總數量, DateTime 出庫日期) : this()
        {
            this.單號 = 單號;
            this.序號 = 序號;
            this.客戶編號 = 客戶編號;
            this.管制碼 = 管制碼;
            this.物料編號 = 物料編號;
            this.物料品名 = 物料品名;
            this.總數量 = 總數量;
            this.出庫日期 = 出庫日期;
        }

        private void frm倉儲作業_出庫單選擇出庫物料_Load(object sender, RoutedEventArgs e)
        {
            try
            {
                txt物料品名.Text = 物料品名;
                txt物料編號.Text = 物料編號;
                txt物品總數量.Text = 總數量.ToString();
                txt管制碼.Text = 管制碼;

                DataTable dtTmp = mysql.GetMaterialInfo(物料編號, "", 客戶編號);
                if (dtTmp.Rows.Count <= 0)
                {
                    MessageBox.Show("此物料編號不存在!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                txt單位.Text = dtTmp.Rows[0]["單位"].ToString();

                SetupGrid物料揀選();
                grid出庫物料.ItemsSource = _items;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void SetupGrid物料揀選()
        {
            try
            {
                _items.Clear();

                DataTable dtTmp = mysql.GetMaterials加上欲出庫總量(客戶編號, "", "", 物料編號, "", "", 管制碼, true);
                if (!dtTmp.Columns.Contains("勾選")) dtTmp.Columns.Add("勾選", typeof(bool));
                if (!dtTmp.Columns.Contains("退租棧板")) dtTmp.Columns.Add("退租棧板", typeof(bool));

                DataTable dtPallet = mysql.GetStockOutListPallet(單號, 序號, 物料編號);

                for (int i = 0; i < dtPallet.Rows.Count; i++)
                {
                    string 入庫編號 = dtPallet.Rows[i]["入庫編號"].ToString();
                    string 需求數量 = dtPallet.Rows[i]["數量"].ToString();
                    bool 退租棧板 = dtPallet.Rows[i]["租賃棧板"].ToString().Equals("R");

                    dtTmp.AsEnumerable()
                        .Where(row => row.Field<string>("入庫編號").Equals(入庫編號))
                        .ToList()
                        .ForEach(row =>
                        {
                            row["數量"] = 需求數量;
                            row["退租棧板"] = 退租棧板;
                            row["勾選"] = true;
                        });
                }

                string[] removeCols = { "總重", "成分", "保存天數", "商品周轉率", "原料分類", "貨品分類" };
                foreach (var col in removeCols)
                {
                    if (dtTmp.Columns.Contains(col))
                        dtTmp.Columns.Remove(col);
                }

                foreach (DataRow row in dtTmp.Rows)
                {
                    _items.Add(new 出庫物料項目
                    {
                        勾選 = row["勾選"] != DBNull.Value && Convert.ToBoolean(row["勾選"]),
                        退租棧板 = row["退租棧板"] != DBNull.Value && Convert.ToBoolean(row["退租棧板"]),
                        庫存數量 = SafeInt(row["數量"]),
                        出庫中數量 = SafeInt(row["出庫中數量"]),
                        需求數量 = 0,
                        位置 = SafeString(row["位置"]),
                        入庫編號 = SafeString(row["入庫編號"]),
                        租賃棧板 = SafeString(row["租賃棧板"]),
                        棧板類型 = SafeString(row["棧板類型"]),
                        合約編號 = SafeString(row["合約編號"]),
                        合約明細名稱 = SafeString(row["合約明細名稱"]),
                        入庫日期 = SafeDate(row["入庫日期"]),
                        收貨日期 = SafeDate(row["收貨日期"]),
                        有效期限 = SafeDate(row["有效期限"])
                    });
                }

                foreach (var item in _items.Where(x => x.勾選))
                {
                    if (item.需求數量 == 0)
                        item.需求數量 = item.庫存數量;
                }

                SetupGrid出庫物料Summary();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void SetupGrid出庫物料Summary()
        {
            try
            {
                int 總量 = _items.Sum(x => x.需求數量);
                int 差量 = int.Parse(txt物品總數量.Text) - 總量;
                txtSummary.Text = $"已挑選數量={總量}, 尚差={差量}";
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void grid出庫物料_CurrentCellChanged(object sender, EventArgs e)
        {
            try
            {
                grid出庫物料.CommitEdit(DataGridEditingUnit.Cell, true);
                grid出庫物料.CommitEdit(DataGridEditingUnit.Row, true);


                var item = grid出庫物料.CurrentItem as 出庫物料項目;
                if (item == null) return;

                if (item.勾選)
                {
                    item.需求數量 = item.庫存數量 - item.出庫中數量;
                    item.退租棧板 = item.租賃棧板 == "Y";
                }
                else
                {
                    if (item.需求數量 == item.庫存數量 - item.出庫中數量)
                        item.需求數量 = 0;
                    if (item.租賃棧板 == "Y")
                        item.退租棧板 = false;
                }

                SetupGrid出庫物料Summary();
                grid出庫物料.Items.Refresh();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void grid出庫物料_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            try
            {
                var item = e.Row.Item as 出庫物料項目;
                if (item == null) return;

                if (e.Column.Header?.ToString() == "需求數量")
                {
                    if (e.EditingElement is TextBox tb)
                    {
                        if (!int.TryParse(tb.Text, out int 需求數量))
                            return;

                        if (item.庫存數量 - item.出庫中數量 - 需求數量 < 0)
                        {
                            MessageBox.Show("需求數量需小於(庫存數量-出庫中數量)", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                            e.Cancel = true;
                            return;
                        }

                        if (需求數量 < 0)
                        {
                            MessageBox.Show("需求數量需為正數", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                            e.Cancel = true;
                            return;
                        }

                        item.退租棧板 = (item.庫存數量 - item.出庫中數量 - 需求數量 == 0) && item.租賃棧板 == "Y";
                        item.勾選 = 需求數量 > 0;
                    }
                }

                Dispatcher.BeginInvoke(new Action(() =>
                {
                    SetupGrid出庫物料Summary();
                    //grid出庫物料.Items.Refresh();
                }));
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            string 單位 = txt單位.Text;
            string 管制碼 = txt管制碼.Text;
            string 說明 = txt說明.Text;

            try
            {
                canceled = false;
                if (!btn確認.IsEnabled)
                {
                    canceled = true;
                    return;
                }
                btn確認.IsEnabled = false;

                int 勾選總數量 = 0;

                if (string.IsNullOrEmpty(單位))
                {
                    //MessageBox.Show("此物料尚未設置單位!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    //canceled = true;
                    //btn確認.IsEnabled = true;
                    //return;
                }

                foreach (var item in _items)
                {
                    if (!item.勾選) continue;

                    if (item.需求數量 == 0)
                    {
                        MessageBox.Show($"行{item.入庫編號}需求數量為0", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                        canceled = true;
                        btn確認.IsEnabled = true;
                        return;
                    }
                    勾選總數量 += item.需求數量;
                }

                if (int.Parse(txt物品總數量.Text) != 勾選總數量)
                {
                    MessageBox.Show("勾選總數量不等於物料需求總數量!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    btn確認.IsEnabled = true;
                    return;
                }

                foreach (var item in _items)
                {
                    if (!item.勾選) continue;

                    if (item.需求數量 <= 0)
                    {
                        MessageBox.Show($"入庫編號=[{item.入庫編號}] 需求數量為空或不正確!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                        canceled = true;
                        btn確認.IsEnabled = true;
                        return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    bool legal = db.ContractLists.Where(s => s.合約編號.Equals(item.合約編號)
                        && s.合約起始日 <= 出庫日期
                        && s.合約結束日 >= 出庫日期).Any();

                    if (!legal)
                    {
                        MessageBox.Show($"入庫編號=[{item.入庫編號}] 此物料的合約在出庫日期[{出庫日期}]沒有執行!不可出庫!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                        canceled = true;
                        btn確認.IsEnabled = true;
                        return;
                    }

                    DataTable dtMat = mysql.GetMaterial("", "", "", 物料編號, "", item.入庫編號, item.位置, "", true);
                    if (dtMat.Rows.Count <= 0)
                    {
                        MessageBox.Show($"入庫編號=[{item.入庫編號}] 已無物料!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                        canceled = true;
                        btn確認.IsEnabled = true;
                        return;
                    }

                    DataTable dtStkOutTemp = mysql.GetStockOutListPallet("", "", 物料編號, item.位置, item.入庫編號);

                    int 庫存量 = Convert.ToInt32(dtMat.AsEnumerable().Sum(r => Convert.ToInt32(r["數量"])));
                    int StkOutTmp量 = Convert.ToInt32(dtStkOutTemp.AsEnumerable().Sum(r => Convert.ToInt32(r["數量"])));

                    int 表格庫存量 = item.庫存數量;
                    if (庫存量 != 表格庫存量)
                    {
                        MessageBox.Show($"入庫編號=[{item.入庫編號}] 庫存量不相符, 資料庫庫存量=[{庫存量}], 表格庫存量=[{表格庫存量}]", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                        canceled = true;
                        btn確認.IsEnabled = true;
                        return;
                    }

                    if (庫存量 - StkOutTmp量 - item.需求數量 < 0)
                    {
                        MessageBox.Show($"入庫編號=[{item.入庫編號}] 數量不夠出庫! 總庫存量=[{庫存量}], 預備出庫量=[{StkOutTmp量}], 需求量=[{item.需求數量}]!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                        canceled = true;
                        btn確認.IsEnabled = true;
                        return;
                    }

                    db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    string 已創建 = HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED);

                    if (db.ContractLists.Where(s => s.合約編號.Equals(item.合約編號) &&
                                                    s.合約狀態.Equals(已創建)).Any())
                    {
                        if (db.ContractGoods.Where(s => s.合約編號.Equals(item.合約編號) &&
                                                        s.合約明細名稱.Equals(item.合約明細名稱) &&
                                                        s.物料編號.Equals(物料編號)).Any())
                        {
                            continue;
                        }
                    }

                    MessageBox.Show($"已無正在執行的合約明細名稱! 合約編號=[{item.合約編號}], 合約明細名稱=[{item.合約明細名稱}]!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    btn確認.IsEnabled = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                btn確認.IsEnabled = true;
                LogWriter.ShowErrMsg(ex);
                canceled = true;
                return;
            }

            try
            {
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                mysql.DeleteStockOutListPallet(單號, 序號);
                DataTable dtTmp = mysql.GetStockOutList(單號);
                string 出庫日期字串 = DateTime.Parse(dtTmp.Rows[0]["出庫日期"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");

                int idx = 0;

                foreach (var item in _items)
                {
                    if (!item.勾選) continue;

                    bool 退租棧板 = item.退租棧板;
                    string 出庫編號 = 單號 + "_" + 序號 + "_" + (idx + 1).ToString();
                    string 租賃棧板 = 退租棧板 ? "R" : "";
                    int 板數 = (item.庫存數量 - item.需求數量) == 0 ? 1 : 0;

                    mysql.InsertStockOutListPallet(
                        單號, 序號, (idx + 1).ToString(), 出庫編號, item.入庫編號,
                        物料編號, 物料品名, item.位置, 單位,
                        item.需求數量, 板數, item.棧板類型, 租賃棧板, 客戶編號,
                        item.合約編號, item.合約明細名稱,
                        item.入庫日期?.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                        item.收貨日期?.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                        item.有效期限?.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                        管制碼, 說明,
                        HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED),
                        出庫日期字串);

                    idx++;
                }

                mysql.CommitTransaction();
                btn確認.IsEnabled = true;

                DialogResult = true;
                Close();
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

        private void frm倉儲作業_出庫單選擇出庫物料_FormClosing(object sender, CancelEventArgs e)
        {
            try
            {
                e.Cancel = canceled;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;
            DialogResult = false;
            Close();
        }

        private static string SafeString(object v)
        {
            return v == null || v == DBNull.Value ? "" : v.ToString().Trim();
        }

        private static int SafeInt(object v)
        {
            if (v == null || v == DBNull.Value) return 0;
            return int.TryParse(v.ToString(), out int n) ? n : 0;
        }

        private static DateTime? SafeDate(object v)
        {
            if (v == null || v == DBNull.Value) return null;
            if (DateTime.TryParse(v.ToString(), out DateTime d)) return d;
            return null;
        }

        private void Chk勾選_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is not CheckBox chk) return;
                if (chk.DataContext is not 出庫物料項目 item) return;

                item.需求數量 = item.庫存數量 - item.出庫中數量;
                item.退租棧板 = item.租賃棧板 == "Y";

                SetupGrid出庫物料Summary();
                //grid出庫物料.Items.Refresh();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Chk勾選_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is not CheckBox chk) return;
                if (chk.DataContext is not 出庫物料項目 item) return;

                if (item.需求數量 == item.庫存數量 - item.出庫中數量)
                    item.需求數量 = 0;

                if (item.租賃棧板 == "Y")
                    item.退租棧板 = false;

                SetupGrid出庫物料Summary();
                //grid出庫物料.Items.Refresh();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private static readonly Regex _numberRegex = new Regex("^[0-9]+$");

        private void NumberOnlyTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !_numberRegex.IsMatch(e.Text);
        }

        private void NumberOnlyTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            try
            {
                if (!e.DataObject.GetDataPresent(typeof(string)))
                {
                    e.CancelCommand();
                    return;
                }

                string text = e.DataObject.GetData(typeof(string)) as string ?? "";
                if (!_numberRegex.IsMatch(text))
                    e.CancelCommand();
            }
            catch
            {
                e.CancelCommand();
            }
        }

        private void NumberOnlyTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is not TextBox tb) return;

            if (string.IsNullOrWhiteSpace(tb.Text))
                tb.Text = "0";
        }
    }

    public class 出庫物料項目 : INotifyPropertyChanged
    {
        private bool _勾選;
        private bool _退租棧板;
        private int _庫存數量;
        private int _出庫中數量;
        private int _需求數量;
        private string _位置;
        private string _入庫編號;
        private string _租賃棧板;
        private string _棧板類型;
        private string _合約編號;
        private string _合約明細名稱;
        private DateTime? _入庫日期;
        private DateTime? _收貨日期;
        private DateTime? _有效期限;

        public bool 勾選 { get => _勾選; set { _勾選 = value; OnPropertyChanged(nameof(勾選)); } }
        public bool 退租棧板 { get => _退租棧板; set { _退租棧板 = value; OnPropertyChanged(nameof(退租棧板)); } }
        public int 庫存數量 { get => _庫存數量; set { _庫存數量 = value; OnPropertyChanged(nameof(庫存數量)); } }
        public int 出庫中數量 { get => _出庫中數量; set { _出庫中數量 = value; OnPropertyChanged(nameof(出庫中數量)); } }
        public int 需求數量 { get => _需求數量; set { _需求數量 = value; OnPropertyChanged(nameof(需求數量)); } }
        public string 位置 { get => _位置; set { _位置 = value; OnPropertyChanged(nameof(位置)); } }
        public string 入庫編號 { get => _入庫編號; set { _入庫編號 = value; OnPropertyChanged(nameof(入庫編號)); } }
        public string 租賃棧板 { get => _租賃棧板; set { _租賃棧板 = value; OnPropertyChanged(nameof(租賃棧板)); } }
        public string 棧板類型 { get => _棧板類型; set { _棧板類型 = value; OnPropertyChanged(nameof(棧板類型)); } }
        public string 合約編號 { get => _合約編號; set { _合約編號 = value; OnPropertyChanged(nameof(合約編號)); } }
        public string 合約明細名稱 { get => _合約明細名稱; set { _合約明細名稱 = value; OnPropertyChanged(nameof(合約明細名稱)); } }
        public DateTime? 入庫日期 { get => _入庫日期; set { _入庫日期 = value; OnPropertyChanged(nameof(入庫日期)); } }
        public DateTime? 收貨日期 { get => _收貨日期; set { _收貨日期 = value; OnPropertyChanged(nameof(收貨日期)); } }
        public DateTime? 有效期限 { get => _有效期限; set { _有效期限 = value; OnPropertyChanged(nameof(有效期限)); } }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}