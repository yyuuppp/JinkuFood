using System;
using System.Collections.Generic;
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

namespace VisualStudioDocking.UserControls.客戶端作業
{
    /// <summary>
    /// Interaction logic for W結帳單項目勾選.xaml
    /// </summary>
    public partial class W結帳單項目勾選 : Window
    {
 
            public bool 雜項費用 = false;
            public bool 倉儲租賃 = false;
            public bool 棧板租賃 = false;
            public bool 出入庫費用 = false;
            public bool 合約明細分單 = false;
            public bool 雜項合單 = true; // 合單:true / 分單:false

            public W結帳單項目勾選()
            {
                InitializeComponent();
            }

            private void Window_Loaded(object sender, RoutedEventArgs e)
            {
                try
                {
                    cbo合約明細分單.ItemsSource = new List<string>
                {
                    "合約分單",
                    "合約合單"
                };
                    cbo合約明細分單.SelectedItem = "合約合單";
                    cbo合約明細分單.Text = "合約合單";
                    cbo合約明細分單.IsEnabled = false;

                    cbo雜項分合單.ItemsSource = new List<string>
                {
                    "雜項分單",
                    "雜項合單"
                };
                    cbo雜項分合單.SelectedItem = "雜項合單";
                    cbo雜項分合單.Text = "雜項合單";
                    cbo雜項分合單.IsEnabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private void btn確定_Click(object sender, RoutedEventArgs e)
            {
                倉儲租賃 = chk倉儲租賃.IsChecked == true;
                雜項費用 = chk雜項費用.IsChecked == true;
                棧板租賃 = chk棧板租賃.IsChecked == true;
                出入庫費用 = chk出入庫費用.IsChecked == true;

                合約明細分單 = (cbo合約明細分單.SelectedItem?.ToString() ?? "") == "合約分單";
                雜項合單 = (cbo雜項分合單.SelectedItem?.ToString() ?? "") == "雜項合單";

                DialogResult = true;
                Close();
            }

            private void btn取消_Click(object sender, RoutedEventArgs e)
            {
                DialogResult = false;
                Close();
            }
        }
    }