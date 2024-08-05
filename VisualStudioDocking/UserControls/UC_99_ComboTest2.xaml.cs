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
using VisualStudioDocking.Model;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_99_ComboTest2.xaml 的互動邏輯
    /// </summary>
    public partial class UC_99_ComboTest2 : UserControl
    {
        public UC_99_ComboTest2()
        {
            InitializeComponent();
            FilterViewModelCustomerName vm = new FilterViewModelCustomerName();
            this.DataContext = vm;
        }

    }
}
