using Prism.Services.Dialogs;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_01設定_儲位管理_新增儲位.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_儲位管理_新增儲位 : UserControl
    { 
        public UC_01設定_儲位管理_新增儲位()
        {
            InitializeComponent();
        }


        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            var myWindow = Window.GetWindow(this);
            myWindow.DialogResult = false;
            myWindow.Close();
        }

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                String 儲位 = txt儲位.Text;
                if (String.IsNullOrEmpty(txt儲位.Text))
                {
                    MessageBox.Show("儲位為空!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                if (db.Locs.Where(s => s.位置.Equals(儲位)).Any())
                {
                    MessageBox.Show("此儲位已存在!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Loc l = new Loc();
                l.位置 = 儲位;


                db.Locs.Add(l);
                db.SaveChanges();


               
                var myWindow = Window.GetWindow(this);
                myWindow.DialogResult = true; 
                myWindow.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
