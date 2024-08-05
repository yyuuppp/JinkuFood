using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking.Model
{

    public class FilterViewModelCustomerNo : INotifyPropertyChanged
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
        public FilterViewModelCustomerNo()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
             
            dataSource = new ObservableCollection<string>();

            foreach(var a in db.Customers)
            {
                dataSource.Add(a.客戶編號);
            }
            
        }
        public event PropertyChangedEventHandler PropertyChanged;
        internal void OnPropertyChanged([CallerMemberName] string propName = "") => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
