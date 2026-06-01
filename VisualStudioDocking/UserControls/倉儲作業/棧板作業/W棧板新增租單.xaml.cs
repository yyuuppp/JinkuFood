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

namespace VisualStudioDocking.UserControls.棧板作業
{
    /// <summary>
    /// Interaction logic for W棧板新增租單.xaml
    /// </summary>
    public partial class W棧板新增租單 : Window
    {


        private readonly SQLDB mysql = new SQLDB();
        private int mode = 0;
        private string 棧板編號 = "";

        private DataTable dt客戶名 = null;
        private ICollectionView _客戶View;

        public W棧板新增租單()
        {
            InitializeComponent();
            Loaded += frm倉儲作業_棧板新增租單_Loaded;
            Closed += frm倉儲作業_棧板新增租單_Closed;
        }

        public W棧板新增租單(string 棧板編號, int mode)
        {
            this.棧板編號 = 棧板編號;
            this.mode = 1;
            InitializeComponent();
            Loaded += frm倉儲作業_棧板新增租單_Loaded;
            Closed += frm倉儲作業_棧板新增租單_Closed;
        }

        private void frm倉儲作業_棧板新增租單_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                txt單號.IsReadOnly = true;
                txt單號.Text = mysql.Get單號序號(單號種類.PALLET_RENT_ORDER_NO);
                dt日期.SelectedDate = DateTime.Now;

                Loading客戶名();
                Loading租還棧板();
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

        private void Loading租還棧板()
        {
            try
            {
                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Values", typeof(string));
                dataTable.Rows.Add("租賃棧板");
                dataTable.Rows.Add("退還棧板");

                cbo租還.ItemsSource = dataTable.DefaultView;
                cbo租還.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn確定_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string 單號 = txt單號.Text.Trim();
                string 客戶編號 = cbo客戶編號.SelectedValue?.ToString() ?? "";
                DateTime 租賃日期 = dt日期.SelectedDate ?? DateTime.Now;
                string 日期 = 租賃日期.ToString("yyyy-MM-dd HH:mm:ss");
                string 租還 = cbo租還.SelectedValue?.ToString() ?? cbo租還.Text;
                string 備註 = txt備註.Text ?? "";

                int 數量 = -1;

                if (string.IsNullOrEmpty(客戶編號))
                {
                    MessageBox.Show("客戶編號為空", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(租還))
                {
                    MessageBox.Show("租還為空", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(txt數量.Text, out 數量) || 數量 <= 0)
                {
                    MessageBox.Show("數量須為正整數", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DataTable dtTmp = mysql.GetPalletRentContract(
                    客戶編號,
                    HelpFul_Enum.GetDescript(PALLET_CONTRACT_STATUS.CREATED),
                    日期);

                if (dtTmp.Rows.Count <= 0)
                {
                    MessageBox.Show("此客戶此日期無棧板合約!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    if (db.BillingLists.Where(s =>
                            s.客戶編號.Equals(客戶編號) &&
                            s.結帳日起 <= 租賃日期 &&
                            s.結帳日迄 >= 租賃日期).Any())
                    {
                        MessageBox.Show("此日期已建立結帳單,不可新增棧板租單", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (!System.Reflection.Assembly.GetExecutingAssembly().GetName().Name.Contains("Taijinn"))
                    {
                        DateTime d1 = DateTime.Parse(租賃日期.AddDays(-1).ToString("yyyy-MM-dd 00:00:00"));
                        DateTime d2 = DateTime.Parse(租賃日期.AddDays(-1).ToString("yyyy-MM-dd 23:59:59"));

                        int 前日結存總租賃板數 = 0;

                        if (db.PalletRentalOutStatistics.Where(s =>
                                s.客戶編號.Equals(客戶編號) &&
                                s.記帳日 >= d1 &&
                                s.記帳日 <= d2).Any())
                        {
                            前日結存總租賃板數 = (int)db.PalletRentalOutStatistics
                                .Where(s => s.客戶編號.Equals(客戶編號) && s.記帳日 >= d1 && s.記帳日 <= d2)
                                .Sum(s => s.結存總租賃板數);
                        }

                        DateTime dt1 = DateTime.Parse(租賃日期.ToString("yyyy-MM-dd 00:00:00"));
                        DateTime dt2 = DateTime.Parse(租賃日期.ToString("yyyy-MM-dd 23:59:59"));
                        int 當日外租板數 = 0;
                        int 當日退還板數 = 0;

                        if (db.PalletRentalOutLogs.Where(s =>
                                s.客戶編號.Equals(客戶編號) &&
                                s.記錄時間 >= dt1 &&
                                s.記錄時間 <= dt2).Any())
                        {
                            當日外租板數 = (int)db.PalletRentalOutLogs
                                .Where(s => s.客戶編號.Equals(客戶編號) && s.記錄時間 >= dt1 && s.記錄時間 <= dt2)
                                .Sum(s => s.租賃板數);

                            當日退還板數 = (int)db.PalletRentalOutLogs
                                .Where(s => s.客戶編號.Equals(客戶編號) && s.記錄時間 >= dt1 && s.記錄時間 <= dt2)
                                .Sum(s => s.退還板數);
                        }

                        if (租還.Equals("租賃棧板"))
                            當日外租板數 += 數量;
                        else if (租還.Equals("退還棧板"))
                            當日退還板數 += 數量;

                        int 結存外租板數 = 前日結存總租賃板數 + 當日外租板數 - 當日退還板數;
                        if (結存外租板數 < 0)
                        {
                            MessageBox.Show(
                                d1.ToString("yyyy-MM-dd") + "-結存總租賃板數=[" + 前日結存總租賃板數 + "],"
                                + dt1.ToString("yyyy-MM-dd") + "-當日外租板數[" + 當日外租板數 + "],當日退還板數=[" + 當日退還板數 + "],結存總租賃板數=[" + 結存外租板數 + "]<0  Error!",
                                "錯誤!",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }
                    }
                }

                string 板租單價 = dtTmp.Rows[0]["板租單價"].ToString();

                if (租還.Equals("租賃棧板"))
                {
                    mysql.InsertPalletRentalOutLog(
                        單號,
                        HelpFul_Enum.GetDescript(PALLET_ORDER_STATUS.CREATED),
                        客戶編號,
                        數量.ToString(),
                        "0",
                        日期,
                        板租單價,
                        備註);
                }
                else if (租還.Equals("退還棧板"))
                {
                    mysql.InsertPalletRentalOutLog(
                        單號,
                        HelpFul_Enum.GetDescript(PALLET_ORDER_STATUS.CREATED),
                        客戶編號,
                        "0",
                        數量.ToString(),
                        日期,
                        板租單價,
                        備註);
                }

                MessageBox.Show("紀錄租賃棧板成功!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void txt數量_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void 檢查退還單號序號()
        {
            if (mysql.Check單號Exists(txt單號.Text, RCMD.PALLET_RENTAL) == false)
            {
                mysql.Rtrn單號序號(單號種類.PALLET_RENT_ORDER_NO, txt單號.Text.Trim());
            }
        }

        private void frm倉儲作業_棧板新增租單_Closed(object sender, EventArgs e)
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
