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
using VisualStudioDocking.Model;

namespace VisualStudioDocking.UserControls.修改作業
{
    /// <summary>
    /// Interaction logic for Win輸入更改說明_輸入更改備註.xaml
    /// </summary>
    public partial class Win輸入更改備註 : Window
    {

        public static string 備註 = "";

        public Win輸入更改備註()
        {
            InitializeComponent();
        }

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                備註 = txt輸入備註.Text ?? "";
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}