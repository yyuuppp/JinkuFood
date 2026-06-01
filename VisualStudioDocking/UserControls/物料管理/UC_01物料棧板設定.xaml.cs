using System;
using System.Collections.Generic;
using System.Data;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls.物料管理
{
    /// <summary>
    /// Interaction logic for UC_01物料棧板設定.xaml
    /// </summary>
    public partial class UC_01物料棧板設定 : UserControl
    {
         
        private SQLDB mysql = new SQLDB();
        private DataTable db物料堆疊 = null;
        private DataTable dt客戶名 = null;

        public UC_01物料棧板設定()
        {
            InitializeComponent();
            Loaded += frm物料棧板設定_Loaded;
        }

        private void frm物料棧板設定_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Loading客戶名();
                Loading物料編號();
                LoadingCombo棧板();
                UpdateGridView物料堆疊設定();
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
                string 客戶編號 = cbo客戶編號.SelectedValue == null ? "" : cbo客戶編號.SelectedValue.ToString();

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    var list = db.MaterialInfoes
                                 .Where(s => s.客戶編號 == 客戶編號)
                                 .Select(s => new
                                 {
                                     s.物料編號,
                                     s.物料品名
                                 })
                                 .Distinct()
                                 .ToList();

                    cbo物料編號.ItemsSource = list;
                    cbo物料編號.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void LoadingCombo棧板()
        {
            try
            {
                var list = new List<ComboItem>
                {
                    new ComboItem { Text = "大棧板", Value = "大棧板" },
                    new ComboItem { Text = "小棧板", Value = "小棧板" }
                };

                cbo棧板類型.ItemsSource = list;
                cbo棧板類型.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void UpdateGridView物料堆疊設定()
        {
            try
            {
                db物料堆疊 = mysql.GetPalletQuantity();
                grid物料堆疊設定.ItemsSource = db物料堆疊.DefaultView;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Loading物料編號();
        }

        private void txt商品數量_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void btn新增_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbo客戶編號.SelectedValue == null)
                {
                    MessageBox.Show("尚未輸入客戶編號", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cbo物料編號.SelectedValue == null)
                {
                    MessageBox.Show("尚未輸入物料編號", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cbo棧板類型.SelectedValue == null)
                {
                    MessageBox.Show("尚未輸入棧板類型", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txt商品數量.Text))
                {
                    MessageBox.Show("尚未輸入商品數量", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string 客戶編號 = cbo客戶編號.SelectedValue?.ToString() ?? "";
                string 物料編號 = cbo物料編號.SelectedValue?.ToString() ?? "";
                string 棧板類型 = cbo棧板類型.SelectedValue?.ToString() ?? "";

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    bool exists = db.MaterialInfoes.Any(s => s.客戶編號 == 客戶編號 && s.物料編號 == 物料編號);
                    if (!exists)
                    {
                        MessageBox.Show("此物料編號不存在!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    string 物料品名 = db.MaterialInfoes
                                   .Where(s => s.客戶編號 == 客戶編號 && s.物料編號 == 物料編號)
                                   .Select(s => s.物料品名)
                                   .FirstOrDefault();

                    if (mysql.GetPalletQuantity(客戶編號, 物料編號, 棧板類型).Rows.Count > 0)
                    {
                        MessageBox.Show("此客戶編號和物料編號和棧板類型已設定!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (!int.TryParse(txt商品數量.Text, out int 商品數量) || 商品數量 <= 0)
                    {
                        MessageBox.Show("商品數量非正整數!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    mysql.InsertPalletQuantity(客戶編號, 物料編號, 物料品名, 棧板類型, float.Parse(txt商品數量.Text));
                }

                UpdateGridView物料堆疊設定();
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
                var button = sender as Button;
                if (button?.Tag is DataRowView row)
                {
                    string 客戶編號 = row["客戶編號"]?.ToString() ?? "";
                    string 棧板類型 = row["棧板類型"]?.ToString() ?? "";
                    string 物料編號 = row["物料編號"]?.ToString() ?? "";
                    string 商品數量 = row["商品數量"]?.ToString() ?? "";

                    Win_01物料堆疊設定_修改 f = new Win_01物料堆疊設定_修改(客戶編號, 物料編號, 棧板類型, 商品數量);
                    bool? dr = f.ShowDialog();
                    if (dr == true)
                    {
                        UpdateGridView物料堆疊設定();
                    }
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
                var button = sender as Button;
                if (button?.Tag is DataRowView row)
                {
                    string 客戶編號 = row["客戶編號"]?.ToString() ?? "";
                    string 棧板類型 = row["棧板類型"]?.ToString() ?? "";
                    string 物料編號 = row["物料編號"]?.ToString() ?? "";

                    var result = MessageBox.Show("確認刪除?", "警告", MessageBoxButton.OKCancel, MessageBoxImage.Question);
                    if (result != MessageBoxResult.OK)
                        return;

                    bool b = mysql.DeletePalletQuantity(客戶編號, 物料編號, 棧板類型);
                    if (b)
                    {
                        MessageBox.Show("刪除成功!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    UpdateGridView物料堆疊設定();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void grid物料堆疊設定_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            // 這裡先保留空白
            // 如果你之後要做列號、樣式、顏色可在這裡加
        }
    }

    public class ComboItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
    }
}