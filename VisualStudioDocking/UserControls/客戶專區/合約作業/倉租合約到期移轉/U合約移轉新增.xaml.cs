using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for W合約移轉新增.xaml
    /// </summary>
    public partial class U合約移轉新增 : UserControl
    {

        private SQLDB mysql = new SQLDB();
        private DataTable dt客戶名 = null;
        private DataTable dt合約編號 = null;
        private DataTable dt合約明細名稱 = null;

        private ObservableCollection<ContractGoodsTransfer> lst =
            new ObservableCollection<ContractGoodsTransfer>();

        private int mode = 0; // 0: default, 1: 修改

        public U合約移轉新增(List<ContractGoodsTransfer> t)
        {
            InitializeComponent();

            if (t != null)
            {
                mode = 1;
                lst = new ObservableCollection<ContractGoodsTransfer>(t);
            }

            Loaded += Win客戶端_合約移轉新增_Loaded;
        }

        public U合約移轉新增()
        {
            InitializeComponent();
            Loaded += Win客戶端_合約移轉新增_Loaded;
        }

        private void Win客戶端_合約移轉新增_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Loading客戶名();
                Loading合約編號();
                Loading合約明細名稱();

                if (lst != null && lst.Count > 0)
                {
                    string 客戶編號 = "";
                    string 舊合約編號 = "";
                    string 舊合約明細名稱 = "";

                    foreach (ContractGoodsTransfer c in lst)
                    {
                        客戶編號 = c.客戶編號;
                        舊合約編號 = c.舊合約編號;
                        舊合約明細名稱 = c.舊合約明細名稱;
                    }

                    cbo客戶編號.SelectedValue = 客戶編號;
                    cbo客戶編號.Text = 客戶編號;

                    Loading合約編號();
                    cbo合約編號.SelectedValue = 舊合約編號;
                    cbo合約編號.Text = 舊合約編號;

                    Loading合約明細名稱();
                    cbo合約明細名稱.SelectedValue = 舊合約明細名稱;
                    cbo合約明細名稱.Text = 舊合約明細名稱;

                    UpdateGrid物料();
                }
                else
                {
                    grid物料.ItemsSource = lst;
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

            var dtSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名");

            cbo客戶編號.SelectionChanged -= cbo客戶編號_SelectionChanged;
            cbo客戶編號.ItemsSource = dtSource.DefaultView;
            cbo客戶編號.SelectionChanged += cbo客戶編號_SelectionChanged;

            cbo客戶編號.SelectedIndex = -1;
            cbo客戶編號.SelectedValue = null;
            cbo客戶編號.Text = "";
        }

        private void Loading合約編號()
        {
            if (cbo客戶編號.SelectedValue == null)
            {
                cbo合約編號.ItemsSource = null;
                cbo合約編號.Text = "";
                return;
            }

            string 客戶編號 = cbo客戶編號.SelectedValue.ToString();

            dt合約編號 = mysql.GetContractList(
                    "",
                    客戶編號,
                    HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED))
                .DefaultView.ToTable(true, "合約編號");

            cbo合約編號.SelectionChanged -= cbo合約編號_SelectionChanged;
            cbo合約編號.ItemsSource = dt合約編號.DefaultView;
            cbo合約編號.SelectionChanged += cbo合約編號_SelectionChanged;

            cbo合約編號.SelectedIndex = -1;
            cbo合約編號.SelectedValue = null;
            cbo合約編號.Text = "";
        }

        private void Loading合約明細名稱()
        {
            if (cbo客戶編號.SelectedValue == null || cbo合約編號.SelectedValue == null)
            {
                cbo合約明細名稱.ItemsSource = null;
                cbo合約明細名稱.Text = "";
                return;
            }

            string 客戶編號 = cbo客戶編號.SelectedValue.ToString();
            string 合約編號 = cbo合約編號.SelectedValue.ToString();

            dt合約明細名稱 = mysql.GetContractGoods(
                HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED),
                客戶編號,
                合約編號);

            dt合約明細名稱 = dt合約明細名稱.DefaultView.ToTable(true, "合約明細名稱");

            cbo合約明細名稱.SelectionChanged -= cbo合約明細名稱_SelectionChanged;
            cbo合約明細名稱.ItemsSource = dt合約明細名稱.DefaultView;
            cbo合約明細名稱.SelectionChanged += cbo合約明細名稱_SelectionChanged;

            cbo合約明細名稱.SelectedIndex = -1;
            cbo合約明細名稱.SelectedValue = null;
            cbo合約明細名稱.Text = "";
        }

        private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;

            Loading合約編號();

            cbo合約明細名稱.ItemsSource = null;
            cbo合約明細名稱.Text = "";
            grid物料.ItemsSource = null;
        }

        private void cbo合約編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            if (cbo客戶編號.SelectedValue == null) return;

            Loading合約明細名稱();
            grid物料.ItemsSource = null;
        }

        private void cbo合約明細名稱_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;

            try
            {
                if (cbo客戶編號.SelectedValue == null ||
                    cbo合約編號.SelectedValue == null ||
                    cbo合約明細名稱.SelectedValue == null)
                {
                    grid物料.ItemsSource = null;
                    return;
                }

                string 合約編號 = cbo合約編號.SelectedValue.ToString();
                string 合約明細名稱 = cbo合約明細名稱.SelectedValue.ToString();
                string 客戶編號 = cbo客戶編號.SelectedValue.ToString();

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    string 客戶名 = db.Customers
                        .Where(s => s.客戶編號.Equals(客戶編號))
                        .Select(s => s.客戶名)
                        .FirstOrDefault();

                    var contractlist = db.ContractGoodsViews
                        .Where(s => s.客戶編號.Equals(客戶編號)
                                 && s.合約編號.Equals(合約編號)
                                 && s.合約明細名稱.Equals(合約明細名稱))
                        .ToList();

                    var oldlist = db.ContractGoodsTransfers
                        .Where(s => s.客戶編號.Equals(客戶編號)
                                 && s.舊合約編號.Equals(合約編號)
                                 && s.舊合約明細名稱.Equals(合約明細名稱))
                        .ToList();

                    string 已創建 = HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED);
                    ContractList t = db.ContractLists
                        .Where(s => s.合約編號.Equals(合約編號) && s.合約狀態.Equals(已創建))
                        .FirstOrDefault();

                    if (t == null)
                    {
                        MessageBox.Show($"已無此合約編號[{合約編號}]執行中!", "警告",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (oldlist.Count > 0)
                    {
                        lst = new ObservableCollection<ContractGoodsTransfer>(oldlist);

                        foreach (ContractGoodsView c in contractlist)
                        {
                            if (!oldlist.Any(s => s.物料編號.Equals(c.物料編號)))
                            {
                                ContractGoodsTransfer a2 = new ContractGoodsTransfer
                                {
                                    狀態 = HelpFul_Enum.GetDescript(CONTRACT_GOOD_TRANSFER_STATUS.CREATED),
                                    舊合約編號 = c.合約編號,
                                    舊合約明細名稱 = c.合約明細名稱,
                                    客戶編號 = c.客戶編號,
                                    物料編號 = c.物料編號,
                                    物料品名 = c.物料品名,
                                    選取 = false,
                                    客戶簡稱 = 客戶名,
                                    舊合約結束日 = (DateTime)t.合約結束日
                                };

                                lst.Add(a2);
                            }
                        }
                    }
                    else
                    {
                        lst = new ObservableCollection<ContractGoodsTransfer>();

                        foreach (ContractGoodsView c in contractlist)
                        {
                            ContractGoodsTransfer a2 = new ContractGoodsTransfer
                            {
                                狀態 = HelpFul_Enum.GetDescript(CONTRACT_GOOD_TRANSFER_STATUS.CREATED),
                                舊合約編號 = c.合約編號,
                                舊合約明細名稱 = c.合約明細名稱,
                                客戶編號 = c.客戶編號,
                                物料編號 = c.物料編號,
                                物料品名 = c.物料品名,
                                選取 = false,
                                客戶簡稱 = 客戶名,
                                舊合約結束日 = (DateTime)t.合約結束日
                            };

                            lst.Add(a2);
                        }
                    }
                }

                UpdateGrid物料();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void UpdateGrid物料()
        {
            if (lst == null || lst.Count == 0)
            {
                grid物料.ItemsSource = null;
                return;
            }

            grid物料.ItemsSource = null;
            grid物料.ItemsSource = lst;
        }

        private void btn移轉_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (lst == null || lst.Count == 0)
                {
                    MessageBox.Show("尚無物料資料!", "警告",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int count = 0;

                foreach (var item in lst)
                {
                    if (item.選取)
                    {
                        if ((item.狀態 ?? "") == HelpFul_Enum.GetDescript(CONTRACT_GOOD_TRANSFER_STATUS.EXECUTED))
                        {
                            MessageBox.Show("已執行的移轉不可再執行!", "警告",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        count++;
                    }
                }

                if (count == 0)
                {
                    MessageBox.Show("尚未勾選物料!", "警告",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 這裡請改成你的 WPF 新視窗
                var f = new W合約移轉設定新約(lst.ToList());
                bool? dr = f.ShowDialog();

                if (dr == true)
                {
                    lst = new ObservableCollection<ContractGoodsTransfer>(f.list);
                    UpdateGrid物料();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbo客戶編號.SelectedIndex == -1)
                {
                    MessageBox.Show("尚未選擇客戶編號");
                    return;
                }

                if (cbo合約編號.SelectedIndex == -1)
                {
                    MessageBox.Show("尚未選擇合約編號");
                    return;
                }

                if (cbo合約明細名稱.SelectedIndex == -1)
                {
                    MessageBox.Show("尚未選擇合約明細名稱");
                    return;
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    string 舊合約編號 = cbo合約編號.SelectedValue.ToString();
                    string 舊合約明細名稱 = cbo合約明細名稱.SelectedValue.ToString();

                    string 已創建 = HelpFul_Enum.GetDescript(MATERIALS_TRANSFER_STATUS.CREATED);

                    if (db.MaterialsTransferDetailsViews.Any(s =>
                        s.舊合約編號.Equals(舊合約編號) &&
                        s.狀態.Equals(已創建)))
                    {
                        MessageBox.Show("此舊合約物料有設定庫存移轉尚未執行!不可再一次定義換約!",
                            "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    foreach (ContractGoodsTransfer a in lst)
                    {
                        if (string.IsNullOrEmpty(a.新合約編號))
                        {
                            MessageBox.Show($"{a.物料編號} 尚未定義換約!", "警告",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }

                    bool existed = db.ContractGoodsTransfers.Any(s =>
                        s.舊合約編號.Equals(舊合約編號) &&
                        s.舊合約明細名稱.Equals(舊合約明細名稱));

                    if (existed)
                    {
                        var result = MessageBox.Show(
                            "此合約移轉已存在,是否覆蓋? 若覆蓋已建立的合約移轉將刪除!",
                            "警告",
                            MessageBoxButton.OKCancel,
                            MessageBoxImage.Question);

                        if (result == MessageBoxResult.OK)
                        {
                            var removeList = db.ContractGoodsTransfers
                                .Where(s => s.舊合約編號.Equals(舊合約編號)
                                         && s.舊合約明細名稱.Equals(舊合約明細名稱))
                                .ToList();

                            db.ContractGoodsTransfers.RemoveRange(removeList);
                            db.SaveChanges();
                        }
                        else
                        {
                            return;
                        }
                    }

                    db.ContractGoodsTransfers.AddRange(lst);
                    db.SaveChanges();
                }

                MessageBox.Show("移轉設定成功!", "成功",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                cbo客戶編號.SelectedIndex = -1;
                cbo合約編號.SelectedIndex = -1;
                cbo合約明細名稱.SelectedIndex = -1;
                grid物料.ItemsSource = null;

                //DialogResult = true;
                //Close();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
    }
}
