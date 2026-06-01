using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking
{
    using PropertyChanged;
    using System;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.Serialization.Formatters.Binary;
    using System.Runtime.Serialization;
    

    [AddINotifyPropertyChangedInterface]
    public partial class StockInListPallet : INotifyPropertyChanged, ICloneable
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        
        //public Nullable<double> 數量 { get; set; }
       
        private string _Str數量;
        public String Str數量
        {
            get { return _Str數量; }
            set
            {
                if (String.IsNullOrEmpty(value)) {
                    數量 = 0; _Str數量 = ""; NotifyPropertyChanged("Str數量");
                }
                else if (double.TryParse(value, out double a))
                {
                    數量 = a; 
                    _Str數量 = value;
                    NotifyPropertyChanged("Str數量");
                }
            }
        }
        public object Clone()
        {
            return MemberwiseClone();

        }
    }
}
