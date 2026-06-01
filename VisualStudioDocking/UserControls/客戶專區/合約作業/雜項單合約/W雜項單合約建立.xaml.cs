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
    /// Interaction logic for W雜項單合約建立.xaml
    /// </summary>
    public partial class W雜項單合約建立 : Window
    {
      
            private SQLDB mysql = new SQLDB();
            private int mode = 0; // 0:新建 1:修改
            private string 合約單號 = "";
            private bool canceled = false;

            public delegate void TrxStatusUpdateHandler();
            public event TrxStatusUpdateHandler OnTrxStatusUpdated;

            private DataTable dt客戶名 = null;
            private List<MiscContractDetailItem> _items = new List<MiscContractDetailItem>();

            public W雜項單合約建立()
            {
                InitializeComponent();
            }

            public W雜項單合約建立(int mode = 0, string 合約單號 = "")
            {
                this.mode = mode;
                this.合約單號 = 合約單號;
                InitializeComponent();
            }

            private void Window_Loaded(object sender, RoutedEventArgs e)
            {
                try
                {
                    txt雜項合約單號.IsReadOnly = true;
                    Loading客戶名();

                    if (mode == 1)
                    {
                        btn確認.Content = "確認修改";

                        DataTable dt = mysql.GetMiscellaneousListContract(
                            合約單號,
                            "",
                            HelpFul_Enum.GetDescript(MIS_CONTRACT_STATUS.EDITED));

                        if (dt.Rows.Count <= 0)
                        {
                            MessageBox.Show("找不到合約資料", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        txt備註.Text = dt.Rows[0]["備註"].ToString();
                        txt業務人員.Text = dt.Rows[0]["業務人員"].ToString();
                        txt聯絡人.Text = dt.Rows[0]["聯絡人"].ToString();
                        txt聯絡人地址.Text = dt.Rows[0]["聯絡人地址"].ToString();
                        txt聯絡人電話.Text = dt.Rows[0]["聯絡人電話"].ToString();
                        txt雜項合約單號.Text = dt.Rows[0]["合約單號"].ToString();

                        string 客戶編號 = dt.Rows[0]["客戶編號"].ToString();
                        string 合約起始日 = dt.Rows[0]["合約起始日"].ToString();
                        string 合約結束日 = dt.Rows[0]["合約結束日"].ToString();

                        cbo客戶編號.SelectedValue = 客戶編號;
                        dt合約起始日.SelectedDate = DateTime.Parse(合約起始日);
                        dt合約結束日.SelectedDate = DateTime.Parse(合約結束日);

                        using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                        {
                            DateTime 檢查日期 = DateTime.Parse(合約起始日);
                            DateTime d合約結束日 = DateTime.Parse(合約結束日);

                            while (true)
                            {
                                if (db.MiscellaneousListOrders
                                    .Where(s => s.客戶編號.Equals(客戶編號) && s.記帳日期 == 檢查日期)
                                    .Any())
                                {
                                    dt合約結束日.DisplayDateStart = 檢查日期.Date;
                                    btn修改.IsEnabled = false;
                                    btn刪除.IsEnabled = false;
                                }

                                檢查日期 = 檢查日期.AddDays(1);
                                if (檢查日期 > d合約結束日) break;
                                if (檢查日期 > DateTime.Now) break;
                            }

                            DateTime d合約起始日 = DateTime.Parse(合約起始日);

                            if (db.MiscellaneousListOrders
                                .Where(s => s.客戶編號.Equals(客戶編號)
                                         && s.記帳日期 >= d合約起始日
                                         && s.記帳日期 <= d合約結束日)
                                .Any())
                            {
                                MessageBox.Show("此合約已開始使用,不可修改合約起始日!", "警告",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                                dt合約起始日.IsEnabled = false;
                            }
                        }

                        Update雜項列表();
                    }
                    else
                    {
                        txt雜項合約單號.Text = mysql.Get單號序號(單號種類.MIS_CONTRACT);
                        DateTime now = DateTime.Now;
                        dt合約起始日.SelectedDate = now;
                        dt合約結束日.SelectedDate = now.AddDays(365);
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
                cbo客戶編號.ItemsSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名").DefaultView;
                cbo客戶編號.SelectedIndex = -1;
            }

            private void Update雜項列表()
            {
                _items.Clear();

                DataTable dtDetail = mysql.GetMiscellaneousListDetailsContract(txt雜項合約單號.Text);
                for (int i = 0; i < dtDetail.Rows.Count; i++)
                {
                    _items.Add(new MiscContractDetailItem
                    {
                        序號 = i + 1,
                        雜項編號 = dtDetail.Rows[i]["雜項編號"].ToString(),
                        雜項名稱 = dtDetail.Rows[i]["雜項名稱"].ToString(),
                        單價 = decimal.Parse(dtDetail.Rows[i]["單價"].ToString())
                    });
                }

                BindGrid();
            }

            private void BindGrid()
            {
                grid雜項列表.ItemsSource = null;
                grid雜項列表.ItemsSource = _items;
            }

            private MiscContractDetailItem GetSelectedItem()
            {
                return grid雜項列表.SelectedItem as MiscContractDetailItem;
            }

            private void Refresh序號()
            {
                for (int i = 0; i < _items.Count; i++)
                {
                    _items[i].序號 = i + 1;
                }
                BindGrid();
            }

            private void btn加入_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    string 已完成雜項 = string.Join(",", _items.Select(x => x.雜項編號));

                    DataTable dbMiscellaneousItemName = mysql.GetMiscellaneousItemName();
                    if (_items.Count >= dbMiscellaneousItemName.Rows.Count)
                    {
                        MessageBox.Show("已無雜項資料可供編輯!", "警告",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    W雜項單合約建立_細項 f = new W雜項單合約建立_細項(0, 已完成雜項);
                    bool? dr = f.ShowDialog();

                    if (dr == true)
                    {
                        _items.Add(new MiscContractDetailItem
                        {
                            序號 = _items.Count + 1,
                            雜項編號 = f.雜項編號,
                            雜項名稱 = f.雜項名稱,
                            單價 = f.單價
                        });

                        BindGrid();
                    }
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void btn修改_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    var item = GetSelectedItem();
                    if (item == null)
                    {
                        MessageBox.Show("尚未選擇雜項編號", "錯誤",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    W雜項單合約建立_細項 f =
                        new W雜項單合約建立_細項(1, item.雜項編號 + "," + item.單價);

                    bool? d = f.ShowDialog();
                    if (d == true)
                    {
                        item.單價 = f.單價;
                        BindGrid();
                    }
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void btn刪除_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    var item = GetSelectedItem();
                    if (item == null)
                    {
                        MessageBox.Show("尚未選擇雜項編號", "錯誤",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    MessageBoxResult dr = MessageBox.Show(
                        "確定要刪除雜項編號[" + item.雜項編號 + "]?",
                        "警告",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (dr == MessageBoxResult.Yes)
                    {
                        _items.Remove(item);
                        Refresh序號();
                    }
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void btn確認_Click(object sender, RoutedEventArgs e)
            {
                if (!btn確認.IsEnabled) return;
                btn確認.IsEnabled = false;

                bool success = true;

                try
                {
                    mysql.GetLocationTableLockKey();
                    mysql.Initialize();
                    mysql.SetTransType(SQLDB.TransactionType.Enabled);
                    mysql.BeginTransaction();

                    canceled = false;

                    if (cbo客戶編號.SelectedValue == null)
                    {
                        MessageBox.Show("尚未選擇客戶編號", "錯誤",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        canceled = true;
                        success = false;
                        goto LeaveSend;
                    }

                    if (_items.Count <= 0)
                    {
                        MessageBox.Show("尚未輸入雜項名稱與費用", "錯誤",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        canceled = true;
                        success = false;
                        goto LeaveSend;
                    }

                    if (!dt合約起始日.SelectedDate.HasValue || !dt合約結束日.SelectedDate.HasValue)
                    {
                        MessageBox.Show("尚未選擇合約日期", "錯誤",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        canceled = true;
                        success = false;
                        goto LeaveSend;
                    }

                    DateTime 起始日 = dt合約起始日.SelectedDate.Value.Date;
                    DateTime 結束日 = dt合約結束日.SelectedDate.Value.Date;

                    string 合約起始日 = 起始日.ToString("yyyy-MM-dd") + " 00:00:00";
                    string 合約結束日 = 結束日.ToString("yyyy-MM-dd") + " 23:59:59";

                    if (結束日 < 起始日)
                    {
                        MessageBox.Show("此合約迄需大於合約起!", "錯誤",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        canceled = true;
                        success = false;
                        goto LeaveSend;
                    }

                    using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                    {
                        string 客戶編號 = cbo客戶編號.SelectedValue.ToString();
                        string 客戶名 = db.Customers
                            .Where(s => s.客戶編號.Equals(客戶編號))
                            .Select(s => s.客戶名)
                            .FirstOrDefault();

                        合約單號 = txt雜項合約單號.Text.Trim();

                        DataTable dtTmp = mysql.GetMiscellaneousListContract("", 客戶編號);
                        for (int i = 0; i < dtTmp.Rows.Count; i++)
                        {
                            string _合約單號 = dtTmp.Rows[i]["合約單號"].ToString();
                            if (_合約單號.Equals(合約單號)) continue;

                            DateTime _合約起始日 = DateTime.Parse(dtTmp.Rows[i]["合約起始日"].ToString());
                            DateTime _合約結束日 = DateTime.Parse(dtTmp.Rows[i]["合約結束日"].ToString());

                            bool hasOverlap = !(
                                DateTime.Parse(合約起始日) > _合約結束日 ||
                                DateTime.Parse(合約結束日) < _合約起始日);

                            if (hasOverlap)
                            {
                                MessageBox.Show(
                                    "此合約起始日/迄與已存在合約單號[" + _合約單號 + "]重疊!",
                                    "錯誤",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                                canceled = true;
                                success = false;
                                goto LeaveSend;
                            }
                        }

                        string 業務人員 = txt業務人員.Text.Trim();
                        string 聯絡人 = txt聯絡人.Text.Trim();
                        string 聯絡人電話 = txt聯絡人電話.Text.Trim();
                        string 聯絡人地址 = txt聯絡人地址.Text.Trim();
                        string 備註 = txt備註.Text.Trim();

                        if (mode == 1)
                        {
                            mysql.DeleteMiscellaneousListContract(合約單號);
                            mysql.DeleteMiscellaneousListDetailsContract(合約單號);
                        }

                        mysql.InsertMiscellaneousListContract(
                            合約單號,
                            HelpFul_Enum.GetDescript(MIS_CONTRACT_STATUS.EDITED),
                            業務人員,
                            聯絡人,
                            聯絡人電話,
                            聯絡人地址,
                            客戶編號,
                            客戶名,
                            合約起始日,
                            合約結束日,
                            備註);

                        foreach (var item in _items)
                        {
                            mysql.insertMiscellaneousListDetailsContract(
                                合約單號,
                                客戶編號,
                                item.雜項編號,
                                item.雜項名稱,
                                item.單價);
                        }
                    }

                LeaveSend:
                    if (success)
                        mysql.CommitTransaction();
                    else
                        mysql.RollbackTransaction();

                    btn確認.IsEnabled = true;
                }
                catch (Exception ex)
                {
                    success = false;
                    mysql.RollbackTransaction();
                    LogWriter.ShowErrMsg(ex);
                }
                finally
                {
                    mysql.SetTransType(SQLDB.TransactionType.Disabled);
                    mysql.Finalize();
                    mysql.ReleaseLocationTableLockKey();
                    btn確認.IsEnabled = true;
                }

                if (success)
                {
                    if (mode == 1)
                        MessageBox.Show("修改成功", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    else
                        MessageBox.Show("創建成功", "通知", MessageBoxButton.OK, MessageBoxImage.Information);

                    DialogResult = true;
                }
            }

            private void btn取消_Click(object sender, RoutedEventArgs e)
            {
                canceled = false;
                Close();
            }

            private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
            {
                e.Cancel = canceled;
            }

            private void Window_Closed(object sender, EventArgs e)
            {
                檢查退還單號序號();
            }

            private void 檢查退還單號序號()
            {
                if (mysql.Check單號Exists(txt雜項合約單號.Text, RCMD.MIS_CONTRACT) == false)
                {
                    mysql.Rtrn單號序號(單號種類.MIS_CONTRACT, txt雜項合約單號.Text.Trim());
                }
            }
        }


    public class MiscContractDetailItem
    {
        public int 序號 { get; set; }
        public string 雜項編號 { get; set; }
        public string 雜項名稱 { get; set; }
        public decimal 單價 { get; set; }
    }
}