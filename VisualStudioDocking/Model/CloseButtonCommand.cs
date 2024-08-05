using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
 
using VisualStudioDocking.UserControls;
using VisualStudioDocking.UserControls.建立入庫單; 

namespace VisualStudioDocking.Model
{
    public class CloseButtonCommand : ICommand
    {
        UC_00建立入庫單 _buttonViewModel { get; set; } 
        public event EventHandler CanExecuteChanged;


        public CloseButtonCommand(UC_00建立入庫單 viewmodel)
        {
            _buttonViewModel = viewmodel;
        }
        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            _buttonViewModel.OnExecute();
        }
    }
}
