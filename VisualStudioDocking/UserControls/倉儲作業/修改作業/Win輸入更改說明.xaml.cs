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
    /// Interaction logic for Win__倉儲作業_修改庫存_輸入更改說明.xaml
    /// </summary>
    public partial class Win輸入更改說明 : Window
    {
       
 
        
            public static string 說明 = "";

            public Win輸入更改說明()
            {
                InitializeComponent();
            }

            private void btn確認_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    說明 = txt輸入說明.Text?.Trim() ?? "";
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