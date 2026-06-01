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

namespace VisualStudioDocking.UserControls.客戶端作業
{
    /// <summary>
    /// Interaction logic for W庫存移轉設定新客戶.xaml
    /// </summary>
    public partial class W庫存移轉設定新客戶 : Window
    {
       

 
            SQLDB mysql = new SQLDB();
            public MaterialsTransfer f = null;
            List<MaterialsTransferDetail> mtlist = null;
            DataTable dt合約明細名稱 = null;
            DataTable dt合約編號 = null;

            private bool _cancelClose = false;

            public W庫存移轉設定新客戶(MaterialsTransfer f, List<MaterialsTransferDetail> list)
            {
                this.f = f;
                this.mtlist = list;

                InitializeComponent();
                Loaded += frm客戶端_庫存移轉設定新客戶_Loaded;
                Closing += frm客戶端_庫存移轉設定新客戶_Closing;
            }

            private void frm客戶端_庫存移轉設定新客戶_Loaded(object sender, RoutedEventArgs e)
            {
                try
                {
                    dtp舊合約結束日.SelectedDate = DateTime.Today;
                    dtp新合約起始日.SelectedDate = DateTime.Today;

                    Loading客戶名();
                    Loading合約編號();
                    Loading合約明細名稱();
                    Loading物料編號();

                    if (!string.IsNullOrEmpty(f.新客戶編號))
                    {
                        cbo客戶編號.SelectedValue = f.新客戶編號;
                        cbo合約編號.SelectedValue = f.新合約編號;
                        cbo合約明細名稱.SelectedValue = f.新合約明細名稱;
                        cbo物料編號.SelectedValue = f.新物料編號;
                        dtp舊合約結束日.SelectedDate = f.物料舊合約結束日;
                        dtp新合約起始日.SelectedDate = f.物料新合約起始日;

                        cbo客戶編號.IsEnabled = false;
                        cbo合約編號.IsEnabled = false;
                        cbo合約明細名稱.IsEnabled = false;
                        cbo物料編號.IsEnabled = false;
                        dtp舊合約結束日.IsEnabled = false;
                        dtp新合約起始日.IsEnabled = false;
                    }
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private string 取得ComboSelectedValue(ComboBox cbo)
            {
                if (cbo.SelectedValue != null)
                    return cbo.SelectedValue.ToString();

                var row = cbo.SelectedItem as DataRowView;
                if (row != null && row.Row.Table.Columns.Count > 0)
                {
                    string firstColumn = row.Row.Table.Columns[0].ColumnName;
                    return row[firstColumn]?.ToString() ?? "";
                }

                return string.IsNullOrWhiteSpace(cbo.Text) ? "" : cbo.Text.Trim();
            }

            private void Loading客戶名()
            {
                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    var result = db.Customers
                        .Where(s => !s.客戶編號.Equals(f.舊客戶編號))
                        .Select(s => new
                        {
                            s.客戶編號,
                            s.客戶名
                        })
                        .ToList();

                    cbo客戶編號.SelectionChanged -= cbo客戶編號_SelectionChanged;
                    cbo客戶編號.ItemsSource = result;
                    cbo客戶編號.SelectedIndex = -1;
                    cbo客戶編號.Text = "";
                    cbo客戶編號.SelectionChanged += cbo客戶編號_SelectionChanged;
                }
            }

            private void Loading合約編號()
            {
                cbo合約編號.SelectionChanged -= cbo合約編號_SelectionChanged;
                cbo合約編號.ItemsSource = null;
                cbo合約編號.Text = "";
                cbo合約編號.SelectedIndex = -1;
                cbo合約編號.SelectionChanged += cbo合約編號_SelectionChanged;

                string 客戶編號 = 取得ComboSelectedValue(cbo客戶編號);
                if (string.IsNullOrEmpty(客戶編號)) return;

                dt合約編號 = mysql.GetContractList("", 客戶編號, HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED))
                                 .DefaultView.ToTable(true, "合約編號");

                cbo合約編號.SelectionChanged -= cbo合約編號_SelectionChanged;
                cbo合約編號.ItemsSource = dt合約編號.DefaultView;
                cbo合約編號.SelectedIndex = -1;
                cbo合約編號.Text = "";
                cbo合約編號.SelectionChanged += cbo合約編號_SelectionChanged;
            }

            private void Loading合約明細名稱()
            {
                cbo合約明細名稱.SelectionChanged -= cbo合約明細名稱_SelectionChanged;
                cbo合約明細名稱.ItemsSource = null;
                cbo合約明細名稱.Text = "";
                cbo合約明細名稱.SelectedIndex = -1;
                cbo合約明細名稱.SelectionChanged += cbo合約明細名稱_SelectionChanged;

                string 客戶編號 = 取得ComboSelectedValue(cbo客戶編號);
                string 合約編號 = 取得ComboSelectedValue(cbo合約編號);

                if (string.IsNullOrEmpty(客戶編號)) return;
                if (string.IsNullOrEmpty(合約編號)) return;

                dt合約明細名稱 = mysql.GetContractGoods(
                        HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED),
                        客戶編號,
                        合約編號);

                dt合約明細名稱 = dt合約明細名稱.DefaultView.ToTable(true, "合約明細名稱");

                cbo合約明細名稱.SelectionChanged -= cbo合約明細名稱_SelectionChanged;
                cbo合約明細名稱.ItemsSource = dt合約明細名稱.DefaultView;
                cbo合約明細名稱.SelectedIndex = -1;
                cbo合約明細名稱.Text = "";
                cbo合約明細名稱.SelectionChanged += cbo合約明細名稱_SelectionChanged;
            }

            private void Loading物料編號()
            {
                cbo物料編號.ItemsSource = null;
                cbo物料編號.Text = "";
                cbo物料編號.SelectedIndex = -1;

                string 新客戶編號 = 取得ComboSelectedValue(cbo客戶編號);
                string 新合約編號 = 取得ComboSelectedValue(cbo合約編號);
                string 新合約明細名稱 = 取得ComboSelectedValue(cbo合約明細名稱);

                if (string.IsNullOrEmpty(新客戶編號)) return;
                if (string.IsNullOrEmpty(新合約編號)) return;
                if (string.IsNullOrEmpty(新合約明細名稱)) return;

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    var result = db.ContractGoods
                        .Where(s => s.客戶編號.Equals(新客戶編號)
                                 && s.合約編號.Equals(新合約編號)
                                 && s.合約明細名稱.Equals(新合約明細名稱))
                        .Select(s1 => new
                        {
                            s1.物料編號,
                            s1.物料品名
                        })
                        .ToList();

                    cbo物料編號.ItemsSource = result;
                    cbo物料編號.SelectedIndex = -1;
                    cbo物料編號.Text = "";
                }
            }

            private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                Loading合約編號();
                Loading合約明細名稱();
                Loading物料編號();
            }

            private void cbo合約編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                Loading合約明細名稱();
                Loading物料編號();
            }

            private void cbo合約明細名稱_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                Loading物料編號();
            }

            private void dtp舊合約結束日_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
            {
                dtp新合約起始日.SelectedDate = dtp舊合約結束日.SelectedDate;
            }

            private void btn確定_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                    {
                        _cancelClose = false;

                        string 新客戶編號 = 取得ComboSelectedValue(cbo客戶編號);
                        string 新合約編號 = 取得ComboSelectedValue(cbo合約編號);
                        string 新合約明細名稱 = 取得ComboSelectedValue(cbo合約明細名稱);
                        string 新物料編號 = 取得ComboSelectedValue(cbo物料編號);

                        if (string.IsNullOrEmpty(新客戶編號))
                        {
                            MessageBox.Show("尚未選取客戶編號!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            _cancelClose = true;
                            return;
                        }

                        if (string.IsNullOrEmpty(新合約編號) && !string.IsNullOrEmpty(新合約明細名稱))
                        {
                            MessageBox.Show("尚未選取新合約編號/新合約明細名稱!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            _cancelClose = true;
                            return;
                        }

                        if (string.IsNullOrEmpty(新物料編號))
                        {
                            MessageBox.Show("尚未選取物料編號!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            _cancelClose = true;
                            return;
                        }

                        foreach (MaterialsTransferDetail c in mtlist)
                        {
                            bool 有租賃棧板 = c.租賃棧板 == "Y";
                            if (有租賃棧板)
                            {
                                DateTime 新合約起始日 = dtp新合約起始日.SelectedDate ?? DateTime.Today;
                                bool 有對應棧板合約 = db.PalletRentContracts.Any(s1 =>
                                    s1.客戶編號.Equals(新客戶編號) &&
                                    s1.合約起始日 <= 新合約起始日 &&
                                    s1.合約結束日 >= 新合約起始日);

                                if (!有對應棧板合約)
                                {
                                    MessageBox.Show("舊物料有租賃棧板, 新客戶無棧板合約!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                                    _cancelClose = true;
                                    return;
                                }
                            }
                        }

                        f.物料舊合約結束日 = dtp舊合約結束日.SelectedDate ?? DateTime.Today;
                        f.新物料編號 = 新物料編號;

                        f.新物料品名 = db.ContractGoods
                            .Where(s => s.客戶編號.Equals(新客戶編號)
                                     && s.合約編號.Equals(新合約編號)
                                     && s.合約明細名稱.Equals(新合約明細名稱)
                                     && s.物料編號.Equals(新物料編號))
                            .Select(s1 => s1.物料品名)
                            .FirstOrDefault();

                        f.新客戶編號 = 新客戶編號;

                        if (db.Customers.Any(s => s.客戶編號.Equals(新客戶編號)))
                        {
                            f.新客戶簡稱 = db.Customers
                                .Where(s => s.客戶編號.Equals(新客戶編號))
                                .Select(s => s.客戶名)
                                .FirstOrDefault();
                        }
                        else
                        {
                            MessageBox.Show("此新客戶編號已不存在!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            _cancelClose = true;
                            return;
                        }

                        f.新合約編號 = 新合約編號;
                        f.新合約明細名稱 = 新合約明細名稱;
                        f.物料新合約起始日 = dtp新合約起始日.SelectedDate ?? DateTime.Today;

                        DialogResult = true;
                        Close();
                    }
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void btn取消_Click(object sender, RoutedEventArgs e)
            {
                _cancelClose = false;
                DialogResult = false;
                Close();
            }

            private void frm客戶端_庫存移轉設定新客戶_Closing(object sender, System.ComponentModel.CancelEventArgs e)
            {
                e.Cancel = _cancelClose;
            }
        }
    }