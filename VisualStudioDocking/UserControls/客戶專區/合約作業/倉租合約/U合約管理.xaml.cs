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
    /// Interaction logic for UC_客戶端_合約管理.xaml
    /// </summary>
    public partial class U合約管理 : UserControl
    {
        SQLDB mysql = new SQLDB();

        DataTable dt合約列表 = null;
        DataTable dt合約明細列表 = null;
        DataTable dt合約物品列表 = null;
        DataTable dt客戶名 = null;

        String 所選客戶編號 = "";
        String 所選合約編號 = "";
        String 所選合約明細名稱 = "";
        //int mode = 0; //0 : 編輯中  1:目前合約  2:歷史清單
        CONTRACT_STATUS a;
        public U合約管理(PaneViewModel pane)
        {
            if (pane.Header.Contains("新建合約"))
            {
                a = CONTRACT_STATUS.EDITED; 
                 
            }
            else if (pane.Header.Contains("合約管理"))
            {
                a = CONTRACT_STATUS.CREATED;

            }
            else if (pane.Header.Contains("合約歷史"))
            {
                a = CONTRACT_STATUS.FINISHED;
            }

            
            InitializeComponent();
            Loaded += frm合約管理_Load;
        }

        private void frm合約管理_Load(object sender, RoutedEventArgs e)
        {
            try
            {
                Loading客戶名();

                if (a == CONTRACT_STATUS.EDITED)
                {
                    cbo狀態.Visibility = Visibility.Collapsed;

                    UpdateGridView合約列表();
                    btm新增合約.IsEnabled = true;
                    btn新增合約明細列表.IsEnabled = true;
                    btn新增商品.IsEnabled = true;
                    btn執行合約.IsEnabled = true;
                    btn修改合約.IsEnabled = false;
                     
                }
                else if (a == CONTRACT_STATUS.CREATED)
                {
                    Loading狀態();
                    UpdateGridView合約列表();
                    btm新增合約.IsEnabled = false;
                    btn新增合約明細列表.IsEnabled = false;
                    btn新增商品.IsEnabled = false;
                    btn執行合約.IsEnabled = false;
                     
                }
                else
                {
                    Loading狀態();
                    UpdateGridView合約列表();
                    btm新增合約.IsEnabled = false;
                    btn新增合約明細列表.IsEnabled = false;
                    btn新增商品.IsEnabled = false;
                    btn執行合約.IsEnabled = false;
                    btn修改合約.IsEnabled = false;
                     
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

        private void Loading狀態()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Values", typeof(string));

            dataTable.Rows.Add(HelpFul_Enum.GetDescript(CONTRACT_STATUS.EDITED));
            dataTable.Rows.Add(HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED));
            dataTable.Rows.Add(HelpFul_Enum.GetDescript(CONTRACT_STATUS.FINISHED));

            cbo狀態.ItemsSource = dataTable.DefaultView;
        }

        private void UpdateGridView合約列表()
        {
            try
            {
                string 客戶編號 = "";
                var drv = cbo客戶編號.SelectedItem as DataRowView;
                if (drv != null)
                    客戶編號 = drv["客戶編號"].ToString();

                dt合約列表 = mysql.GetContractList("", 客戶編號, HelpFul_Enum.GetDescript(a));
                grid合約列表.ItemsSource = dt合約列表.DefaultView;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void UpdateGridView合約明細列表()
        {
            try
            {
                var row = grid合約列表.SelectedItem as DataRowView;
                if (row == null)
                {
                    grid合約明細列表.ItemsSource = null;
                    return;
                }

                所選合約編號 = row["合約編號"].ToString();
                所選客戶編號 = row["客戶編號"].ToString();

                dt合約明細列表 = mysql.GetContractListDetail(所選合約編號);
                grid合約明細列表.ItemsSource = dt合約明細列表.DefaultView;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void UpdateGridView合約商品()
        {
            try
            {
                var contractRow = grid合約列表.SelectedItem as DataRowView;
                var detailRow = grid合約明細列表.SelectedItem as DataRowView;

                if (contractRow == null || detailRow == null)
                {
                    grid合約物品列表.ItemsSource = null;
                    return;
                }

                所選合約編號 = contractRow["合約編號"].ToString();
                所選客戶編號 = contractRow["客戶編號"].ToString();
                所選合約明細名稱 = detailRow["合約明細名稱"].ToString();
                string 合約狀態 = contractRow["合約狀態"].ToString();

                dt合約物品列表 = mysql.GetContractGoods(合約狀態, 所選客戶編號, 所選合約編號, "", 所選合約明細名稱);
                grid合約物品列表.ItemsSource = dt合約物品列表.DefaultView;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void grid合約列表_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (grid合約列表.SelectedItem == null) return;
                UpdateGridView合約明細列表();
                UpdateGridView合約商品();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void grid合約明細列表_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var row = grid合約明細列表.SelectedItem as DataRowView;
                if (row == null) return;
                if (row["合約明細名稱"] == DBNull.Value) return;

                所選合約明細名稱 = row["合約明細名稱"].ToString();
                UpdateGridView合約商品();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void grid合約列表_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            try
            {
                var rowView = e.Row.Item as DataRowView;
                if (rowView == null) return;
                if (!rowView.Row.Table.Columns.Contains("合約結束日")) return;
                if (rowView["合約結束日"] == DBNull.Value) return;

                DateTime 合約結束日 = Convert.ToDateTime(rowView["合約結束日"]);
                int days = (合約結束日 - DateTime.Now).Days;

                if (days <= 7 && days >= 0)
                {
                    e.Row.Background = Brushes.Pink;
                    e.Row.Foreground = Brushes.Black;
                }
            }
            catch
            {
            }
        }

        private void btn合約修改_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var btn = sender as Button;
                var row = btn?.Tag as DataRowView;
                if (row == null) return;

                string 合約編號 = row["合約編號"].ToString();

                W合約編輯 f = new W合約編輯(1, 合約編號);
                bool? dr = f.ShowDialog();
                if (dr == true)
                {
                    UpdateGridView合約列表();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn合約刪除_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var btn = sender as Button;
                var row = btn?.Tag as DataRowView;
                if (row == null) return;

                string 合約編號 = row["合約編號"].ToString();

                var dr = MessageBox.Show($"確認刪除此合約編號? [{合約編號}]", "警告!", MessageBoxButton.OKCancel, MessageBoxImage.Question);
                if (dr == MessageBoxResult.OK)
                {
                    mysql.DeleteContractList(合約編號);
                    mysql.DeleteContractListDetail(合約編號);
                    mysql.DeleteContractGoods("", 合約編號);

                    MessageBox.Show($"刪除 [{合約編號}] 成功!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                    UpdateGridView合約列表();
                    UpdateGridView合約明細列表();
                    UpdateGridView合約商品();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
        private void DataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
        private void btn明細修改_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var btn = sender as Button;
                var row = btn?.Tag as DataRowView;
                if (row == null) return;

                string 合約編號 = row["合約編號"].ToString();
                string 合約名稱 = row["合約名稱"].ToString();
                string 合約明細名稱 = row["合約明細名稱"].ToString();

                W合約明細編輯 f = new W合約明細編輯(1, 合約編號, 合約名稱, 合約明細名稱);
                bool? dr = f.ShowDialog();
                if (dr == true)
                {
                    UpdateGridView合約明細列表();
                    UpdateGridView合約商品();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn明細刪除_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var btn = sender as Button;
                var row = btn?.Tag as DataRowView;
                if (row == null) return;

                string 合約編號 = row["合約編號"].ToString();
                string 合約名稱 = row["合約名稱"].ToString();
                string 合約明細名稱 = row["合約明細名稱"].ToString();

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                if (db.Materials.Where(s => s.合約編號.Equals(合約編號) && s.合約明細名稱.Equals(合約明細名稱)).Any())
                {
                    MessageBox.Show("已有庫存物料使用過此合約 不可刪除此合約明細", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var dr = MessageBox.Show($"確認刪除此合約明細? [{合約明細名稱}]", "警告!", MessageBoxButton.OKCancel, MessageBoxImage.Question);
                if (dr == MessageBoxResult.OK)
                {
                    mysql.DeleteContractListDetail(合約編號, 合約名稱, 合約明細名稱);
                    mysql.DeleteContractGoods("", 合約編號, 合約明細名稱);

                    MessageBox.Show($"刪除合約明細名稱 [{合約明細名稱}] 成功!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                    UpdateGridView合約明細列表();
                    UpdateGridView合約商品();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn商品修改_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var btn = sender as Button;
                var row = btn?.Tag as DataRowView;
                if (row == null) return;

                string 客戶編號 = row["客戶編號"].ToString();
                string 合約編號 = row["合約編號"].ToString();
                string 合約名稱 = row["合約名稱"].ToString();
                string 合約明細名稱 = row["合約明細名稱"].ToString();

                W合約貨品編輯 f = new W合約貨品編輯(1, 客戶編號, 合約編號, 合約名稱, 合約明細名稱);
                bool? dr = f.ShowDialog();
                if (dr == true)
                {
                    UpdateGridView合約商品();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btm新增合約_Click(object sender, RoutedEventArgs e)
        {
            W合約編輯 f = new W合約編輯();
            bool? dr = f.ShowDialog();
            if (dr == true)
            {
                UpdateGridView合約列表();
                UpdateGridView合約明細列表();
                UpdateGridView合約商品();
            }
        }

        private void btn新增合約明細列表_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var row = grid合約列表.SelectedItem as DataRowView;
                if (row == null) return;

                string 合約編號 = row["合約編號"].ToString();
                string 合約名稱 = row["合約名稱"].ToString();

                W合約明細編輯 f = new W合約明細編輯(0, 合約編號, 合約名稱);
                bool? dr = f.ShowDialog();
                if (dr == true)
                {
                    UpdateGridView合約明細列表();
                    UpdateGridView合約商品();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn新增商品_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var contractRow = grid合約列表.SelectedItem as DataRowView;
                var detailRow = grid合約明細列表.SelectedItem as DataRowView;

                if (contractRow == null)
                {
                    MessageBox.Show("請先選取合約列表資料！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (detailRow == null)
                {
                    MessageBox.Show("請先選取合約明細資料！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string 合約編號 = detailRow["合約編號"].ToString();
                string 合約名稱 = detailRow["合約名稱"].ToString();
                string 合約明細名稱 = detailRow["合約明細名稱"].ToString();
                string 客戶編號 = contractRow["客戶編號"].ToString();

                W合約貨品編輯 f = new W合約貨品編輯(0, 客戶編號, 合約編號, 合約名稱, 合約明細名稱);
                bool? dr = f.ShowDialog();
                if (dr == true)
                {
                    UpdateGridView合約商品();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn執行合約_Click(object sender, RoutedEventArgs e)
        {
            if (grid合約列表.SelectedItem == null)
            {
                MessageBox.Show("需選取欲執行的合約!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var row = grid合約列表.SelectedItem as DataRowView;
            if (row == null) return;

            string 合約編號 = row["合約編號"].ToString();
            string 編輯中 = HelpFul_Enum.GetDescript(CONTRACT_STATUS.EDITED);

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            var contractdetails = db.ContractListDetails.Where(s => s.合約編號.Equals(合約編號)).ToList(); 

            if (contractdetails.Count<=0)
            {
                MessageBox.Show("尚無合約明細!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            foreach(var v in contractdetails)
            {
                if (db.ContractGoods.Where(s=>s.合約編號.Equals(合約編號) && s.合約明細名稱.Equals(v.合約明細名稱)).Count() <=0)
                {
                    MessageBox.Show("[" + v.合約明細名稱 + "]尚無合約物品!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
            }

            //if (grid合約明細列表.Items.Count <= 0)
            //{
            //    MessageBox.Show("尚無合約明細!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
            //    return;
            //}

            //if (grid合約物品列表.Items.Count <= 0)
            //{
            //    MessageBox.Show("尚無合約物品!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
            //    return;
            //}
            var result = db.ContractLists.Where(s => s.合約編號.Equals(合約編號) && s.合約狀態.Equals(編輯中)).FirstOrDefault();
            if (result == null)
            {
                MessageBox.Show($"此合約 [{合約編號}] 已不存在或非編輯中,請重新整理!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            try
            {
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                 
             

                var dr = MessageBox.Show($"確定欲執行合約 [{合約編號}] ?", "通知!", MessageBoxButton.OKCancel, MessageBoxImage.Information);
                if (dr == MessageBoxResult.OK)
                {
                    mysql.UpdateContractList狀態(合約編號, HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED));
                    UpdateGridView合約列表();
                    UpdateGridView合約明細列表();
                    UpdateGridView合約商品();
                }

                mysql.CommitTransaction();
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
            UpdateGridView合約列表();
            UpdateGridView合約明細列表();
            UpdateGridView合約商品();
        }

        private void btn過濾_Click(object sender, RoutedEventArgs e)
        {
            UpdateGridView合約列表();
            UpdateGridView合約明細列表();
            UpdateGridView合約商品();
        }

        private void btn修改合約_Click(object sender, RoutedEventArgs e)
        {
            if (grid合約列表.SelectedItem == null)
            {
                MessageBox.Show("需選取欲修改的合約!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var row = grid合約列表.SelectedItem as DataRowView;
                if (row == null) return;

                string 合約編號 = row["合約編號"].ToString();
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                string 已創建 = HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED);
                var result = db.ContractLists.Where(s => s.合約編號.Equals(合約編號)).FirstOrDefault();

                if (result == null)
                {
                    MessageBox.Show($"此合約 [{合約編號}] 已不存在!請重新整理!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else if (result.合約狀態.Equals(已創建) == false)
                {
                    MessageBox.Show($"此合約 [{合約編號}] 狀態='{result.合約狀態}'!請重新整理!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                result.合約狀態 = HelpFul_Enum.GetDescript(CONTRACT_STATUS.EDITED);
                db.SaveChanges();

                UpdateGridView合約列表();
                UpdateGridView合約明細列表();
                UpdateGridView合約商品();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn刪除合約_Click(object sender, RoutedEventArgs e)
        {
            // 沒有用過的合約 直接刪除
            if (grid合約列表.SelectedItem == null)
            {
                MessageBox.Show("需選取欲刪除的合約!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                string 合約編號 = string.Empty;

                if (grid合約列表.SelectedItem is DataRowView rowView)
                {
                    合約編號 = rowView["合約編號"]?.ToString();
                }
                else if (grid合約列表.SelectedItem is ContractList selectedContract)
                {
                    合約編號 = selectedContract.合約編號;
                }

                if (string.IsNullOrWhiteSpace(合約編號))
                {
                    MessageBox.Show("找不到合約編號!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                MessageBoxResult dr = MessageBox.Show(
                    $"確認欲刪除此合約編號=[{合約編號}]?",
                    "警告!",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Warning);

                if (dr == MessageBoxResult.Cancel)
                    return;

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    var contract = db.ContractLists.FirstOrDefault(s => s.合約編號 == 合約編號);

                    if (contract == null)
                    {
                        MessageBox.Show($"此合約[{合約編號}]已不存在!請重新整理!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    if (contract.合約狀態 == "已廢止")
                    {
                        MessageBox.Show($"此合約[{合約編號}]已廢止!請重新整理!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    if (db.Materials.Any(s => s.合約編號 == 合約編號))
                    {
                        MessageBox.Show($"此合約[{合約編號}]已使用過!不可刪除,只能終止", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    if (db.MaterialsTransfers.Any(s => s.新合約編號 == 合約編號))
                    {
                        MessageBox.Show($"此合約[{合約編號}]有設定庫存移轉!不可刪除", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    if (db.ContractGoodsTransfers.Any(s => s.新合約編號 == 合約編號 || s.舊合約編號 == 合約編號))
                    {
                        MessageBox.Show($"此合約[{合約編號}]有設定合約移轉!不可刪除", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    var details = db.ContractListDetails.Where(s => s.合約編號 == 合約編號).ToList();
                    var goods = db.ContractGoods.Where(s => s.合約編號 == 合約編號).ToList();

                    db.ContractListDetails.RemoveRange(details);
                    db.ContractGoods.RemoveRange(goods);
                    db.ContractLists.Remove(contract);

                    db.SaveChanges();
                }

                UpdateGridView合約列表();
                UpdateGridView合約明細列表();
                UpdateGridView合約商品();

                MessageBox.Show("合約刪除成功!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn複製合約_Click(object sender, RoutedEventArgs e)
        {
            if (grid合約列表.SelectedItem == null)
            {
                System.Windows.MessageBox.Show("需選取欲複製的合約!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                string 合約編號 = string.Empty;

                // 如果 DataGrid 綁的是 DataTable / DefaultView
                if (grid合約列表.SelectedItem is DataRowView rowView)
                {
                    合約編號 = rowView["合約編號"]?.ToString();
                }
                // 如果 DataGrid 綁的是實體類別 List<ContractList>
                else if (grid合約列表.SelectedItem is ContractList selectedContract)
                {
                    合約編號 = selectedContract.合約編號;
                }

                if (string.IsNullOrWhiteSpace(合約編號))
                {
                    MessageBox.Show("找不到合約編號!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var result = MessageBox.Show(
                    $"確認欲複製此合約編號=[{合約編號}]?",
                    "警告!",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.OK)
                    return;

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    ContractList c = db.ContractLists
                                       .Where(s => s.合約編號 == 合約編號)
                                       .FirstOrDefault();

                    if (c == null)
                    {
                        MessageBox.Show($"此合約[{合約編號}]已不存在!請重新整理!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    ContractList cloned = MyClone.Clone(c);
                    cloned.合約編號 = "複製-" + c.合約編號 + DateTime.Now.ToString("-yyyy.MM.dd.HH.mm");
                    db.ContractLists.Add(cloned);

                    List<ContractListDetail> details = db.ContractListDetails
                                                         .Where(s => s.合約編號 == 合約編號)
                                                         .ToList();

                    List<ContractListDetail> cloned_details = new List<ContractListDetail>();
                    foreach (ContractListDetail d in details)
                    {
                        ContractListDetail cloned_d = MyClone.Clone(d);
                        cloned_d.合約編號 = cloned.合約編號;
                        cloned_details.Add(cloned_d);
                    }
                    db.ContractListDetails.AddRange(cloned_details);

                    List<ContractGood> goods = db.ContractGoods
                                                 .Where(s => s.合約編號 == 合約編號)
                                                 .ToList();

                    List<ContractGood> cloned_goods = new List<ContractGood>();
                    foreach (ContractGood g in goods)
                    {
                        ContractGood cloned_g = MyClone.Clone(g);
                        cloned_g.合約編號 = cloned.合約編號;
                        cloned_goods.Add(cloned_g);
                    }
                    db.ContractGoods.AddRange(cloned_goods);

                    db.SaveChanges();
                }

                UpdateGridView合約列表();
                UpdateGridView合約明細列表();
                UpdateGridView合約商品();

                MessageBox.Show("合約複製成功!", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }


    }
}
