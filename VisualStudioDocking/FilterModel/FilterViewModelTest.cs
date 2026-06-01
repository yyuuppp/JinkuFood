using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace VisualStudioDocking.FilterModel
{
     
        public class FilterViewModelTest : INotifyPropertyChanged
    {

        private CollectionViewSource  dataSource;
        public CollectionViewSource  DataSource
        {
            get
            {
                return dataSource;
            }
            set { dataSource = value; OnPropertyChanged("ListOfCountry"); }
        }
        public FilterViewModelTest()
        {
            //TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //db.Customers.Load(); 
            //DataSource.Source = db.Customers.Local;           

        }
        public event PropertyChangedEventHandler PropertyChanged;
        internal void OnPropertyChanged([CallerMemberName] string propName = "") => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
