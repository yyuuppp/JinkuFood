using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls.棧板作業
{
    /// <summary>
    /// Interaction logic for U棧板租單管理.xaml
    /// </summary>
    public partial class U棧板租單管理 : UserControl
    {
        public U棧板租單管理()
        {
            InitializeComponent();
        }


        private readonly SQLDB mysql = new SQLDB();
        private readonly FORM_TYPE a;

        private DataTable dt客戶名 = null;
        private ICollectionView _客戶View;

        public U棧板租單管理(PaneViewModel b)
        {
            InitializeComponent();
            if (b.Header.Contains("歷史"))
            {
                lblTitle.Content = "棧板租單歷史";
                a = FORM_TYPE.HISTORY;
            }
            else
            {
                lblTitle.Content = "棧板租單管理";
                a = FORM_TYPE.MANAGE;
            }
            
            
            Loaded += frm倉儲作業_棧板租單管理_Loaded;
        }

        private void frm倉儲作業_棧板租單管理_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Loading客戶名();
                UpdateGrid棧板外租();

                if (a == FORM_TYPE.HISTORY)
                {
                    btn刪除外租單.Visibility = Visibility.Collapsed;
                    btn建立租單.Visibility = Visibility.Collapsed;
                     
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

            cbo客戶編號.AddHandler(TextBox.TextChangedEvent,
                new TextChangedEventHandler((s, e) =>
                {
                    if (_客戶View == null) return;

                    string keyword = cbo客戶編號.Text?.Trim() ?? "";

                    _客戶View.Filter = obj =>
                    {
                        if (string.IsNullOrWhiteSpace(keyword))
                            return true;

                        if (obj is DataRowView row)
                        {
                            string 客戶編號 = row["客戶編號"]?.ToString() ?? "";
                            string 客戶名 = row["客戶名"]?.ToString() ?? "";

                            return 客戶編號.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                                || 客戶名.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
                        }

                        return true;
                    };

                    _客戶View.Refresh();
                    cbo客戶編號.IsDropDownOpen = true;
                }));
        }

        private string GetSelected客戶編號()
        {
            if (cbo客戶編號.SelectedValue != null)
                return cbo客戶編號.SelectedValue.ToString();

            if (!string.IsNullOrWhiteSpace(cbo客戶編號.Text))
                return cbo客戶編號.Text.Trim();

            return "";
        }

        private DataRowView GetCurrentRow()
        {
            return grid棧板外租.SelectedItem as DataRowView;
        }

        private void UpdateGrid棧板外租()
        {
            try
            {
                string 客戶編號 = GetSelected客戶編號();
                DataTable dtTmp;

                if (a == FORM_TYPE.MANAGE)
                    dtTmp = mysql.getPalletRentalOutLog(PALLET_ORDER_STATUS.CREATED, 客戶編號);
                else
                    dtTmp = mysql.getPalletRentalOutLogExcept狀態(PALLET_ORDER_STATUS.CREATED, 客戶編號);

                grid棧板外租.ItemsSource = dtTmp.DefaultView;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn建立外租單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                W棧板新增租單 f = new W棧板新增租單();
                bool? dr = f.ShowDialog();

                if (dr == true)
                {
                    UpdateGrid棧板外租();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn刪除外租單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var row = GetCurrentRow();
                if (row == null)
                {
                    MessageBox.Show("尚未選擇租單!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string 單號 = row["單號"]?.ToString() ?? "";
                string 客戶編號 = row["客戶編號"]?.ToString() ?? "";

                MessageBoxResult result = MessageBox.Show(
                    "確定要刪除此租單?",
                    "警告!",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.OK)
                    return;

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    PalletRentalOutLog log = db.PalletRentalOutLogs
                        .Where(s => s.單號.Equals(單號))
                        .FirstOrDefault();

                    if (log == null)
                    {
                        MessageBox.Show("此單已不存在!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    DateTime 租賃日期 = log.記錄時間;
                    if (db.BillingLists.Where(s =>
                            s.客戶編號.Equals(客戶編號) &&
                            s.結帳日起 <= 租賃日期 &&
                            s.結帳日迄 >= 租賃日期).Any())
                    {
                        MessageBox.Show("此日期已建立結帳單,不可刪除棧板租單", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                mysql.DeletePalletRentalOutLog(單號);
                UpdateGrid棧板外租();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn重新整理_Click(object sender, RoutedEventArgs e)
        {
            UpdateGrid棧板外租();
        }

        private void btn過濾_Click(object sender, RoutedEventArgs e)
        {
            UpdateGrid棧板外租();
        }

        private void grid棧板外租_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "板租單價")
            {
                e.Cancel = true;
                return;
            }

            e.Column.Width = new DataGridLength(1, DataGridLengthUnitType.Star);

            if (e.PropertyName == "單號")
            {
                e.Column.HeaderStyle = new Style(typeof(DataGridColumnHeader));
            }
        }
    }
}
