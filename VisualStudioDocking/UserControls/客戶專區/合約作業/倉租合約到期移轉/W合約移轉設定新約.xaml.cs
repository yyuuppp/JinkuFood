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
    /// Interaction logic for W合約移轉設定新約.xaml
    /// </summary>
    public partial class W合約移轉設定新約 : Window
    {
      
        SQLDB mysql = new SQLDB();
        public List<ContractGoodsTransfer> list = null;

        DataTable dt合約明細名稱 = null;
        string 客戶編號 = "";

        DateTime 原始舊合約結束日;
        DateTime 變更舊合約結束日;
        bool canceled = false;

        public W合約移轉設定新約(List<ContractGoodsTransfer> list)
        {
            this.list = list;
            InitializeComponent();

            Loaded += wnd客戶端_合約移轉設定新約_Loaded;
            Closing += wnd客戶端_合約移轉設定新約_Closing;
        }

        private void wnd客戶端_合約移轉設定新約_Loaded(object sender, RoutedEventArgs e)
        {
            foreach (ContractGoodsTransfer c in list)
            {
                this.客戶編號 = c.客戶編號;
                break;
            }

            Loading合約編號();
            Loading合約明細名稱();

            string 已創建 = HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED);
            ContractGoodsTransfer 合約移轉 = list[0];

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            ContractList 舊合約 = db.ContractLists
                .Where(s => s.合約編號.Equals(合約移轉.舊合約編號) && s.合約狀態.Equals(已創建))
                .FirstOrDefault();

            string 舊合約明細名稱 = 合約移轉.舊合約明細名稱;

            ContractListDetail 舊合約明細 = db.ContractListDetails
                .Where(s => s.合約編號.Equals(舊合約.合約編號) && s.合約明細名稱.Equals(舊合約明細名稱))
                .FirstOrDefault();

            if (舊合約明細 != null && 舊合約.合約結束日.HasValue)
            {
                dt舊合約結束日.SelectedDate = 舊合約.合約結束日.Value;
                原始舊合約結束日 = 舊合約.合約結束日.Value;
            }
        }

        private void Loading合約編號()
        {
            DataTable dt合約編號 = mysql.GetContractList("", 客戶編號,
                HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED))
                .DefaultView.ToTable(true, "合約編號");

            ContractGoodsTransfer 合約移轉 = list[0];
            string expression = "合約編號 <> '" + 合約移轉.舊合約編號 + "'";

            cbo合約編號.SelectionChanged -= cbo合約編號_SelectionChanged;

            if (dt合約編號.Select(expression).Length > 0)
            {
                var filteredData = dt合約編號.Select(expression).CopyToDataTable();
                cbo合約編號.ItemsSource = filteredData.DefaultView;
            }
            else
            {
                cbo合約編號.ItemsSource = null;
            }

            cbo合約編號.SelectedIndex = -1;
            cbo合約編號.SelectionChanged += cbo合約編號_SelectionChanged;
        }

        private void Loading合約明細名稱()
        {
            string 合約編號 = cbo合約編號.SelectedValue == null
                ? ""
                : cbo合約編號.SelectedValue.ToString();

            dt合約明細名稱 = mysql.GetContractGoods(
                HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED),
                客戶編號,
                合約編號);

            dt合約明細名稱 = dt合約明細名稱.DefaultView.ToTable(true, "合約明細名稱");

            cbo合約明細名稱.ItemsSource = dt合約明細名稱.DefaultView;
            cbo合約明細名稱.SelectedIndex = -1;
        }

        private void btn確定_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                canceled = false;

                string 合約編號 = cbo合約編號.SelectedValue == null ? "" : cbo合約編號.SelectedValue.ToString();
                string 合約明細名稱 = cbo合約明細名稱.SelectedValue == null ? "" : cbo合約明細名稱.SelectedValue.ToString();

                if (string.IsNullOrEmpty(合約編號) && !string.IsNullOrEmpty(合約明細名稱))
                {
                    MessageBox.Show("尚未選取合約編號!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    return;
                }

                if (!string.IsNullOrEmpty(合約編號) && string.IsNullOrEmpty(合約明細名稱))
                {
                    MessageBox.Show("尚未選取合約明細名稱!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    return;
                }

                if (string.IsNullOrEmpty(合約編號) && string.IsNullOrEmpty(合約明細名稱))
                {
                    foreach (ContractGoodsTransfer c in list)
                    {
                        if (c.選取)
                        {
                            c.新合約編號 = "";
                            c.新合約明細名稱 = "";
                            c.新合約起始日 = null;
                            c.選取 = false;
                        }
                    }
                }
                else
                {
                    string 已創建 = HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED);

                    ContractList 新合約 = db.ContractLists
                        .Where(s => s.合約編號.Equals(合約編號) && s.合約狀態.Equals(已創建))
                        .FirstOrDefault();

                    ContractGoodsTransfer 合約移轉 = list[0];
                    ContractList 舊合約 = db.ContractLists
                        .Where(s => s.合約編號.Equals(合約移轉.舊合約編號) && s.合約狀態.Equals(已創建))
                        .FirstOrDefault();

                    if (新合約 == null || 舊合約 == null)
                    {
                        MessageBox.Show("新合約或舊合約已不存在!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        canceled = true;
                        return;
                    }

                    DateTime date1 = new DateTime(新合約.合約起始日.Value.Year, 新合約.合約起始日.Value.Month, 新合約.合約起始日.Value.Day, 0, 0, 0);
                    DateTime date2 = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
                    int result = DateTime.Compare(date1, date2);

                    if (result <= 0)
                    {
                        var rslt = MessageBox.Show(
                            "新合約的合約起始日已經過期,需修改舊合約結束日期為[" + 變更舊合約結束日.ToString("yyyy/MM/dd") + "], 確定要做合約轉移的歷史補單?",
                            "警告!",
                            MessageBoxButton.OKCancel,
                            MessageBoxImage.Warning);

                        if (rslt == MessageBoxResult.Cancel)
                            return;
                    }
                    else
                    {
                        int 差異 = (新合約.合約起始日.Value.Date - 舊合約.合約結束日.Value.Date).Days;
                        if (差異 != 1)
                        {
                            MessageBox.Show(
                                "新合約開始日期[" + 新合約.合約起始日.Value.ToString("yyyy/MM/dd") + "]無接軌舊合約終止日期[" + 舊合約.合約結束日.Value.ToString("yyyy/MM/dd") + "]!",
                                "錯誤!",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                            canceled = true;
                            return;
                        }
                    }

                    foreach (ContractGoodsTransfer c in list)
                    {
                        if (c.選取)
                        {
                            bool 有租賃棧板 = db.Materials.Where(s =>
                                s.物料編號.Equals(c.物料編號) &&
                                s.數量 >= 0 &&
                                s.合約編號.Equals(c.舊合約編號) &&
                                s.合約明細名稱.Equals(c.舊合約明細名稱) &&
                                s.租賃棧板.Equals("Y")).Any();

                            if (有租賃棧板)
                            {
                                string _已創建 = HelpFul_Enum.GetDescript(PALLET_CONTRACT_STATUS.CREATED);

                                bool 有對應棧板合約 = db.PalletRentContracts.Where(s =>
                                    s.客戶編號.Equals(c.客戶編號) &&
                                    s.合約起始日 <= 新合約.合約起始日 &&
                                    s.合約結束日 >= 新合約.合約結束日 &&
                                    s.狀態.Equals(_已創建)).Any();

                                if (!有對應棧板合約)
                                {
                                    string msg = c.物料編號 + "於" +
                                                 "舊合約[" + c.舊合約編號 + "," + c.舊合約明細名稱 +
                                                 "]有庫存租賃棧板, 而新合約租期起始日為" + 新合約.合約起始日 +
                                                 "，新合約起始日無棧板租約!";

                                    MessageBox.Show(msg, "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error);
                                    canceled = true;
                                    return;
                                }
                            }
                        }
                    }

                    foreach (ContractGoodsTransfer c in list)
                    {
                        if (c.選取)
                        {
                            string 新合約編號 = cbo合約編號.SelectedValue.ToString();
                            string 新合約明細名稱 = cbo合約明細名稱.SelectedValue.ToString();

                            if (db.ContractGoodsViews.Where(s =>
                                s.物料編號.Equals(c.物料編號) &&
                                s.合約編號.Equals(新合約編號) &&
                                s.合約明細名稱.Equals(新合約明細名稱)).Any())
                            {
                                ContractList cl = db.ContractLists.Where(s => s.合約編號.Equals(新合約編號)).FirstOrDefault();

                                c.舊合約結束日 = 變更舊合約結束日;
                                c.新合約編號 = 新合約編號;
                                c.新合約明細名稱 = 新合約明細名稱;
                                c.新合約起始日 = cl.合約起始日;
                                c.選取 = false;
                            }
                            else
                            {
                                MessageBox.Show(
                                    "此合約明細不存在物料[" + c.物料編號 + "," + c.物料品名 + "]!",
                                    "錯誤!",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                                canceled = true;
                                return;
                            }
                        }
                    }
                }

                DialogResult = true;
                Close();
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

        private void cbo合約編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Loading合約明細名稱();
        }

        private void cbo合約明細名稱_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string 新合約編號 = cbo合約編號.SelectedValue == null ? "" : cbo合約編號.SelectedValue.ToString();
            string 新合約明細名稱 = cbo合約明細名稱.SelectedValue == null ? "" : cbo合約明細名稱.SelectedValue.ToString();

            if (string.IsNullOrEmpty(新合約編號) || string.IsNullOrEmpty(新合約明細名稱))
                return;

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            string 已創建 = HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED);

            ContractList 新合約 = db.ContractLists
                .Where(s => s.合約編號.Equals(新合約編號) && s.合約狀態.Equals(已創建))
                .FirstOrDefault();

            ContractListDetail 新合約明細 = db.ContractListDetails
                .Where(s => s.合約編號.Equals(新合約編號) && s.合約明細名稱.Equals(新合約明細名稱))
                .FirstOrDefault();

            DateTime date1 = new DateTime(新合約.合約起始日.Value.Year, 新合約.合約起始日.Value.Month, 新合約.合約起始日.Value.Day, 0, 0, 0);
            DateTime date2 = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            int result = DateTime.Compare(date1, date2);

            if (result <= 0)
            {
                if (新合約明細 != null)
                {
                    dt新合約起始日.SelectedDate = 新合約.合約起始日.Value;
                    dt新合約起始日.IsEnabled = false;

                    dt舊合約結束日.SelectedDate = 新合約.合約起始日.Value.AddDays(-1).Date;
                    dt舊合約結束日.IsEnabled = false;

                    變更舊合約結束日 = 新合約.合約起始日.Value.AddDays(-1).Date;
                }
            }
            else if (新合約明細 != null)
            {
                ContractGoodsTransfer 合約移轉 = list[0];

                ContractList 舊合約 = db.ContractLists
                    .Where(s => s.合約編號.Equals(合約移轉.舊合約編號) && s.合約狀態.Equals(已創建))
                    .FirstOrDefault();

                dt新合約起始日.SelectedDate = 新合約.合約起始日.Value;
                dt新合約起始日.IsEnabled = false;

                dt舊合約結束日.SelectedDate = 舊合約.合約結束日.Value.Date;
                dt舊合約結束日.IsEnabled = false;

                變更舊合約結束日 = 舊合約.合約結束日.Value.Date;
            }
        }

        private void wnd客戶端_合約移轉設定新約_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = canceled;
        }
    }
}