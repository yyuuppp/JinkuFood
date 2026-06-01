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
    /// Interaction logic for W雜項名稱建構.xaml
    /// </summary>
    public partial class U雜項名稱建構 : UserControl
    {
        SQLDB mysql = new SQLDB();
        string 雜項編號 = "";
         
        public U雜項名稱建構()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                UpdateDataGridView();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void UpdateDataGridView()
        {
            DataTable dt = mysql.GetMiscellaneousItemName();
            grid雜項名稱.ItemsSource = dt.DefaultView;
        }

        private string GetCurrent雜項編號()
        {
            if (grid雜項名稱.SelectedItem == null)
                return string.Empty;

            DataRowView row = grid雜項名稱.SelectedItem as DataRowView;
            if (row == null)
                return string.Empty;

            return row["雜項編號"]?.ToString() ?? string.Empty;
        }

        private void btn新增_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                W雜項名稱建構_填資訊 f = new W雜項名稱建構_填資訊(0);
                f.ShowDialog();
                UpdateDataGridView();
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
                雜項編號 = GetCurrent雜項編號();
                if (string.IsNullOrWhiteSpace(雜項編號))
                    return;

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    if (db.MiscellaneousListDetailsContracts.Any(s => s.雜項編號.Equals(雜項編號)))
                    {
                        MessageBox.Show("此雜項編號已經在合約使用!不可修改", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (db.MiscellaneousListOrders.Any(s => s.雜項編號.Equals(雜項編號)))
                    {
                        MessageBox.Show("此雜項編號已經產生雜項單!不可修改", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                W雜項名稱建構_填資訊 f = new W雜項名稱建構_填資訊(1, 雜項編號);
                f.ShowDialog();
                UpdateDataGridView();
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
                雜項編號 = GetCurrent雜項編號();

                if (string.IsNullOrWhiteSpace(雜項編號))
                {
                    MessageBox.Show("尚未選擇雜項編號!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    if (db.MiscellaneousListDetailsContracts.Any(s => s.雜項編號.Equals(雜項編號)))
                    {
                        MessageBox.Show("此雜項編號已經在合約使用!不可刪除", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (db.MiscellaneousListOrders.Any(s => s.雜項編號.Equals(雜項編號)))
                    {
                        MessageBox.Show("此雜項編號已經產生雜項單!不可刪除", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                MessageBoxResult result = MessageBox.Show(
                    "確定刪除雜項編號=[" + 雜項編號 + "]",
                    "確認",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    mysql.DeleteMiscellaneousItemName(雜項編號);
                    MessageBox.Show("刪除成功!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    UpdateDataGridView();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn離開_Click(object sender, RoutedEventArgs e)
        {
            //this.Close();
        }

        private void grid雜項名稱_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                雜項編號 = GetCurrent雜項編號();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
    }
}