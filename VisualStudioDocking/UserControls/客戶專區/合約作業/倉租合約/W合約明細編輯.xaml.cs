using System;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;
namespace VisualStudioDocking.UserControls.客戶端作業
{
    /// <summary>
    /// Interaction logic for W合約明細編輯.xaml
    /// </summary>
    public partial class W合約明細編輯 : Window
    {
        public W合約明細編輯()
        {
            InitializeComponent();
        }
        SQLDB mysql = new SQLDB();

        DataTable dt合約明細 = null;
        int mode = 0; // 1: edit, 0: new
        string 合約編號 = "";
        string 合約名稱 = "";
        string 合約明細名稱 = "";
        string 修改前的合約明細名稱 = "";
        bool canceled = false;

        public W合約明細編輯(
            int mode = 0,
            string 合約編號 = "",
            string 合約名稱 = "",
            string 合約明細名稱 = "")
        {
            this.mode = mode;
            this.合約編號 = 合約編號;
            this.合約名稱 = 合約名稱;
            this.合約明細名稱 = 合約明細名稱;

            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                txt合約編號.IsReadOnly = true;
                txt合約名稱.IsReadOnly = true;

                Loading倉租計量單位();
                Loading入出庫計量單位();
                Loading倉租類型();
                Loading貨幣編號();

                if (mode == 1)
                {
                    dt合約明細 = mysql.GetContractListDetail(合約編號, 合約名稱, 合約明細名稱);

                    if (dt合約明細 == null || dt合約明細.Rows.Count <= 0)
                    {
                        MessageBox.Show("無此合約編號![" + 合約編號 + "],請重新整理!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    if (db.Materials.Where(s => s.合約編號.Equals(合約編號) && s.合約明細名稱.Equals(合約明細名稱)).Any())
                    {
                        txt倉租單價.IsReadOnly = true;
                        txt入庫單價.IsReadOnly = true;
                        txt出庫單價.IsReadOnly = true;
                        txt合約明細名稱.IsReadOnly = true;

                        MessageBox.Show("已有庫存物料使用過此合約 不可修改金額和名稱", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    txt備註.Text = dt合約明細.Rows[0]["備註"].ToString();
                    txt合約名稱.Text = dt合約明細.Rows[0]["合約名稱"].ToString();
                    txt倉租單價.Text = dt合約明細.Rows[0]["倉租單價"].ToString();
                    txt入庫單價.Text = dt合約明細.Rows[0]["入庫單價"].ToString();
                    txt出庫單價.Text = dt合約明細.Rows[0]["出庫單價"].ToString();
                    txt合約明細名稱.Text = dt合約明細.Rows[0]["合約明細名稱"].ToString();
                    txt合約明細描述.Text = dt合約明細.Rows[0]["合約明細描述"].ToString();
                    cbo倉租計量單位.Text = dt合約明細.Rows[0]["倉租計價單位"].ToString();
                    txt合約編號.Text = dt合約明細.Rows[0]["合約編號"].ToString();
                    cbo倉租類型.Text = dt合約明細.Rows[0]["倉租類型"].ToString();
                    cbo入出庫計量單位.Text = dt合約明細.Rows[0]["入出庫計價單位"].ToString();
                    cbo貨幣編號.Text = dt合約明細.Rows[0]["貨幣編號"].ToString();

                    修改前的合約明細名稱 = txt合約明細名稱.Text;
                }
                else
                {
                    txt合約編號.Text = 合約編號;
                    txt合約名稱.Text = 合約名稱;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading倉租計量單位()
        {
            cbo倉租計量單位.ItemsSource = new[] { "料品計價" };
            cbo倉租計量單位.SelectedIndex = 0;
        }

        private void Loading入出庫計量單位()
        {
            cbo入出庫計量單位.ItemsSource = new[] { "貨品計價" };
            cbo入出庫計量單位.SelectedIndex = 0;
        }

        private void Loading倉租類型()
        {
            // TODO: 若你原專案別處有固定資料來源，可改成資料庫/Enum
            cbo倉租類型.ItemsSource = new[] { "", "一般", "月租", "日租" };
            cbo倉租類型.SelectedIndex = 0;
        }

        private void Loading貨幣編號()
        {
            // TODO: 若你原專案別處有固定資料來源，可改成資料庫/Enum
            cbo貨幣編號.ItemsSource = new[] { "", "TWD", "USD", "JPY" };
            cbo貨幣編號.SelectedIndex = 0;
        }

        private void Decimal_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox == null)
            {
                e.Handled = true;
                return;
            }

            string newText = GetProposedText(textBox, e.Text);
            e.Handled = !Regex.IsMatch(newText, @"^\d*(\.\d{0,2})?$");
        }

        private string GetProposedText(TextBox textBox, string input)
        {
            string realText = textBox.Text ?? string.Empty;
            int start = textBox.SelectionStart;
            int length = textBox.SelectionLength;

            if (length > 0)
                realText = realText.Remove(start, length);

            realText = realText.Insert(start, input);
            return realText;
        }

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;
            if (!btn確認.IsEnabled) return;
            btn確認.IsEnabled = false;

            try
            {
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                string 備註 = txt備註.Text;
                string 合約名稱Local = txt合約名稱.Text;
                decimal 倉租單價 = 0;
                decimal 入庫單價 = 0;
                decimal 出庫單價 = 0;
                string 合約明細名稱Local = txt合約明細名稱.Text;
                string 合約明細描述 = txt合約明細描述.Text;
                string 倉租計量單位 = cbo倉租計量單位.Text;
                string 合約編號Local = txt合約編號.Text;
                string 倉租類型 = cbo倉租類型.Text;
                string 入出庫計量單位 = cbo入出庫計量單位.Text;
                string 貨幣編號 = cbo貨幣編號.Text;

                if (string.IsNullOrEmpty(txt合約編號.Text) ||
                    string.IsNullOrEmpty(txt合約名稱.Text) ||
                    string.IsNullOrEmpty(txt合約明細名稱.Text))
                {
                    MessageBox.Show("合約編號/合約名稱/合約明細名稱為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    goto LeaveSend;
                }

                if (!decimal.TryParse(txt倉租單價.Text, out 倉租單價))
                {
                    MessageBox.Show("倉租單價非正確數字", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    goto LeaveSend;
                }

                if (!decimal.TryParse(txt入庫單價.Text, out 入庫單價))
                {
                    MessageBox.Show("入庫單價非正確數字", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    goto LeaveSend;
                }

                if (!decimal.TryParse(txt出庫單價.Text, out 出庫單價))
                {
                    MessageBox.Show("出庫單價非正確數字", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    goto LeaveSend;
                }

                if (倉租單價 < 0)
                {
                    MessageBox.Show("倉租單價需>=0", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    goto LeaveSend;
                }

                if (入庫單價 < 0)
                {
                    MessageBox.Show("入庫單價需>=0", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    goto LeaveSend;
                }

                if (出庫單價 < 0)
                {
                    MessageBox.Show("出庫單價需>=0", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    canceled = true;
                    goto LeaveSend;
                }

                if (mode == 0)
                {
                    if (mysql.GetContractListDetail(合約編號Local, 合約名稱Local, 合約明細名稱Local).Rows.Count > 0)
                    {
                        MessageBox.Show("此合約明細名稱已存在!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        canceled = true;
                        goto LeaveSend;
                    }

                    mysql.InsertContractListDetail(
                        合約編號Local,
                        合約名稱Local,
                        合約明細名稱Local,
                        合約明細描述,
                        倉租單價,
                        倉租計量單位,
                        倉租類型,
                        入庫單價,
                        出庫單價,
                        入出庫計量單位,
                        貨幣編號,
                        備註);
                    this.DialogResult = true;
                    MessageBox.Show("新增成功!", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close(); 
                }
                else
                {
                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    if (修改前的合約明細名稱.Equals(合約明細名稱Local))
                    {
                        ContractListDetail details = db.ContractListDetails
                            .Where(s => s.合約編號.Equals(合約編號Local) && s.合約明細名稱.Equals(修改前的合約明細名稱))
                            .FirstOrDefault();

                        details.合約明細名稱 = 合約明細名稱Local;
                        details.合約明細描述 = 合約明細描述;
                        details.倉租單價 = (double)倉租單價;
                        details.倉租計價單位 = 倉租計量單位;
                        details.倉租類型 = 倉租類型;
                        details.入庫單價 = (double)入庫單價;
                        details.出庫單價 = (double)出庫單價;
                        details.入出庫計價單位 = 入出庫計量單位;
                        details.貨幣編號 = 貨幣編號;
                        details.備註 = 備註;

                        var goods = db.ContractGoods
                            .Where(s => s.合約編號.Equals(合約編號Local) && s.合約明細名稱.Equals(修改前的合約明細名稱))
                            .ToList();

                        foreach (var g in goods)
                            g.合約明細名稱 = 合約明細名稱Local;

                        db.SaveChanges(); this.DialogResult = true;
                        MessageBox.Show("修改成功!", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                        this.Close();
                    }
                    else
                    {
                        string 已撤銷 = HelpFul_Enum.GetDescript(STOCK_STATUS.REVOKED);

                        if (db.StockInListPalletHistories.Where(s => s.合約明細名稱.Equals(修改前的合約明細名稱) && s.狀態.Equals(已撤銷) == false).Any())
                        {
                            MessageBox.Show("無使用過此合約明細才可修改合約明細名稱, 此合約明細已有使用紀錄, 請用換約", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                            canceled = true;
                            goto LeaveSend;
                        }

                        if (db.StockInListPallets.Where(s => s.合約明細名稱.Equals(修改前的合約明細名稱) && s.狀態.Equals(已撤銷) == false).Any())
                        {
                            MessageBox.Show("無使用過此合約明細才可修改合約明細名稱, 此合約明細已有使用紀錄, 請用換約", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                            canceled = true;
                            goto LeaveSend;
                        }

                        ContractListDetail details = db.ContractListDetails
                            .Where(s => s.合約編號.Equals(合約編號Local) && s.合約明細名稱.Equals(修改前的合約明細名稱))
                            .FirstOrDefault();

                        ContractListDetail cloned_details = MyClone.Clone(details);
                        cloned_details.合約明細名稱 = 合約明細名稱Local;
                        cloned_details.合約明細描述 = 合約明細描述;
                        cloned_details.倉租單價 = (double)倉租單價;
                        cloned_details.倉租計價單位 = 倉租計量單位;
                        cloned_details.倉租類型 = 倉租類型;
                        cloned_details.入庫單價 = (double)入庫單價;
                        cloned_details.出庫單價 = (double)出庫單價;
                        cloned_details.入出庫計價單位 = 入出庫計量單位;
                        cloned_details.貨幣編號 = 貨幣編號;
                        cloned_details.備註 = 備註;

                        var goods = db.ContractGoods
                            .Where(s => s.合約編號.Equals(合約編號Local) && s.合約明細名稱.Equals(修改前的合約明細名稱))
                            .ToList();

                        var cloned_goods = goods.Select(g =>
                        {
                            var cloned = MyClone.Clone(g);
                            cloned.合約明細名稱 = 合約明細名稱Local;
                            return cloned;
                        }).ToList();

                        db.ContractGoods.RemoveRange(goods);
                        db.ContractGoods.AddRange(cloned_goods);
                        db.ContractListDetails.Remove(details);
                        db.ContractListDetails.Add(cloned_details);

                        db.SaveChanges(); this.DialogResult = true;
                        MessageBox.Show("修改成功!", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                        this.Close();
                    }
                }

            LeaveSend:
                mysql.CommitTransaction();
                btn確認.IsEnabled = true;
            }
            catch (Exception ex)
            {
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
}
