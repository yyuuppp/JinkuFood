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
using VisualStudioDocking.UserCnontrolVM;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_00建立出庫單.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00建立出庫單B : UserControl
    {
       
        public UC_00建立出庫單B()
        {
            InitializeComponent();            
            DataContext = new VM_00建立出庫單B(); 
        }
        public UC_00建立出庫單B(String _單號)
        {
            InitializeComponent();            
            DataContext = new VM_00建立出庫單B(_單號);
        }

        private void SearchCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

        }
    }
}
