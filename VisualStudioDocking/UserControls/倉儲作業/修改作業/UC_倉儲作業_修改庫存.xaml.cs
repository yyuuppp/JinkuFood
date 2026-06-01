using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls.修改作業
{
    /// <summary>
    /// Interaction logic for UC_倉儲作業_修改庫存.xaml
    /// </summary>
    public partial class UC_倉儲作業_修改庫存 : UserControl
    {

        private readonly SQLDB mysql = new SQLDB();

        private DataTable dt客戶名 = null;
        private DataTable dt合約 = null;
        private DataTable dt合約明細名稱 = null;
        private DataTable dtMaterial = null;

        private ICollectionView _客戶View;
        private ICollectionView _合約View;
        private ICollectionView _合約明細View;

        public UC_倉儲作業_修改庫存()
        {
            InitializeComponent();
            Loaded += frm倉儲作業_修改庫存_Loaded;
        }

        private void frm倉儲作業_修改庫存_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Loading客戶名();
                Loading合約編號();
                Loading合約明細名稱();
                Loading物料編號();
                dtMaterial = mysql.GetMaterialInfo();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn搜尋_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string 客戶編號 = cbo客戶編號.SelectedValue == null ? "" : cbo客戶編號.SelectedValue.ToString();
                string 合約編號 = cbo合約編號.SelectedValue == null ? "" : cbo合約編號.SelectedValue.ToString();
                string 合約明細名稱 = cbo合約明細名稱.SelectedValue == null ? "" : cbo合約明細名稱.SelectedValue.ToString();
                string 貨品名稱 = txt貨品名稱.Text;
                string 物料編號 = txt物料編號.Text;
                string 儲位位置 = txt儲位位置.Text;

                dtMaterial = mysql.GetMaterial(客戶編號, 合約編號, 合約明細名稱, 物料編號, 貨品名稱, "", 儲位位置, "");
                grid貨品列表.ItemsSource = dtMaterial.DefaultView;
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
                        if (string.IsNullOrWhiteSpace(keyword)) return true;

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

        private void Loading合約編號()
        {
            try
            {
                string 客戶編號 = cbo客戶編號.SelectedValue == null ? "" : cbo客戶編號.SelectedValue.ToString();
                dt合約 = mysql.GetContractList("", 客戶編號, HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED));

                cbo合約編號.ItemsSource = dt合約.DefaultView.ToTable(true, "合約編號").DefaultView;
                cbo合約編號.SelectedIndex = -1;

                _合約View = CollectionViewSource.GetDefaultView(cbo合約編號.ItemsSource);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading合約明細名稱()
        {
            try
            {
                string 客戶編號 = cbo客戶編號.SelectedValue == null ? "" : cbo客戶編號.SelectedValue.ToString();
                string 合約編號 = cbo合約編號.SelectedValue == null ? "" : cbo合約編號.SelectedValue.ToString();

                dt合約明細名稱 = mysql.GetContractListDetail(
                    合約編號, "", "", "",
                    HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED),
                    客戶編號
                ).DefaultView.ToTable(true, "合約明細名稱");

                cbo合約明細名稱.ItemsSource = dt合約明細名稱.DefaultView.ToTable(true, "合約明細名稱").DefaultView;
                cbo合約明細名稱.SelectedIndex = -1;

                _合約明細View = CollectionViewSource.GetDefaultView(cbo合約明細名稱.ItemsSource);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading物料編號()
        {
            try
            {
                string 客戶編號 = "";
                if (cbo客戶編號.SelectedValue != null)
                    客戶編號 = cbo客戶編號.SelectedValue.ToString();

                DataTable dt物料編號 = mysql.GetMaterialInfo("", "", 客戶編號, "", "");

                var list = dt物料編號.Rows.Cast<DataRow>()
                    .Select(r => r["物料編號"].ToString())
                    .Distinct()
                    .ToList();

                txt物料編號.SetCurrentValue(System.Windows.Controls.Primitives.TextBoxBase.TagProperty, list);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;

            Loading合約編號();
            Loading合約明細名稱();
            Loading物料編號();
        }

        private void cbo合約編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            Loading合約明細名稱();
        }

        private DataRowView GetCurrentRow()
        {
            return grid貨品列表.SelectedItem as DataRowView;
        }

        private void btn修改說明_Click(object sender, RoutedEventArgs e)
        {
            var row = GetCurrentRow();
            if (row == null)
            {
                MessageBox.Show("尚未選定庫存物料!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string 入庫編號 = row["入庫編號"]?.ToString();
                string 位置 = row["位置"]?.ToString();

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    Material a = db.Materials.Where(s => s.入庫編號.Equals(入庫編號) && s.位置.Equals(位置)).FirstOrDefault();

                    Win輸入更改說明 f = new Win輸入更改說明();
                    bool? dr = f.ShowDialog();
                    if (dr != true) return;

                    string 說明 = Win輸入更改說明.說明;
                    a.說明 = 說明;
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
            finally
            {
                UpdateGridOrderDetails();
            }
        }

        private void btn修改備註_Click(object sender, RoutedEventArgs e)
        {
            var row = GetCurrentRow();
            if (row == null)
            {
                MessageBox.Show("尚未選定庫存物料!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string 入庫編號 = row["入庫編號"]?.ToString();
                string 位置 = row["位置"]?.ToString();

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    Material a = db.Materials.Where(s => s.入庫編號.Equals(入庫編號) && s.位置.Equals(位置)).FirstOrDefault();

                    Win輸入更改備註 f = new Win輸入更改備註();
                    bool? dr = f.ShowDialog();
                    if (dr != true) return;

                    string 備註 = Win輸入更改備註.備註;
                    a.備註1 = 備註;
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
            finally
            {
                UpdateGridOrderDetails();
            }
        }

        private void UpdateGridOrderDetails()
        {
            btn搜尋_Click(null, null);
        }

        private void grid貨品列表_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "總重" ||
                e.PropertyName == "成分" ||
                e.PropertyName == "商品周轉率")
            {
                e.Cancel = true;
                return;
            }

            e.Column.Width = new DataGridLength(1, DataGridLengthUnitType.SizeToCells);
        }
    }
}
