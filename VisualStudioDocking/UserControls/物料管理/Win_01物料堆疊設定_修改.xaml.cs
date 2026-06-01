using System;
using System.Collections.Generic;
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

namespace VisualStudioDocking.UserControls.物料管理
{
    /// <summary>
    /// Interaction logic for Win_01物料堆疊設定_修改.xaml
    /// </summary>
    public partial class Win_01物料堆疊設定_修改 : Window
    {
        public Win_01物料堆疊設定_修改()
        {
            InitializeComponent();
        }


        private SQLDB mysql = new SQLDB();

        private string 物料編號 = "";
        private string 棧板類型 = "";
        private string 商品數量 = "";
        private string 客戶編號 = "";

        public Win_01物料堆疊設定_修改(string 客戶編號, string 物料編號, string 棧板類型, string 商品數量)
        {
            this.客戶編號 = 客戶編號;
            this.物料編號 = 物料編號;
            this.棧板類型 = 棧板類型;
            this.商品數量 = 商品數量;

            InitializeComponent();
            Loaded += frm物料堆疊設定_修改_Loaded;
        }

        private void frm物料堆疊設定_修改_Loaded(object sender, RoutedEventArgs e)
        {
            txt貨品數量.Text = 商品數量;
        }

        private void txt貨品數量_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txt貨品數量.Text, out int 商品數量))
                {
                    MessageBox.Show("商品數量非正整數!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (商品數量 <= 0)
                {
                    MessageBox.Show("商品數量非正整數!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                mysql.UpdatePalletQuantity(客戶編號, 物料編號, 棧板類型, float.Parse(txt貨品數量.Text));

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
            DialogResult = false;
            Close();
        }
    }
}