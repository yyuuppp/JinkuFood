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
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls.轉入庫作業
{
    /// <summary>
    /// Interaction logic for Win轉_倉儲作業_入庫單新增.xaml
    /// </summary>
    public partial class W入庫單新增表頭 : Window
    {

        private string 單號 = "";
        private int mode = 0; // 0: initial 1: modify
        private readonly SQLDB mysql = new SQLDB();
        private DataTable dt客戶名 = null;
        private bool canceled = false;

        public W入庫單新增表頭()
        {
            InitializeComponent();
            Loaded += frm倉儲作業_入庫單新增表頭_Load;
            Closing += frm倉儲作業_入庫單新增表頭_Closing;
            Closed += frm倉儲作業_入庫單新增表頭_Closed;
        }

        public W入庫單新增表頭(string 單號) : this()
        {
            this.mode = 1;
            this.單號 = 單號;
        }

        private void Loading客戶名()
        {
            dt客戶名 = mysql.GetCustomerInfo();

            if (dt客戶名 == null || dt客戶名.Rows.Count == 0)
            {
                cbo客戶編號.ItemsSource = null;
                return;
            }

            if (!dt客戶名.Columns.Contains("Combined"))
                dt客戶名.Columns.Add("Combined", typeof(string), "客戶編號+'-'+客戶名");

            cbo客戶編號.ItemsSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名").DefaultView;
            cbo客戶編號.SelectedIndex = -1;
        }

        private void Loading合約編號()
        {
            string 客戶編號 = cbo客戶編號.SelectedValue?.ToString();
            if (string.IsNullOrWhiteSpace(客戶編號))
                客戶編號 = cbo客戶編號.Text?.Trim();

            if (string.IsNullOrWhiteSpace(客戶編號))
            {
                cbo合約編號.ItemsSource = null;
                return;
            }

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            string 已創建 = HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED);

            var result = db.ContractLists
                .Where(s => s.客戶編號.Equals(客戶編號)
                         && s.合約狀態.Equals(已創建)
                         && s.合約結束日 >= DateTime.Now
                         && s.合約起始日 <= DateTime.Now)
                .Select(s => new { s.合約編號 })
                .ToList();

            cbo合約編號.ItemsSource = result;
            cbo合約編號.SelectedIndex = -1;
        }

        private void frm倉儲作業_入庫單新增表頭_Load(object sender, RoutedEventArgs e)
        {
            try
            {
                Loading客戶名();
                Loading合約編號();

                dt收貨日期.SelectedDate = DateTime.Today;
                dt入庫日期.SelectedDate = DateTime.Today;

                if (mode == 1)
                {
                    txt入庫單編號.Text = 單號;
                    txt入庫單編號.IsEnabled = false;

                    DataTable dtTmp = mysql.GetStockInList(單號);
                    if (dtTmp.Rows.Count <= 0)
                    {
                        MessageBox.Show("此單號已不存在!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                        Close();
                        return;
                    }

                    string 客戶編號 = dtTmp.Rows[0]["客戶編號"].ToString();
                    string 合約編號 = dtTmp.Rows[0]["合約編號"].ToString();

                    cbo客戶編號.Text = 客戶編號;
                    cbo客戶編號.SelectedValue = 客戶編號;
                    Loading合約編號();
                    cbo合約編號.Text = 合約編號;

                    cbo客戶編號.IsEnabled = false;
                    cbo合約編號.IsEnabled = false;

                    if (DateTime.TryParse(dtTmp.Rows[0]["入庫日期"].ToString(), out DateTime 入庫日期))
                        dt入庫日期.SelectedDate = 入庫日期;

                    if (DateTime.TryParse(dtTmp.Rows[0]["收貨日期"].ToString(), out DateTime 收貨日期))
                        dt收貨日期.SelectedDate = 收貨日期;
                }
                else
                {
                    txt入庫單編號.Text = mysql.Get單號序號(單號種類.STKIN);
                    txt入庫單編號.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn確定_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;

            if (string.IsNullOrWhiteSpace(txt入庫單編號.Text))
            {
                MessageBox.Show("入庫單編號為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(cbo客戶編號.Text))
            {
                MessageBox.Show("客戶編號為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(cbo合約編號.Text))
            {
                MessageBox.Show("合約編號為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                return;
            }

            if (dt收貨日期.SelectedDate == null || dt入庫日期.SelectedDate == null)
            {
                MessageBox.Show("日期不可為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                return;
            }

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            string 客戶編號 = cbo客戶編號.SelectedValue?.ToString();
            if (string.IsNullOrWhiteSpace(客戶編號))
                客戶編號 = cbo客戶編號.Text.Trim();

            string 客戶名 = db.Customers
                .Where(s => s.客戶編號.Equals(客戶編號))
                .Select(s => s.客戶名)
                .FirstOrDefault();

            string 合約編號 = cbo合約編號.SelectedValue?.ToString();
            if (string.IsNullOrWhiteSpace(合約編號))
                合約編號 = cbo合約編號.Text.Trim();

            string 已創建 = HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED);
            DateTime 入庫日期 = dt入庫日期.SelectedDate.Value.Date;
            DateTime 收貨日期 = dt收貨日期.SelectedDate.Value.Date;

            if (db.BillingLists.Any(s => s.客戶編號.Equals(客戶編號)
                                      && s.結帳日起 <= 入庫日期
                                      && s.結帳日迄 >= 入庫日期))
            {
                MessageBox.Show("此客戶在此日期已建立結帳單,不可新增入庫單!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                return;
            }

            if (!db.ContractLists.Any(s => s.合約編號.Equals(合約編號)
                                        && s.合約結束日 >= 入庫日期
                                        && s.合約起始日 <= 入庫日期
                                        && s.合約狀態.Equals(已創建)))
            {
                MessageBox.Show("該入庫日期無此合約編號!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                return;
            }

            if (!btn確定.IsEnabled)
                return;

            btn確定.IsEnabled = false;

            Boolean result = false; 
            try
            {
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                try
                {
                    if (mode == 1)
                    {
                        mysql.DeleteStockInList(單號);
                    }

                    mysql.InsertStockInList(
                        txt入庫單編號.Text,
                        客戶編號,
                        客戶名,
                        cbo合約編號.Text,
                        MyLogin.LoginUserName,
                        收貨日期.ToString("yyyy-MM-dd HH:mm:ss"),
                        入庫日期.ToString("yyyy-MM-dd HH:mm:ss"),
                        HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL),
                        "");

                    mysql.UpdateStockInListPallet入庫日期(
                        txt入庫單編號.Text,
                        入庫日期.ToString("yyyy-MM-dd HH:mm:ss"));

                    mysql.CommitTransaction();
                    btn確定.IsEnabled = true;

                    result = true; 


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
                    btn確定.IsEnabled = true;

                    if (result == true)
                    {
                        DialogResult = true;
                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                canceled = true;
            }
        }

        private void 檢查退還單號序號()
        {
            if (mysql.Check單號Exists(txt入庫單編號.Text, RCMD.STKIN) == false)
            {
                mysql.Rtrn單號序號(單號種類.STKIN, txt入庫單編號.Text.Trim());
            }
        }

        private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            Loading合約編號();
        }

        private void frm倉儲作業_入庫單新增表頭_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = canceled;
        }

        private void frm倉儲作業_入庫單新增表頭_Closed(object sender, EventArgs e)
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

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;
            DialogResult = false;
            Close();
        }
    }
}