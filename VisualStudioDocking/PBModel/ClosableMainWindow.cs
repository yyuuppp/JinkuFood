using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace VisualStudioDocking.PBModel
{
    public interface IClosable
    {
        void Close(); 
    }
    public class ClosableMainWindow : MainWindow, IClosable 
    {
        public ClosableMainWindow() 
        {
            InitializeComponent();
            DataContext = new ProgressBarViewModel();
        }
        public void Close()
        {
            //MessageBox.Show("hellp"); 
            this.Close(); 
        }
    }
}
