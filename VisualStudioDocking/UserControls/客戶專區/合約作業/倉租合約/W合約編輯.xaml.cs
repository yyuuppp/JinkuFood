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
    /// Interaction logic for W合約編輯.xaml
    /// </summary>
    public partial class W合約編輯 : Window
    {
        SQLDB mysql = new SQLDB();
        DataTable dt客戶名 = null;
        DataTable dt合約 = null;

        int mode = 0;
        string 合約編號 = "";
        string 修改前的合約編號 = "";
        bool canceled = false;

        public W合約編輯(int mode = 0, string 合約編號 = "")
        {
            this.mode = mode;
            this.合約編號 = 合約編號;
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Init稅額計算方式();

                txt客戶簡稱.IsReadOnly = true;

                cbo客戶編號.SelectionChanged -= cbo客戶編號_SelectionChanged;
                Loading客戶名();
                cbo客戶編號.SelectedIndex = -1;

                dt合約 = mysql.GetContractList(合約編號);

                if (mode == 1)
                {
                    if (dt合約 == null || dt合約.Rows.Count <= 0)
                    {
                        MessageBox.Show("無此合約編號![" + 合約編號 + "]", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    if (db.Materials.Where(a => a.合約編號.Equals(合約編號)).Any())
                    {
                        MessageBox.Show("已有物料使用此合約編號![" + 合約編號 + "],不可修改合約起始日和修改合約編號", "警告", MessageBoxButton.OK, MessageBoxImage.Information);
                        dt合約起始日.IsEnabled = false;
                        txt合約編號.IsReadOnly = true;
                        txt合約編號.IsEnabled = false;
                    }

                    if (db.ContractGoodsTransfers.Where(s => s.舊合約編號.Equals(合約編號)).Any())
                    {
                        MessageBox.Show("此合約編號![" + 合約編號 + "]已設定合約轉移, 不可修改合約結束日", "警告", MessageBoxButton.OK, MessageBoxImage.Information);
                        dt合約結束日.IsEnabled = false;
                    }

                    string 已創建 = HelpFul_Enum.GetDescript(MATERIALS_TRANSFER_STATUS.CREATED);
                    if (db.MaterialsTransferDetailsViews.Where(s => s.舊合約編號.Equals(合約編號) && s.狀態.Equals(已創建)).Any())
                    {
                        MessageBox.Show("此合約編號![" + 合約編號 + "]已有物料設定庫存移轉並尚未執行, 不可修改合約結束日, 如欲修改, 請先刪除庫存移轉單", "警告", MessageBoxButton.OK, MessageBoxImage.Information);
                        dt合約結束日.IsEnabled = false;
                    }

                    if (db.StorageStatistics.Where(s => s.合約編號.Equals(合約編號)).Any())
                    {
                        DateTime 最後寫入日期 = db.StorageStatistics
                            .Where(s => s.合約編號.Equals(合約編號))
                            .OrderByDescending(s => s.記帳日)
                            .Select(s => s.記帳日)
                            .FirstOrDefault();

                        dt合約結束日.DisplayDateStart = 最後寫入日期.Date;
                        dt合約起始日.IsEnabled = false;

                        MessageBox.Show("此合約編號已產生統計表,不可修改合約起始日, 合約終止日不可少於[" + 最後寫入日期.ToString("yyyy-MM-dd") + "]", "警告", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    dt合約起始日.SelectedDate = Convert.ToDateTime(dt合約.Rows[0]["合約起始日"]);
                    dt合約結束日.SelectedDate = Convert.ToDateTime(dt合約.Rows[0]["合約結束日"]);

                    txt備註.Text = dt合約.Rows[0]["備註"].ToString();
                    txt合約名稱.Text = dt合約.Rows[0]["合約名稱"].ToString();
                    txt合約描述.Text = dt合約.Rows[0]["合約描述"].ToString();
                    txt合約編號.Text = dt合約.Rows[0]["合約編號"].ToString();
                    txt客戶簡稱.Text = dt合約.Rows[0]["客戶簡稱"].ToString();
                    txt業務人員.Text = dt合約.Rows[0]["業務人員"].ToString();
                    txt預估放置天數.Text = dt合約.Rows[0]["預估放置天數"].ToString();
                    txt預估數量.Text = dt合約.Rows[0]["預估數量"].ToString();

                    cbo客戶編號.SelectedValue = dt合約.Rows[0]["客戶編號"].ToString();
                    cbo稅額計算方式.Text = dt合約.Rows[0]["稅額計算方式"].ToString();

                    cbo客戶編號.IsEnabled = false;
                    修改前的合約編號 = txt合約編號.Text;
                }
                else
                {
                    DateTime now = DateTime.Now;
                    dt合約起始日.SelectedDate = now;
                    dt合約結束日.SelectedDate = now.AddDays(365);
                    dt合約結束日.DisplayDateStart = now.Date;
                }

                cbo客戶編號.SelectionChanged += cbo客戶編號_SelectionChanged;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Init稅額計算方式()
        {
            cbo稅額計算方式.ItemsSource = new List<string> { "0.05", "0" };
            cbo稅額計算方式.SelectedIndex = 0;
        }

        private void Loading客戶名()
        {
            dt客戶名 = mysql.GetCustomerInfo();
            if (dt客戶名 == null) return;

            var list = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名")
                .AsEnumerable()
                .Select(r => new CustomerItem
                {
                    客戶編號 = r["客戶編號"].ToString(),
                    客戶名 = r["客戶名"].ToString()
                })
                .ToList();

            cbo客戶編號.ItemsSource = list;
            //cbo客戶編號.DisplayMemberPath = "客戶編號";
            //cbo客戶編號.SelectedValuePath = "客戶編號";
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

        private void Integer_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsNumber(e.Text);
        }

        private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbo客戶編號.SelectedValue == null) return;

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            string 客戶編號 = cbo客戶編號.SelectedValue.ToString();
            txt客戶簡稱.Text = db.Customers
                .Where(s => s.客戶編號.Equals(客戶編號))
                .Select(s => s.客戶名)
                .FirstOrDefault();
        }

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                canceled = false;

                if (cbo客戶編號.SelectedValue == null)
                {
                    MessageBox.Show("尚未選擇客戶編號!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    return;
                }

                string 備註 = txt備註.Text;
                string 合約名稱Local = txt合約名稱.Text;
                string 合約描述 = txt合約描述.Text;
                string 合約編號Local = txt合約編號.Text;
                string 客戶簡稱 = txt客戶簡稱.Text;
                string 業務人員 = txt業務人員.Text;
                string 預估放置天數 = txt預估放置天數.Text;
                string 預估數量 = txt預估數量.Text;
                string 客戶編號Local = cbo客戶編號.SelectedValue.ToString();
                string 稅額計算方式 = cbo稅額計算方式.Text;
                string 合約起始日 = dt合約起始日.SelectedDate?.ToString("yyyy-MM-dd 00:00:00") ?? "";
                string 合約結束日 = dt合約結束日.SelectedDate?.ToString("yyyy-MM-dd 23:59:59") ?? "";

                if (string.IsNullOrEmpty(客戶編號Local) || string.IsNullOrEmpty(客戶簡稱))
                {
                    MessageBox.Show("客戶編號/客戶簡稱為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    return;
                }

                if (string.IsNullOrEmpty(稅額計算方式))
                {
                    MessageBox.Show("稅額計算方式為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    return;
                }

                double p;
                if (!double.TryParse(稅額計算方式, out p))
                {
                    MessageBox.Show("稅額計算方式非數字!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    return;
                }

                if (string.IsNullOrEmpty(合約名稱Local))
                {
                    MessageBox.Show("合約名稱為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    return;
                }

                if (!dt合約起始日.SelectedDate.HasValue || !dt合約結束日.SelectedDate.HasValue)
                {
                    MessageBox.Show("合約日期不可為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    return;
                }

                if (dt合約結束日.SelectedDate.Value < dt合約起始日.SelectedDate.Value)
                {
                    MessageBox.Show("此合約迄需大於合約起!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    return;
                }

                if (mode == 0)
                {
                    if (mysql.GetContractList(合約編號Local).Rows.Count > 0)
                    {
                        MessageBox.Show("此合約編號已經使用!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        canceled = true;
                        return;
                    }

                    mysql.InsertContractList(
                        合約編號Local,
                        合約名稱Local,
                        合約描述,
                        HelpFul_Enum.GetDescript(CONTRACT_STATUS.EDITED),
                        稅額計算方式,
                        客戶編號Local,
                        客戶簡稱,
                        業務人員,
                        合約起始日,
                        合約結束日,
                        預估數量,
                        預估放置天數,
                        備註);
                    this.DialogResult = true;
                    MessageBox.Show("新增成功!", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                else
                {
                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    if (修改前的合約編號.Equals(txt合約編號.Text))
                    {
                        ContractList list = db.ContractLists
                            .Where(s => s.合約編號.Equals(修改前的合約編號))
                            .FirstOrDefault();

                        List<ContractListDetail> details = db.ContractListDetails
                            .Where(s => s.合約編號.Equals(修改前的合約編號))
                            .ToList();

                        List<ContractGood> goods = db.ContractGoods
                            .Where(s => s.合約編號.Equals(修改前的合約編號))
                            .ToList();

                        list.合約編號 = 合約編號Local;
                        list.合約名稱 = 合約名稱Local;
                        list.合約描述 = 合約描述;
                        list.稅額計算方式 = 稅額計算方式;
                        list.客戶編號 = 客戶編號Local;
                        list.客戶簡稱 = 客戶簡稱;
                        list.業務人員 = 業務人員;
                        list.合約起始日 = DateTime.Parse(合約起始日);
                        list.合約結束日 = DateTime.Parse(合約結束日);
                        list.預估數量 = int.Parse(string.IsNullOrWhiteSpace(預估數量) ? "0" : 預估數量);
                        list.預估放置天數 = int.Parse(string.IsNullOrWhiteSpace(預估放置天數) ? "0" : 預估放置天數);
                        list.備註 = 備註;

                        foreach (var d in details)
                        {
                            d.合約編號 = 合約編號Local;
                            d.合約名稱 = 合約名稱Local;
                        }

                        foreach (var g in goods)
                        {
                            g.合約編號 = 合約編號Local;
                            g.合約名稱 = 合約名稱Local;
                        }

                        db.SaveChanges();
                        this.DialogResult = true;
                        MessageBox.Show("修改成功!", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                        this.Close();
                    }
                    else
                    {
                        if (db.ContractLists.Where(s => s.合約編號.Equals(合約編號Local)).Any())
                        {
                            MessageBox.Show("此合約編號已經使用!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                            canceled = true;
                            return;
                        }

                        ContractList list = db.ContractLists
                            .Where(s => s.合約編號.Equals(修改前的合約編號))
                            .FirstOrDefault();

                        List<ContractListDetail> details = db.ContractListDetails
                            .Where(s => s.合約編號.Equals(修改前的合約編號))
                            .ToList();

                        List<ContractGood> goods = db.ContractGoods
                            .Where(s => s.合約編號.Equals(修改前的合約編號))
                            .ToList();

                        ContractList cloned_list = MyClone.Clone(list);
                        cloned_list.合約編號 = 合約編號Local;
                        cloned_list.合約名稱 = 合約名稱Local;
                        cloned_list.合約描述 = 合約描述;
                        cloned_list.稅額計算方式 = 稅額計算方式;
                        cloned_list.客戶編號 = 客戶編號Local;
                        cloned_list.客戶簡稱 = 客戶簡稱;
                        cloned_list.業務人員 = 業務人員;
                        cloned_list.合約起始日 = DateTime.Parse(合約起始日);
                        cloned_list.合約結束日 = DateTime.Parse(合約結束日);
                        cloned_list.預估數量 = int.Parse(string.IsNullOrWhiteSpace(預估數量) ? "0" : 預估數量);
                        cloned_list.預估放置天數 = int.Parse(string.IsNullOrWhiteSpace(預估放置天數) ? "0" : 預估放置天數);
                        cloned_list.備註 = 備註;

                        db.ContractLists.Add(cloned_list);

                        var cloned_details = new List<ContractListDetail>();
                        foreach (var d in details)
                        {
                            var cloned_d = MyClone.Clone(d);
                            cloned_d.合約編號 = 合約編號Local;
                            cloned_d.合約名稱 = 合約名稱Local;
                            cloned_details.Add(cloned_d);
                        }
                        db.ContractListDetails.AddRange(cloned_details);

                        var cloned_goods = new List<ContractGood>();
                        foreach (var g in goods)
                        {
                            var cloned_g = MyClone.Clone(g);
                            cloned_g.合約編號 = 合約編號Local;
                            cloned_g.合約名稱 = 合約名稱Local;
                            cloned_goods.Add(cloned_g);
                        }
                        db.ContractGoods.AddRange(cloned_goods);

                        db.ContractLists.Remove(list);
                        db.ContractListDetails.RemoveRange(details);
                        db.ContractGoods.RemoveRange(goods);

                        db.SaveChanges();
                        this.DialogResult = true;
                        MessageBox.Show("修改成功!", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            canceled = false;
            Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            
            e.Cancel = canceled;
        }
    }

    public class CustomerItem
    {
        public string 客戶編號 { get; set; }
        public string 客戶名 { get; set; }
    }
}
