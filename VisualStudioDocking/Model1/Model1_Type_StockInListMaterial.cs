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
    using System.Runtime.CompilerServices;

    [AddINotifyPropertyChangedInterface]
    public partial class StockInListMaterial : INotifyPropertyChanged, ICloneable
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        private string _Str預設單板數量;
        public String Str預設單板數量
        {
            get { return _Str預設單板數量; }
            set
            {
                if (double.TryParse(value, out double a))
                {
                    預設單板數量 = a; 
                    _Str預設單板數量 = value;
                    NotifyPropertyChanged("Str預設單板數量");
                }
            }
        }
        public object Clone()
        {
            return MemberwiseClone();

        }
    }
}
