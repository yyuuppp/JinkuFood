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
using System.Collections;
using System.Linq;
namespace VisualStudioDocking.UserControls.客戶端作業
{
    /// <summary>
    /// Interaction logic for W合約貨品編輯.xaml
    /// </summary>
    public partial class W合約貨品編輯 : Window
    {
       

        SQLDB mysql = new SQLDB();
        int mode = 0;
        string 合約編號 = "";
        string 合約名稱 = "";
        string 合約明細名稱 = "";
        string 客戶編號 = "";

        DataTable dt商品 = null;

        Dictionary<string, string> dic未綁定商品 = new Dictionary<string, string>();
        Dictionary<string, string> dic已綁定商品 = new Dictionary<string, string>();

        private ObservableCollection<MaterialItem> 未綁定貨品 = new ObservableCollection<MaterialItem>();
        private ObservableCollection<MaterialItem> 已綁定貨品 = new ObservableCollection<MaterialItem>();

        public W合約貨品編輯(
            int mode = 0,
            string 客戶編號 = "",
            string 合約編號 = "",
            string 合約名稱 = "",
            string 合約明細名稱 = "")
        {
            this.mode = mode;
            this.客戶編號 = 客戶編號;
            this.合約編號 = 合約編號;
            this.合約名稱 = 合約名稱;
            this.合約明細名稱 = 合約明細名稱;

            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txt合約名稱.Text = 合約名稱;
            txt合約編號.Text = 合約編號;
            txt合約明細名稱.Text = 合約明細名稱;

            grid未綁定貨品.ItemsSource = 未綁定貨品;
            grid已綁定貨品.ItemsSource = 已綁定貨品;

            LoadingGoods();
        }

        private void LoadingGoods()
        {
            try
            {
                dic未綁定商品 = new Dictionary<string, string>();
                dic已綁定商品 = new Dictionary<string, string>();

                未綁定貨品.Clear();
                已綁定貨品.Clear();

                dt商品 = mysql.GetMaterialInfo("", "", 客戶編號);

                DataTable t = mysql.GetContractGoods(
                    "",
                    客戶編號,
                    txt合約編號.Text,
                    txt合約名稱.Text,
                    txt合約明細名稱.Text,
                    "",
                    "");

                for (int i = 0; i < dt商品.Rows.Count; i++)
                {
                    string 物料編號 = dt商品.Rows[i]["物料編號"].ToString();
                    string 物料品名 = dt商品.Rows[i]["物料品名"].ToString();

                    var item = new MaterialItem
                    {
                        物料編號 = 物料編號,
                        物料品名 = 物料品名
                    };

                    if ((t.Select("物料編號='" + 物料編號 + "'").Length > 0) && !dic已綁定商品.ContainsKey(物料編號))
                    {
                        dic已綁定商品.Add(物料編號, 物料編號);
                        已綁定貨品.Add(item);
                    }
                    else if ((t.Select("物料編號='" + 物料編號 + "'").Length <= 0) && !dic未綁定商品.ContainsKey(物料編號))
                    {
                        dic未綁定商品.Add(物料編號, 物料編號);
                        未綁定貨品.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void MoveSelectedRows(
            ObservableCollection<MaterialItem> sourceList,
            ObservableCollection<MaterialItem> destinationList,
            IList selectedItems)
        {
            try
            {
                var moving = selectedItems.Cast<MaterialItem>().ToList();

                foreach (var item in moving)
                {
                    destinationList.Add(new MaterialItem
                    {
                        物料編號 = item.物料編號,
                        物料品名 = item.物料品名
                    });
                    sourceList.Remove(item);
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btnGo2已綁定_Click(object sender, RoutedEventArgs e)
        {
            if (grid未綁定貨品.SelectedItems.Count > 0)
            {
                MoveSelectedRows(未綁定貨品, 已綁定貨品, grid未綁定貨品.SelectedItems);
            }
        }

        private void btnGo2未綁定_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (grid已綁定貨品.SelectedItems.Count > 0)
                {
                    var selected = grid已綁定貨品.SelectedItems.Cast<MaterialItem>().ToList();

                    foreach (var item in selected)
                    {
                        string 物料編號 = item.物料編號;
                        string 合約編號 = txt合約編號.Text;
                        string 合約明細名稱 = txt合約明細名稱.Text;

                        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                        if (db.Materials.Where(s =>
                                s.合約編號.Equals(合約編號) &&
                                s.合約明細名稱.Equals(合約明細名稱) &&
                                s.物料編號.Equals(物料編號) &&
                                s.數量 > 0).Any())
                        {
                            MessageBox.Show(
                                "尚有庫存物料, 不可刪除此物料編號[" + 物料編號 + "]!",
                                "錯誤",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                            return;
                        }
                    }

                    MoveSelectedRows(已綁定貨品, 未綁定貨品, grid已綁定貨品.SelectedItems);
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            if (btn確認.IsEnabled == false) return;
            btn確認.IsEnabled = false;

            try
            {
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                mysql.DeleteContractGoods(客戶編號, txt合約編號.Text, txt合約明細名稱.Text, "");

                for (int i = 0; i < 已綁定貨品.Count; i++)
                {
                    string 物料編號 = 已綁定貨品[i].物料編號;
                    string 物料品名 = 已綁定貨品[i].物料品名;

                    if (mysql.GetMaterialInfo(物料編號, "", 客戶編號).Rows.Count <= 0)
                    {
                        MessageBox.Show(
                            "此物料編號已不存在[" + 物料編號 + "]",
                            "錯誤",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        goto LeaveSend;
                    }

                    mysql.InsertContractGoods(
                        客戶編號,
                        txt合約編號.Text,
                        txt合約名稱.Text,
                        txt合約明細名稱.Text,
                        物料編號,
                        物料品名);
                }

                MessageBox.Show("更新成功!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);

            LeaveSend:
                mysql.CommitTransaction();
                btn確認.IsEnabled = true;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                mysql.RollbackTransaction();
                MessageBox.Show(ex.Message, "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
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
            DialogResult = false;
            Close();
        }
    }
    public class MaterialItem
    {
        public string 物料編號 { get; set; }
        public string 物料品名 { get; set; }
    }
}
