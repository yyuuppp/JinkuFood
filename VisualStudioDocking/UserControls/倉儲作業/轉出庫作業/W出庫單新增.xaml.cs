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

namespace VisualStudioDocking.UserControls.轉出庫作業
{
    /// <summary>
    /// Interaction logic for W出庫單新增.xaml
    /// </summary>
    public partial class W出庫單新增 : Window
    {
       
        private string 單號 = "";
        private int mode = 0; // 0: initial, 1: modify
        private readonly SQLDB mysql = new SQLDB();
        private DataTable dt客戶名 = null;
        private bool canceled = false;

        public W出庫單新增()
        {
            InitializeComponent();
            Loaded += W倉儲作業_出庫單新增_Load;
            Closing += W倉儲作業_出庫單新增_Closing;
            Closed += W倉儲作業_出庫單新增_Closed;
        }

        public W出庫單新增(string 單號) : this()
        {
            this.mode = 1;
            this.單號 = 單號;
        }

        private void W倉儲作業_出庫單新增_Load(object sender, RoutedEventArgs e)
        {
            try
            {
                Loading客戶名();

                dt出庫日期.SelectedDate = DateTime.Today;

                if (mode == 1)
                {
                    txt出庫單編號.Text = 單號;
                    txt出庫單編號.IsEnabled = false;

                    DataTable dtTmp = mysql.GetStockOutList(單號);

                    if (dtTmp.Rows.Count <= 0)
                    {
                        MessageBox.Show("此單號已不存在!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                        Close();
                        return;
                    }

                    string 客戶編號 = dtTmp.Rows[0]["客戶編號"].ToString();
                    cbo客戶編號.SelectedValue = 客戶編號;
                    cbo客戶編號.Text = 客戶編號;
                    cbo客戶編號.IsEnabled = false;

                    if (DateTime.TryParse(dtTmp.Rows[0]["出庫日期"].ToString(), out DateTime 出庫日期))
                    {
                        dt出庫日期.SelectedDate = 出庫日期;
                    }
                }
                else
                {
                    txt出庫單編號.Text = mysql.Get單號序號(單號種類.STKOT);
                    txt出庫單編號.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading客戶名()
        {
            dt客戶名 = mysql.GetCustomerInfo();

            if (dt客戶名 == null || dt客戶名.Rows.Count == 0)
            {
                cbo客戶編號.ItemsSource = null;
                return;
            }

            DataTable dtSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名");
            cbo客戶編號.ItemsSource = dtSource.DefaultView;
            cbo客戶編號.SelectedIndex = -1;
        }

        private void btn確定_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;

            if (string.IsNullOrWhiteSpace(txt出庫單編號.Text))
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

            if (dt出庫日期.SelectedDate == null)
            {
                MessageBox.Show("出庫日期為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                return;
            }

            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                string 客戶編號 = cbo客戶編號.SelectedValue?.ToString();
                if (string.IsNullOrWhiteSpace(客戶編號))
                {
                    客戶編號 = cbo客戶編號.Text.Trim();
                }

                string 客戶名 = db.Customers
                    .Where(s => s.客戶編號.Equals(客戶編號))
                    .Select(s => s.客戶名)
                    .FirstOrDefault();

                DateTime 出庫日期 = dt出庫日期.SelectedDate.Value;

                if (db.BillingLists.Any(s => s.客戶編號.Equals(客戶編號)
                                          && s.結帳日起 <= 出庫日期
                                          && s.結帳日迄 >= 出庫日期))
                {
                    MessageBox.Show("此客戶在此日期已建立結帳單,不可新增出庫單!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    return;
                }

                if (!btn確定.IsEnabled)
                    return;

                btn確定.IsEnabled = false;

                Boolean isSuccess = false; 
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                try
                {
                    if (mode == 1)
                    {
                        mysql.DeleteStockOutList(單號);
                    }

                    mysql.InsertStockOutList(
                        txt出庫單編號.Text,
                        客戶編號,
                        客戶名,
                        MyLogin.LoginUserName,
                        出庫日期.ToString("yyyy-MM-dd HH:mm:ss"),
                        HelpFul_Enum.GetDescript(STOCK_STATUS.CREATED),
                        ""
                    );

                    mysql.UpdateStockOutListPallet出庫日期(
                        txt出庫單編號.Text,
                        出庫日期.ToString("yyyy-MM-dd HH:mm:ss")
                    );

                    mysql.CommitTransaction();
                    btn確定.IsEnabled = true;

                    isSuccess = true; 
                }
                catch (Exception ex)
                {
                    mysql.RollbackTransaction();
                    LogWriter.ShowErrMsg(ex);
                    canceled = true;
                    isSuccess = false; 
                }
                finally
                {
                    mysql.SetTransType(SQLDB.TransactionType.Disabled);
                    mysql.Finalize();
                    mysql.ReleaseLocationTableLockKey();
                    btn確定.IsEnabled = true;

                    if (isSuccess)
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

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;
            DialogResult = false;
            Close();
        }

        private void 檢查退還單號序號()
        {
            if (mysql.Check單號Exists(txt出庫單編號.Text, RCMD.STKOT) == false)
            {
                mysql.Rtrn單號序號(單號種類.STKOT, txt出庫單編號.Text.Trim());
            }
        }

        private void W倉儲作業_出庫單新增_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = canceled;
        }

        private void W倉儲作業_出庫單新增_Closed(object sender, EventArgs e)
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
