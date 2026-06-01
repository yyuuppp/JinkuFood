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

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// Interaction logic for U查儲位總表_儲位細項.xaml
    /// </summary>
    public partial class U查顯示儲位總表_儲位細項 : Window
    {
        CollectionViewSource materialViewSource;
        String 儲位 = ""; 
        public U查顯示儲位總表_儲位細項(String 儲位)
        {
            InitializeComponent();
            this.儲位 = 儲位; 
            this.DataContext = this;
            materialViewSource = ((CollectionViewSource)(FindResource("materialViewSource")));
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

             
            // Load data by setting the CollectionViewSource.Source property:
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            var list = db.Materials.Where(s => s.位置.Equals(儲位)).ToList();
            materialViewSource.Source = db.Materials.Where(s => s.位置.Equals(儲位)).ToList();



        }
    }
}
