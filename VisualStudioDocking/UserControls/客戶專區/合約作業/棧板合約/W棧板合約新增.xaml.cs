using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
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

namespace VisualStudioDocking.UserControls.客戶端作業
{
    /// <summary>
    /// Interaction logic for W棧板合約新增.xaml
    /// </summary>
    public partial class W棧板合約新增 : Window
    {

        string 合約單號 = "";
        int mode = 0; // 0:新增 1:修改

        DataTable dt客戶名;
        SQLDB mysql = new SQLDB();
        bool canceled = false;

        public W棧板合約新增(string 合約單號)
        {
            this.合約單號 = 合約單號;
            mode = 1;
            InitializeComponent();
            Loaded += frm客戶端_棧板合約新增_Loaded;
            Closing += frm客戶端_棧板合約新增_Closing;
            Closed += frm客戶端_棧板合約新增_Closed;
        }

        public W棧板合約新增()
        {
            InitializeComponent();
            Loaded += frm客戶端_棧板合約新增_Loaded;
            Closing += frm客戶端_棧板合約新增_Closing;
            Closed += frm客戶端_棧板合約新增_Closed;
        }

        private void Loading客戶名()
        {
            try
            {
                dt客戶名 = mysql.GetCustomerInfo();

                cbo客戶編號.SelectionChanged -= cbo客戶編號_SelectionChanged;
                cbo客戶編號.ItemsSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名").DefaultView;
                cbo客戶編號.SelectedIndex = -1;
                cbo客戶編號.Text = "";
                cbo客戶編號.SelectionChanged += cbo客戶編號_SelectionChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private string 取得客戶編號()
        {
            if (cbo客戶編號.SelectedValue != null)
                return cbo客戶編號.SelectedValue.ToString();

            DataRowView row = cbo客戶編號.SelectedItem as DataRowView;
            if (row != null)
                return row["客戶編號"]?.ToString() ?? "";

            return string.IsNullOrWhiteSpace(cbo客戶編號.Text) ? "" : cbo客戶編號.Text.Trim();
        }

        private void btn確定_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                canceled = false;

                string 客戶編號 = 取得客戶編號();
                if (string.IsNullOrEmpty(客戶編號))
                {
                    MessageBox.Show("客戶編號為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    return;
                }

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                string 客戶名 = db.Customers
                    .Where(s => s.客戶編號.Equals(客戶編號))
                    .Select(s => s.客戶名)
                    .FirstOrDefault();

                string 租金 = txt棧板租金.Text.Trim();
                string 棧板合約單號 = txt棧板合約單號.Text;

                DateTime 合約起始日 = dt合約起始日.SelectedDate ?? DateTime.Today;
                DateTime 合約結束日 = dt合約結束日.SelectedDate ?? DateTime.Today;

                if (合約結束日 < 合約起始日)
                {
                    MessageBox.Show("此合約迄需大於合約起!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    return;
                }

                if (string.IsNullOrEmpty(客戶編號))
                {
                    MessageBox.Show("客戶編號為空!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    return;
                }

                if (string.IsNullOrEmpty(租金))
                {
                    MessageBox.Show("棧板租金為空!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    return;
                }

                DataTable dtTmp = mysql.GetPalletRentContract(客戶編號, HelpFul_Enum.GetDescript(PALLET_CONTRACT_STATUS.CREATED));
                for (int i = 0; i < dtTmp.Rows.Count; i++)
                {
                    string _合約單號 = dtTmp.Rows[i]["合約單號"].ToString();
                    if (_合約單號.Equals(棧板合約單號)) continue;

                    DateTime _合約起始日 = DateTime.Parse(dtTmp.Rows[i]["合約起始日"].ToString());
                    DateTime _合約結束日 = DateTime.Parse(dtTmp.Rows[i]["合約結束日"].ToString());

                    if (!(合約起始日 > _合約結束日 || 合約結束日 < _合約起始日))
                    {
                        MessageBox.Show("此合約起始日/迄與已存在合約單號[" + _合約單號 + "]重疊!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        canceled = true;
                        return;
                    }
                }

                DateTime 合約最末天 = DateTime.Parse(合約起始日.AddDays(-1).Date.ToString("yyyy-MM-dd") + " 23:59:59");

                string 已創建 = HelpFul_Enum.GetDescript(PALLET_CONTRACT_STATUS.CREATED);
                if (db.PalletRentContracts.Where(s => s.客戶編號.Equals(客戶編號) && s.狀態.Equals(已創建)).Any())
                {
                    var a = db.PalletRentContracts
                        .Where(s => s.客戶編號.Equals(客戶編號) && s.狀態.Equals(已創建))
                        .OrderBy(s => s.合約起始日)
                        .First();

                    if (a.合約單號.Equals(棧板合約單號) == false)
                    {
                        if (!db.PalletRentContracts.Where(s => s.合約結束日 == 合約最末天 && s.客戶編號.Equals(客戶編號) && s.狀態.Equals(已創建)).Any())
                        {
                            string _合約單號 = db.PalletRentContracts
                                .Where(s => s.客戶編號.Equals(客戶編號) && s.狀態.Equals(已創建))
                                .OrderByDescending(s => s.合約結束日)
                                .Select(s => s.合約單號)
                                .FirstOrDefault();

                            DateTime _合約結束日 = (DateTime)db.PalletRentContracts
                                .Where(s => s.客戶編號.Equals(客戶編號) && s.狀態.Equals(已創建))
                                .OrderByDescending(s => s.合約結束日)
                                .Select(s => s.合約結束日)
                                .FirstOrDefault();

                            MessageBox.Show("此合約起始日需接續已存在合約單號[" + _合約單號 + "]的[" + _合約結束日.ToString("yyyy-MM-dd") + "]之後!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                            canceled = true;
                            return;
                        }
                    }
                }

                string str合約起始日 = 合約起始日.ToString("yyyy-MM-dd") + " 00:00:00";
                string str合約結束日 = 合約結束日.ToString("yyyy-MM-dd") + " 23:59:59";

                if (mode == 0)
                {
                    mysql.InsertPalletRentContract(
                        棧板合約單號,
                        客戶編號,
                        客戶名,
                        租金,
                        str合約起始日,
                        str合約結束日,
                        HelpFul_Enum.GetDescript(PALLET_CONTRACT_STATUS.CREATED));
                }
                else
                {
                    PalletRentContract f = db.PalletRentContracts.Where(s => s.合約單號.Equals(棧板合約單號)).FirstOrDefault();
                    f.板租單價 = double.Parse(txt棧板租金.Text);
                    f.合約起始日 = DateTime.Parse(str合約起始日);
                    f.合約結束日 = DateTime.Parse(str合約結束日);
                    db.SaveChanges();
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private bool IsNumber(string text)
        {
            bool res = true;
            try
            {
                if (!string.IsNullOrEmpty(text) && ((text.Length != 1) || (text != "-")))
                {
                    decimal d = decimal.Parse(text, CultureInfo.CurrentCulture);
                }
            }
            catch
            {
                res = false;
            }
            return res;
        }

        private void txt棧板租金_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            string currentText = txt棧板租金.Text ?? "";
            string predicted = currentText.Insert(txt棧板租金.SelectionStart, e.Text);
            e.Handled = !IsNumber(predicted);
        }

        private void txt棧板租金_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsNumber(txt棧板租金.Text))
            {
                int caret = txt棧板租金.CaretIndex > 0 ? txt棧板租金.CaretIndex - 1 : 0;
                txt棧板租金.Text = Regex.Replace(txt棧板租金.Text, @"[^\d\.\-]", "");
                txt棧板租金.CaretIndex = Math.Min(caret, txt棧板租金.Text.Length);
            }
        }

        private void frm客戶端_棧板合約新增_Loaded(object sender, RoutedEventArgs e)
        {
            Loading客戶名();

            if (mode == 0)
            {
                txt棧板合約單號.Text = mysql.Get單號序號(單號種類.PALLET_RENT_CONTRACT_NO);

                DateTime today = DateTime.Today;
                dt合約起始日.SelectedDate = today;
                dt合約結束日.SelectedDate = today.AddDays(365);
            }
            else
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                PalletRentContract t = db.PalletRentContracts.Where(s => s.合約單號.Equals(合約單號)).FirstOrDefault();

                txt棧板合約單號.Text = t.合約單號;
                txt棧板租金.Text = t.板租單價.ToString();
                cbo客戶編號.Text = t.客戶編號;
                dt合約起始日.SelectedDate = (DateTime)t.合約起始日;
                dt合約結束日.SelectedDate = (DateTime)t.合約結束日;
                cbo客戶編號.IsEnabled = false;

                DateTime 檢查日期 = (DateTime)t.合約起始日;

                while (true)
                {
                    if (db.PalletRentalOutStatistics.Where(s => s.客戶編號.Equals(t.客戶編號) && s.記帳日 == 檢查日期 && s.結存總租賃板數 > 0).Any())
                    {
                        txt棧板租金.IsReadOnly = true;
                        txt棧板租金.IsEnabled = false;
                    }

                    檢查日期 = 檢查日期.AddDays(1);
                    if (檢查日期 > t.合約結束日) break;
                    if (檢查日期 > DateTime.Now) break;
                }

                if (db.PalletRentalOutStatistics.Where(s => s.客戶編號.Equals(t.客戶編號) && s.記帳日 >= t.合約起始日 && s.記帳日 <= t.合約結束日).Any())
                {
                    MessageBox.Show("此合約已開始使用,不可修改合約起始日!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    dt合約起始日.IsEnabled = false;
                }

                DateTime 續約合約起始日 = DateTime.Parse((((DateTime)t.合約結束日).AddDays(1)).Date.ToString("yyyy-MM-dd") + " 00:00:00");
                if (db.PalletRentContracts.Where(s => s.客戶編號.Equals(t.客戶編號) && s.合約起始日 == 續約合約起始日).Any())
                {
                    MessageBox.Show("此合約已有續約,不可修改合約結束日! 請先刪除棧板續約", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    dt合約結束日.IsEnabled = false;
                }

                DateTime 前一個約結束日 = DateTime.Parse((((DateTime)t.合約起始日).AddDays(-1)).Date.ToString("yyyy-MM-dd") + " 23:59:59");
                if (db.PalletRentContracts.Where(s => s.客戶編號.Equals(t.客戶編號) && s.合約結束日 == 前一個約結束日).Any())
                {
                    MessageBox.Show("此合約已有前約,不可修改合約開始日!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    dt合約起始日.IsEnabled = false;
                }
            }
        }

        private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                string 客戶編號 = 取得客戶編號();
                if (string.IsNullOrEmpty(客戶編號)) return;

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                string 已創建 = HelpFul_Enum.GetDescript(PALLET_CONTRACT_STATUS.CREATED);

                if (!db.PalletRentContracts.Where(s => s.客戶編號.Equals(客戶編號) && s.狀態.Equals(已創建)).Any())
                {
                    if (DateTime.Today > (dt合約結束日.SelectedDate ?? DateTime.Today))
                    {
                        dt合約結束日.SelectedDate = DateTime.Today;
                    }
                    dt合約結束日.DisplayDateStart = DateTime.Today;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void frm客戶端_棧板合約新增_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = canceled;
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;
            Close();
        }

        private void 檢查退還單號序號()
        {
            if (mysql.Check單號Exists(txt棧板合約單號.Text, RCMD.PALLET_RENT_CONTRACT) == false)
            {
                mysql.Rtrn單號序號(單號種類.PALLET_RENT_CONTRACT_NO, txt棧板合約單號.Text.Trim());
            }
        }

        private void frm客戶端_棧板合約新增_Closed(object sender, EventArgs e)
        {
            檢查退還單號序號();
        }
    }
}