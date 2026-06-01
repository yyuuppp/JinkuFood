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

namespace VisualStudioDocking.UserControls.物料管理
{
    /// <summary>
    /// Interaction logic for UC_01物料建構更改紀錄.xaml
    /// </summary>
    public partial class UC_01物料建構更改紀錄 : UserControl
    {
         
        public UC_01物料建構更改紀錄()
        {
            InitializeComponent();
            Loaded += Win物料建構更改紀錄_Loaded;
        }

        private void Win物料建構更改紀錄_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    var list = db.MaterialChangeLogs.ToList();
                    grid物料建構更改紀錄.ItemsSource = list;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}