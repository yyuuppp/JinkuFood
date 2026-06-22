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
    /// Interaction logic for U雜項單合約管理.xaml
    /// </summary>
    public partial class U雜項單合約管理 : UserControl
    {


        SQLDB mysql = new SQLDB();
        //int mode = 0; // 0:Tmp(edited) 1:normal(已創建) 2:history(已撤銷)

        DataTable dt客戶名 = null;
        DataTable dt所有雜項單 = null;
        private void DataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
        public U雜項單合約管理()//int mode)
        {
            //this.mode = mode;
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Loading客戶名();

                UpdateGrid雜項單列表();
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

        private void SubscribeNotification(W雜項單合約建立 f)
        {
            f.OnTrxStatusUpdated += new W雜項單合約建立.TrxStatusUpdateHandler(delegate ()
            {
                try
                {
                    Dispatcher.Invoke(() =>
                    {
                        UpdateGrid雜項單列表();
                        UpdateGrid雜項合約子項目();
                    });
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            });
        }

        private void UpdateGrid雜項單列表()
        {
            string 客戶編號 = cbo客戶編號.SelectedValue == null ? "" : cbo客戶編號.SelectedValue.ToString();

            dt所有雜項單 = mysql.GetMiscellaneousListContract("", 客戶編號);
            grid雜項單列表.ItemsSource = dt所有雜項單.DefaultView;

            FormatMainGridColumns();
        }

        private void FormatMainGridColumns()
        {
            //foreach (var column in grid雜項單列表.Columns)
            //{
            //    column.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
            //}

            if (grid雜項單列表.Columns.Count > 0)
            {
                foreach (var col in grid雜項單列表.Columns)
                {
                    if (col is DataGridTextColumn textCol)
                    {
                        if (textCol.Header != null)
                        {
                            string header = textCol.Header.ToString();
                            if (header == "合約起始日" || header == "合約結束日")
                            {
                                textCol.Binding = new System.Windows.Data.Binding(header)
                                {
                                    StringFormat = "yyyy/MM/dd"
                                };
                            }
                        }
                    }
                }
            }
        }

        private void UpdateGrid雜項合約子項目()
        {
            if (grid雜項單列表.SelectedItem == null)
            {
                grid雜項單內容.ItemsSource = null;
                return;
            }

            DataRowView row = grid雜項單列表.SelectedItem as DataRowView;
            if (row == null)
            {
                grid雜項單內容.ItemsSource = null;
                return;
            }

            string 合約單號 = row["合約單號"].ToString();
            DataTable dt雜項單內容 = mysql.GetMiscellaneousListDetailsContract(合約單號);
            grid雜項單內容.ItemsSource = dt雜項單內容.DefaultView;

            foreach (var column in grid雜項單內容.Columns)
            {
                column.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
            }
        }

        private void grid雜項單列表_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                UpdateGrid雜項合約子項目();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private DataRowView GetSelectedContractRow()
        {
            return grid雜項單列表.SelectedItem as DataRowView;
        }

        private void btm建立雜項單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                W雜項單合約建立 f = new W雜項單合約建立();
                // SubscribeNotification(f);
                bool? dr = f.ShowDialog();

                if (dr == true)
                {
                    UpdateGrid雜項單列表();
                    UpdateGrid雜項合約子項目();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn修改雜項單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataRowView row = GetSelectedContractRow();
                if (row == null)
                {
                    MessageBox.Show("尚未選擇欲修改的雜項單合約!", "錯誤",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string 合約單號 = row["合約單號"].ToString();

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    MiscellaneousListContract c = db.MiscellaneousListContracts
                        .Where(s => s.合約單號.Equals(合約單號))
                        .FirstOrDefault();

                    if (c != null)
                    {
                        c.狀態 = HelpFul_Enum.GetDescript(MIS_CONTRACT_STATUS.EDITED);
                        db.SaveChanges();
                    }
                }

                W雜項單合約建立 f = new W雜項單合約建立(1, 合約單號);
                // SubscribeNotification(f);
                bool? dr = f.ShowDialog();

                if (dr == true)
                {
                    UpdateGrid雜項單列表();
                    UpdateGrid雜項合約子項目();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn刪除雜項單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataRowView row = GetSelectedContractRow();
                if (row == null)
                {
                    MessageBox.Show("尚未選擇欲刪除的雜項單合約!", "錯誤",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string 合約單號 = row["合約單號"].ToString();

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    if (db.MiscellaneousListOrders.Where(s => s.雜項合約單號.Equals(合約單號)).Any())
                    {
                        MessageBox.Show("此雜項合約已使用過 不可刪除!", "警告!",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    MessageBoxResult dr = MessageBox.Show(
                        "確定要刪除雜項合約單號[" + 合約單號 + "]?",
                        "警告!",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (dr == MessageBoxResult.Yes)
                    {
                        var result = db.MiscellaneousListContracts
                            .Where(s => s.合約單號.Equals(合約單號))
                            .ToList();
                        db.MiscellaneousListContracts.RemoveRange(result);

                        var result2 = db.MiscellaneousListDetailsContracts
                            .Where(s => s.合約單號.Equals(合約單號))
                            .ToList();
                        db.MiscellaneousListDetailsContracts.RemoveRange(result2);

                        db.SaveChanges();

                        UpdateGrid雜項單列表();
                        UpdateGrid雜項合約子項目();
                    }
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn執行_Click(object sender, RoutedEventArgs e)
        {
            DataRowView row = GetSelectedContractRow();
            if (row == null)
            {
                MessageBox.Show("尚未選擇欲執行的雜項單!", "錯誤",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string 狀態 = row["狀態"].ToString();

            if (狀態.Equals(HelpFul_Enum.GetDescript(MIS_CONTRACT_STATUS.CREATED)))
            {
                MessageBox.Show("此合約已執行!", "錯誤",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            bool success = true;

            try
            {
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                string 合約單號 = row["合約單號"].ToString();
                string 客戶編號 = row["客戶編號"].ToString();

                DateTime 合約起始日 = DateTime.Parse(row["合約起始日"].ToString());
                DateTime 合約結束日 = DateTime.Parse(row["合約結束日"].ToString());

                MessageBoxResult dr = MessageBox.Show(
                    "確定要執行雜項合約單號[" + 合約單號 + "]?",
                    "警告!",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (dr != MessageBoxResult.Yes)
                {
                    success = false;
                    goto LeaveSend;
                }

                DataTable dtTmp = mysql.GetMiscellaneousListContract(
                    "",
                    客戶編號,
                    HelpFul_Enum.GetDescript(MIS_CONTRACT_STATUS.CREATED));

                for (int i = 0; i < dtTmp.Rows.Count; i++)
                {
                    string _合約單號 = dtTmp.Rows[i]["合約單號"].ToString();
                    DateTime _合約起始日 = DateTime.Parse(dtTmp.Rows[i]["合約起始日"].ToString());
                    DateTime _合約結束日 = DateTime.Parse(dtTmp.Rows[i]["合約結束日"].ToString());

                    bool hasOverlap = !(合約起始日 > _合約結束日 || 合約結束日 < _合約起始日);
                    if (hasOverlap)
                    {
                        MessageBox.Show("此合約起始日/迄與已存在雜項合約單重疊!", "錯誤",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        success = false;
                        goto LeaveSend;
                    }
                }

                mysql.UpdateMiscellaneousListContract狀態(
                    合約單號,
                    HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED));

                UpdateGrid雜項單列表();
                UpdateGrid雜項合約子項目();

            LeaveSend:
                if (success)
                    mysql.CommitTransaction();
                else
                    mysql.RollbackTransaction();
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
            }
        }

        private void btn重新整理_Click(object sender, RoutedEventArgs e)
        {
            UpdateGrid雜項單列表();
            UpdateGrid雜項合約子項目();
        }

        private void btn複製合約_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataRowView row = GetSelectedContractRow();
                if (row == null)
                {
                    MessageBox.Show("尚未選擇欲複製編輯的雜項合約!", "錯誤",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    string 合約單號 = row["合約單號"].ToString();

                    MessageBoxResult dr = MessageBox.Show(
                        "確定要複製雜項合約單號[" + 合約單號 + "]?",
                        "警告!",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (dr != MessageBoxResult.Yes)
                        return;

                    DataTable dtTmp = mysql.GetMiscellaneousListContract(合約單號);
                    if (dtTmp.Rows.Count <= 0)
                    {
                        MessageBox.Show("此雜項合約已不存在!", "錯誤",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    MiscellaneousListContract c = db.MiscellaneousListContracts
                        .Where(s => s.合約單號.Equals(合約單號))
                        .FirstOrDefault();

                    if (c == null)
                    {
                        MessageBox.Show("此雜項合約已不存在!", "錯誤",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    MiscellaneousListContract cloned = MyClone.Clone(c);
                    cloned.合約單號 = mysql.Get單號序號(單號種類.MIS_CONTRACT);

                    MiscellaneousListContract 最後一個合約 = db.MiscellaneousListContracts
                        .Where(s => s.客戶編號.Equals(c.客戶編號))
                        .OrderByDescending(s => s.合約結束日)
                        .FirstOrDefault();

                    if (最後一個合約 != null && 最後一個合約.合約結束日 != null)
                    {
                        cloned.合約起始日 = ((DateTime)最後一個合約.合約結束日).AddDays(1);
                        cloned.合約結束日 = ((DateTime)最後一個合約.合約結束日).AddDays(2);
                    }

                    db.MiscellaneousListContracts.Add(cloned);

                    var list = db.MiscellaneousListDetailsContracts
                        .Where(s => s.合約單號.Equals(合約單號))
                        .ToList();

                    foreach (MiscellaneousListDetailsContract m in list)
                    {
                        MiscellaneousListDetailsContract a = MyClone.Clone(m);
                        a.合約單號 = cloned.合約單號;
                        db.MiscellaneousListDetailsContracts.Add(a);
                    }

                    db.SaveChanges();

                    UpdateGrid雜項單列表();
                    UpdateGrid雜項合約子項目();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn過濾_Click(object sender, RoutedEventArgs e)
        {
            UpdateGrid雜項單列表();
            UpdateGrid雜項合約子項目();
        }
    }
}
