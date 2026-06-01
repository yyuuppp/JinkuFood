using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace VisualStudioDocking.CopyContentEx
{
    public class MyCopyCommand : ICommand
    {
        //[System.Runtime.InteropServices.DllImport("user32.dll")]
        //static extern IntPtr CloseClipboard();
        public string Name { get { return "Copy"; } }

        public void Execute(object parameter)
        {
            try {
                Clipboard.Clear();
                Clipboard.SetText(parameter != null ? parameter.ToString() : "<null>");
            } catch (Exception ex) { 
            }
            
        }

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public event EventHandler CanExecuteChanged;
    }
}
