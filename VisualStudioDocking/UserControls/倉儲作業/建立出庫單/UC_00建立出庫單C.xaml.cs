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

namespace VisualStudioDocking.UserControls.新建出庫單
{
    /// <summary>
    /// UC_00建立出庫單C.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00建立出庫單C : UserControl
    {
        public UC_00建立出庫單C()
        {
            InitializeComponent();
        }
        public UC_00建立出庫單C(PaneViewModel pane)
        {
            InitializeComponent();
            DataContext = new 建立出庫單ViewModel();
        }

        public UC_00建立出庫單C(String 單號)
        {
            InitializeComponent();
            DataContext = new 建立出庫單ViewModel(單號, Window.GetWindow(this));
        }
    }
}
