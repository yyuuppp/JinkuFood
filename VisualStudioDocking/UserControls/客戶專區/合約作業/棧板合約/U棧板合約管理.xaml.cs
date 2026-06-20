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
    /// Interaction logic for U棧板合約管理.xaml
    /// </summary>
    public partial class U棧板合約管理 : UserControl
    {
 
            SQLDB mysql = new SQLDB();
            PALLET_CONTRACT_STATUS a;
            DataTable dt客戶名 = null;

            public U棧板合約管理()
            {

               // this.a = PALLET_CONTRACT_STATUS.CREATED; 
                InitializeComponent();
                Loaded += UserControl_Loaded;
            }
        private void DataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
            {
                Loading客戶名();
                UpdateGrid();
            }

            private void Loading客戶名()
            {
                dt客戶名 = mysql.GetCustomerInfo();

                cbo客戶編號.ItemsSource =
                    dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名").DefaultView;

                cbo客戶編號.SelectedIndex = -1;
                cbo客戶編號.Text = "";
            }

            private string Get客戶編號()
            {
                if (cbo客戶編號.SelectedValue != null)
                    return cbo客戶編號.SelectedValue.ToString();

                var row = cbo客戶編號.SelectedItem as DataRowView;
                if (row != null)
                    return row["客戶編號"]?.ToString() ?? "";

                return cbo客戶編號.Text?.Trim() ?? "";
            }

            private void UpdateGrid()
            {
                string 客戶編號 = Get客戶編號();

                grid外租費用列表.ItemsSource =
                    mysql.GetPalletRentContract(客戶編號).DefaultView;
            }

            private void btn建立_Click(object sender, RoutedEventArgs e)
            {
                W棧板合約新增 f = new W棧板合約新增();
                bool? result = f.ShowDialog();

                if (result == true)
                    UpdateGrid();
            }

            private void btn修改_Click(object sender, RoutedEventArgs e)
            {
                if (grid外租費用列表.SelectedItem == null)
                {
                    MessageBox.Show("尚未選擇欲修改的合約");
                    return;
                }

                var row = (DataRowView)grid外租費用列表.SelectedItem;

                string 合約單號 = row["合約單號"].ToString();

                W棧板合約新增 f = new W棧板合約新增(合約單號);
                f.ShowDialog();

                UpdateGrid();
            }

            private void btn刪除_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    if (grid外租費用列表.SelectedItem == null)
                    {
                        MessageBox.Show("尚未選擇欲刪除的合約");
                        return;
                    }

                    var row = (DataRowView)grid外租費用列表.SelectedItem;

                    string 合約單號 = row["合約單號"].ToString();
                    DateTime 起 = (DateTime)row["合約起始日"];
                    DateTime 迄 = (DateTime)row["合約結束日"];
                    string 客戶 = row["客戶編號"].ToString();

                    // 🔥 改這裡：JaHerEntities → TaiJinnEntities
                    using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                    {
                        if (!db.PalletRentContracts.Any(s => s.合約單號 == 合約單號))
                        {
                            MessageBox.Show("此合約不存在");
                            return;
                        }

                        if (db.PalletRentalOutStatistics.Any(s =>
                            s.客戶編號 == 客戶 &&
                            s.記帳日 >= 起 &&
                            s.記帳日 <= 迄 &&
                            s.結存總租賃板數 > 0))
                        {
                            MessageBox.Show("此合約期間有租賃棧板，不可刪除");
                            return;
                        }

                        DateTime nextStart = 迄.AddDays(1).Date;

                        if (db.PalletRentContracts.Any(s =>
                            s.客戶編號 == 客戶 &&
                            s.合約起始日 == nextStart))
                        {
                            MessageBox.Show("此合約後有續約，請先刪除續約");
                            return;
                        }

                        if (MessageBox.Show($"確定刪除? [{合約單號}]", "確認",
                            MessageBoxButton.OKCancel) != MessageBoxResult.OK)
                            return;

                        var list = db.PalletRentContracts
                            .Where(s => s.合約單號 == 合約單號)
                            .ToList();

                        db.PalletRentContracts.RemoveRange(list);
                        db.SaveChanges();
                    }

                    UpdateGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            private void btn重新整理_Click(object sender, RoutedEventArgs e)
            {
                UpdateGrid();
            }

            private void btn過濾_Click(object sender, RoutedEventArgs e)
            {
                UpdateGrid();
            }
        }
    }