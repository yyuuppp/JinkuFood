using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

namespace VisualStudioDocking.UserControls.雜項單管理
{
    /// <summary>
    /// Interaction logic for W雜項單建立.xaml
    /// </summary>
    public partial class W雜項單建立 : Window
    {
      

        private readonly SQLDB mysql = new SQLDB();
        private DataTable dt客戶名 = null;

        private int mode = 0;
        private string 單號 = "";

        private ICollectionView _客戶View;
        private ICollectionView _雜項View;

        public W雜項單建立(int mode, string 單號)
        {
            this.mode = mode;
            this.單號 = 單號;
            InitializeComponent();
            Loaded += frm倉儲作業_雜項單建立_Loaded;
            Closed += frm倉儲作業_雜項單建立_Closed;
        }

        public W雜項單建立()
        {
            InitializeComponent();
            Loaded += frm倉儲作業_雜項單建立_Loaded;
            Closed += frm倉儲作業_雜項單建立_Closed;
        }

        public string 雜項編號 = "";
        public string 雜項名稱 = "";
        public int 數量 = 0;
        public decimal 單價 = 0;
        public decimal 總金額 = 0;
        public string 客戶編號 = "";
        public string 狀態 = "";

        private void frm倉儲作業_雜項單建立_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Loading客戶名();
                Loading雜項單狀態();

                cbo雜項單狀態.IsEnabled = false;

                if (mode == 0)
                {
                    txt雜項單號.Text = mysql.Get單號序號(單號種類.MISCELLANEOUE);
                    txt雜項單號.IsReadOnly = true;

                    cbo雜項單狀態.SelectedItem = HelpFul_Enum.GetDescript(MISCELLANEOUE_STATUS.PROCESSING);
                    dtpicker記帳日.SelectedDate = DateTime.Now;
                }
                else if (mode == 1)
                {
                    txt雜項單號.Text = 單號;
                    txt雜項單號.IsReadOnly = true;

                    DataTable dtTmp = mysql.GetMiscellaneousListOrders(單號);

                    string 雜項編號_ = dtTmp.Rows[0]["雜項編號"].ToString();
                    string 客戶編號_ = dtTmp.Rows[0]["客戶編號"].ToString();
                    string 數量_ = dtTmp.Rows[0]["數量"].ToString();
                    string 記帳日期 = dtTmp.Rows[0]["記帳日期"].ToString();
                    string 狀態_ = dtTmp.Rows[0]["狀態"].ToString();

                    dtpicker記帳日.SelectedDate = DateTime.Parse(記帳日期);

                    cbo客戶編號.SelectedValue = 客戶編號_;
                    Loading雜項編號();
                    cbo雜項編號.SelectedValue = 雜項編號_;
                    cbo雜項單狀態.SelectedItem = 狀態_;
                    txt數量.Text = 數量_;
                }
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

                cbo客戶編號.ItemsSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名").DefaultView;
                cbo客戶編號.SelectedIndex = -1;

                //Hook客戶編號Filter();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Hook客戶編號Filter()
        {
            _客戶View = CollectionViewSource.GetDefaultView(cbo客戶編號.ItemsSource);

            //cbo客戶編號.AddHandler(TextBox.TextChangedEvent, new TextChangedEventHandler((s, e) =>
            //{
            //    if (_客戶View == null) return;

            //    string keyword = cbo客戶編號.Text?.Trim() ?? "";

            //    _客戶View.Filter = obj =>
            //    {
            //        if (string.IsNullOrWhiteSpace(keyword))
            //            return true;

            //        if (obj is DataRowView row)
            //        {
            //            string 客戶編號 = row["客戶編號"]?.ToString() ?? "";
            //            string 客戶名 = row["客戶名"]?.ToString() ?? "";

            //            return 客戶編號.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
            //                || 客戶名.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
            //        }

            //        return true;
            //    };

            //    _客戶View.Refresh();
            //    cbo客戶編號.IsDropDownOpen = true;
            //}));
        }

        public void Loading雜項編號()
        {
            try
            {
                if (cbo客戶編號.SelectedValue == null || string.IsNullOrEmpty(cbo客戶編號.SelectedValue.ToString()))
                {
                    cbo雜項編號.ItemsSource = null;
                    cbo雜項編號.Text = "";
                    return;
                }

                string 客戶編號 = cbo客戶編號.SelectedValue.ToString();

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    DateTime 合約日期 = dtpicker記帳日.SelectedDate ?? DateTime.Today;

                    var 合法雜項合約 = db.MiscellaneousListContracts
                        .Where(s => s.客戶編號.Equals(客戶編號)
                                 && s.合約起始日 <= 合約日期
                                 && s.合約結束日 >= 合約日期)
                        .FirstOrDefault();

                    if (合法雜項合約 == null)
                    {
                        MessageBox.Show("此日期無雜項合約", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                        cbo雜項編號.ItemsSource = null;
                        cbo雜項編號.Text = "";
                        return;
                    }

                    string 合約單號 = 合法雜項合約.合約單號;

                    var 雜項編號資料 = db.MiscellaneousListDetailsContracts
                        .Where(s => s.合約單號.Equals(合約單號))
                        .Select(a => new
                        {
                            a.雜項編號,
                            a.雜項名稱
                        })
                        .ToList();

                    cbo雜項編號.ItemsSource = 雜項編號資料;
                    cbo雜項編號.DisplayMemberPath = "雜項編號";
                    cbo雜項編號.SelectedValuePath = "雜項編號";
                    cbo雜項編號.Text = "";
                    cbo雜項編號.SelectedIndex = -1;

                    //Hook雜項編號Filter();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Hook雜項編號Filter()
        {
            _雜項View = CollectionViewSource.GetDefaultView(cbo雜項編號.ItemsSource);
            if (_雜項View == null) return;

            cbo雜項編號.AddHandler(TextBox.TextChangedEvent, new TextChangedEventHandler((s, e) =>
            {
                if (_雜項View == null) return;

                string keyword = cbo雜項編號.Text?.Trim() ?? "";

                _雜項View.Filter = obj =>
                {
                    if (string.IsNullOrWhiteSpace(keyword))
                        return true;

                    var type = obj.GetType();
                    string 雜項編號_ = type.GetProperty("雜項編號")?.GetValue(obj)?.ToString() ?? "";
                    string 雜項名稱_ = type.GetProperty("雜項名稱")?.GetValue(obj)?.ToString() ?? "";

                    return 雜項編號_.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                        || 雜項名稱_.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
                };

                _雜項View.Refresh();
                cbo雜項編號.IsDropDownOpen = true;
            }));
        }

        private void Loading雜項單狀態()
        {
            try
            {
                cbo雜項單狀態.ItemsSource = new[]
                {
                    HelpFul_Enum.GetDescript(MISCELLANEOUE_STATUS.PROCESSING),
                    HelpFul_Enum.GetDescript(MISCELLANEOUE_STATUS.SOLVED)
                };
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btm確認_Click(object sender, RoutedEventArgs e)
        {
            if (cbo客戶編號.SelectedValue == null || string.IsNullOrEmpty(cbo客戶編號.SelectedValue.ToString()))
            {
                MessageBox.Show("客戶編號為空", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbo雜項編號.SelectedValue == null || string.IsNullOrEmpty(cbo雜項編號.SelectedValue.ToString()) || string.IsNullOrEmpty(cbo雜項編號.Text))
            {
                MessageBox.Show("雜項編號為空", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbo雜項單狀態.SelectedItem == null || string.IsNullOrEmpty(cbo雜項單狀態.SelectedItem.ToString()))
            {
                MessageBox.Show("狀態為空", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txt數量.Text))
            {
                MessageBox.Show("數量為空", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txt數量.Text.Trim(), out 數量))
            {
                MessageBox.Show("數量非數字", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            客戶編號 = cbo客戶編號.SelectedValue.ToString();
            雜項編號 = cbo雜項編號.SelectedValue.ToString();

            string 記帳日期 = (dtpicker記帳日.SelectedDate ?? DateTime.Today).ToString("yyyy-MM-dd 00:00:00");
            DateTime dt記帳日期 = DateTime.Parse(記帳日期);

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                if (!db.MiscellaneousItemNames.Where(s => s.雜項編號.Equals(雜項編號)).Any())
                {
                    MessageBox.Show("此雜項編號已無雜項名稱!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (db.BillingLists.Where(s => s.客戶編號.Equals(客戶編號) && s.結帳日起 <= dt記帳日期 && s.結帳日迄 >= dt記帳日期).Any())
                {
                    MessageBox.Show("此日期已建立結帳單,不可新增雜項單!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                雜項名稱 = db.MiscellaneousItemNames
                    .Where(s => s.雜項編號.Equals(雜項編號))
                    .FirstOrDefault()
                    .雜項名稱;
            }

            狀態 = cbo雜項單狀態.SelectedItem.ToString();

            DataRow[] r = dt客戶名.Select("客戶編號 = '" + 客戶編號 + "'");
            string 客戶名 = r[0]["客戶名"].ToString();

            DataTable dtTmp = mysql.GetMiscellaneousListDetailsContract("", 客戶編號, 雜項編號);

            bool foundContract = false;
            string 合約單號 = "";
            for (int i = 0; i < dtTmp.Rows.Count; i++)
            {
                string _合約單號 = dtTmp.Rows[i]["合約單號"].ToString();
                單價 = Decimal.Parse(dtTmp.Rows[i]["單價"].ToString());

                DataTable dtB = mysql.GetMiscellaneousListContract(_合約單號, "", HelpFul_Enum.GetDescript(MIS_CONTRACT_STATUS.CREATED));

                for (int j = 0; j < dtB.Rows.Count; j++)
                {
                    DateTime _合約起始日 = DateTime.Parse(dtB.Rows[j]["合約起始日"].ToString());
                    DateTime _合約結束日 = DateTime.Parse(dtB.Rows[j]["合約結束日"].ToString());

                    if (dt記帳日期 <= _合約結束日 && dt記帳日期 >= _合約起始日)
                    {
                        合約單號 = _合約單號;
                        foundContract = true;
                        break;
                    }
                }

                if (foundContract)
                    break;
            }

            if (!foundContract)
            {
                MessageBox.Show("此雜項單日期無存在合約!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                mysql.GetLocationTableLockKey();

                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                mysql.DeleteMiscellaneousListOrders(txt雜項單號.Text.Trim());

                總金額 = 單價 * 數量;
                string 雜項單狀態 = cbo雜項單狀態.SelectedItem.ToString();

                mysql.insertMiscellaneousListOrders(
                    txt雜項單號.Text,
                    雜項單狀態,
                    客戶編號,
                    客戶名,
                    合約單號,
                    雜項編號,
                    雜項名稱,
                    數量,
                    單價,
                    總金額,
                    記帳日期);

                mysql.CommitTransaction();

                string msg = mode == 0 ? "新建" : "修改";
                MessageBox.Show(msg + "成功", "通知", MessageBoxButton.OK, MessageBoxImage.Information);

                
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

                this.DialogResult = true;
                this.Close();
            }
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            Loading雜項編號();
        }

        private void dtpicker記帳日_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            Loading雜項編號();
        }

        private void txt數量_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void 檢查退還單號序號()
        {
            if (mysql.Check單號Exists(txt雜項單號.Text, RCMD.MIS_ORDERS) == false)
            {
                mysql.Rtrn單號序號(單號種類.MISCELLANEOUE, txt雜項單號.Text.Trim());
            }
        }

        private void frm倉儲作業_雜項單建立_Closed(object sender, EventArgs e)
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
    }
}