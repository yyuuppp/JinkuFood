using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking.UserControls.入庫單狀態
{
    public class TreeViewItem : INotifyPropertyChanged
    {
        private string _Name;
        public string Name
        {
            get
            {
                return _Name;
            }
            set
            {
                _Name = value;
                NotifyPropertyChanged("Name");

            }
        }
        private bool _isChecked;
        public bool IsChecked
        {
            get
            {
                return _isChecked;
            }
            set
            {
                _isChecked = value;
                NotifyPropertyChanged("IsChecked");
                OnIsSelectedChanged(); 
            }
        }
        private void OnIsSelectedChanged()
        {
            foreach (TreeViewItem child in this.Children)
            {
                // Select or unselect child (follow parent)
                child.IsChecked = this.IsChecked;
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        TreeViewItem _parent;
        public List<TreeViewItem> Children { get;  set; }
        public TreeViewItem(string name)
        {
            this.Name = name;
            this.Children = new List<TreeViewItem>();
        }
        public void Initialize()
        {
            if (this.Children != null)
            {
                foreach (TreeViewItem child in this.Children)
                {
                    child._parent = this;
                    child.Initialize();
                }
            }
        }
    }
}
