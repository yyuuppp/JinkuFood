using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking.FilterModel
{
    //https://learn.microsoft.com/en-us/answers/questions/840981/auto-complete-for-textbox-in-wpf-(mvvm)
    public class FilterViewModelVendorNo : INotifyPropertyChanged
    {
        private ObservableCollection<string> dataSource;
        public ObservableCollection<string> DataSource
        {
            get
            {
                return dataSource;
            }
            set { dataSource = value; OnPropertyChanged("ListOfCountry"); }
        }
        public FilterViewModelVendorNo()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            dataSource = new ObservableCollection<string>();

            foreach (var a in db.Vendors)
            {
                dataSource.Add(a.供應商編號);
            }

        }
        public event PropertyChangedEventHandler PropertyChanged;
        internal void OnPropertyChanged([CallerMemberName] string propName = "") => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
