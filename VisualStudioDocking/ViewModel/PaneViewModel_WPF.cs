using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Windows;
using System.Xml.Serialization;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Docking;
using Telerik.Windows.DragDrop.Behaviors;
using VisualStudioDocking.UserControls;

namespace VisualStudioDocking
{
    [XmlRoot("PaneViewModel")]
    public class PaneViewModel : INotifyPropertyChanged
    {



        private string header;
        private DockState initialPosition;
        private bool isActive;
        private bool isHidden;
        private bool isDocument;

        public static string selected_item = "" ;

        private MainWindowViewModel windowViewModel;
        public MainWindowViewModel WindowViewModel
        {
            set { windowViewModel = value; }
            get { return windowViewModel; }
        }


        public PaneViewModel()
        {
            
        }

        public PaneViewModel(Type contentType, MainWindowViewModel ViewModel)
        {
            this.ContentType = contentType;
            this.WindowViewModel = ViewModel;
            
        }
       
        [XmlAttribute]
        public string Header
        {
            get
            {
                return this.header;
            }
            set
            {
                if (this.header != value)
                {
                    this.header = value;
                    this.OnPropertyChanged("Header");
                }
            }
        }

        [XmlAttribute]
        public DockState InitialPosition
        {
            get
            {
                return this.initialPosition;
            }
            set
            {
                if (this.initialPosition != value)
                {
                    this.initialPosition = value;
                    this.OnPropertyChanged("InitialPosition");
                }
            }
        }

        [XmlAttribute]
        public bool IsActive
        {
            get
            {
                return this.isActive;
            }
            set
            {
                if (this.isActive != value)
                {
                    this.isActive = value;
                    this.OnPropertyChanged("IsActive");
                }
            }
        }

        [XmlAttribute]
        public bool IsHidden
        {
            get
            {
                return this.isHidden;
            }
            set
            {
                if (this.isHidden != value)
                {
                    this.isHidden = value;
                    this.OnPropertyChanged("IsHidden");
                }
            }
        }

        [XmlAttribute]
        public bool IsDocument
        {
            get
            {
                return this.isDocument;
            }
            set
            {
                if (this.isDocument != value)
                {
                    this.isDocument = value;
                    this.OnPropertyChanged("IsDocument");
                }
            }
        }

        [XmlIgnore]
        public Type ContentType
        {
            get;
            private set;
        }
        
        [XmlAttribute]
        public string TypeName
        {
            get
            {
                return this.ContentType == null ? string.Empty : this.ContentType.AssemblyQualifiedName;
            }
            set
            {
                this.ContentType = value == null ? null : Type.GetType(value);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}