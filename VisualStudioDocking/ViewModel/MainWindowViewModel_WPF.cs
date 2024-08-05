using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.IO.IsolatedStorage;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Serialization;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Docking;
using VisualStudioDocking.Model;
 
using VisualStudioDocking.UserControls;
using VisualStudioDocking.UserControls.新建出庫單;
using VisualStudioDocking.UserControls.建立入庫單; 

using VisualStudioDocking.View;
using System.Threading;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Drawing;
using VisualStudioDocking.UserControls.人員群組管理;
using System.Diagnostics;
using VisualStudioDocking.UserControls.入庫單狀態.SplitVersion;
using VisualStudioDocking.UserControls.儲位管理;
using VisualStudioDocking.UserControls.出庫單狀態.SplitVersion;

namespace VisualStudioDocking
{
    public class MainWindowViewModel : ViewModelBase 
    {

        private const string dockingLayoutFileName = "Layout.xml";
        private const string newDocumentsFileName = "NewDocuments.xml";
        private DelegateCommand newDocumentCommand;
        private DelegateCommand saveCommand;
        private DelegateCommand loadCommand;

       // myTreeViewItems

        private String m_selectedItem = null;
        public String SelectedItem
        {
            get { return m_selectedItem; }
            set
            {
                m_selectedItem = value;
                OnPropertyChanged(nameof(SelectedItem));
            }
        }


        

       
        private Visibility visibility = Visibility.Collapsed;
        public Visibility ConnectVisibility
        {
            get
            {
                return visibility;
            }
            set
            {
                visibility = value;

                OnPropertyChanged("ConnectVisibility");
                OnPropertyChanged("DisConnectVisibility");
                OnPropertyChanged("連線狀況");
                OnPropertyChanged("連線顏色");
                
            }
        }
        public Visibility DisConnectVisibility
        {
            get
            {
                if (visibility == Visibility.Collapsed)
                    return Visibility.Visible; 
                else 
                    return Visibility.Collapsed;
            }            
        }

        public String 連線狀況
        {
            get
            {
                if (visibility == Visibility.Collapsed)
                    return "資料庫連線失敗";
                else
                    return "資料庫連線成功";
            }
        }

        public System.Windows.Media.Brush 連線顏色
        {
            get
            {
                if (visibility == Visibility.Collapsed)
                    return System.Windows.Media.Brushes.Red;
                else
                    return System.Windows.Media.Brushes.Green; 
            }
            
        }

        public MainWindowViewModel()
        {
            this.Panes = new ObservableCollection<PaneViewModel>();
            this.SelectionChangedCommand = new DelegateCommand(OnSelectionChanged);
            // Attach EventHandler
            //SelectedItem. += PlayerModel_PropertyChanged;
            //  UC_00建立入庫單.AddCloseBtnHandle(  )

            //10.16 step 1 
            CheckConnection(); 
        }
        private void CheckConnection()
        {
            
            Thread thread = new Thread(async () =>
            {
                while (true)
                {

                    Debug.WriteLine("mainwindown thread ");

                    //some process 
                    Boolean connected = Tools.IsPortOpen(MyStaticValues.連線主機, MyStaticValues.連線埠口, TimeSpan.FromSeconds(5));

                    MyStaticValues.WriteConnection(connected); 

                    if (connected)
                    {
                        ConnectVisibility = Visibility.Visible; 
                    }
                    else
                    {                        
                        ConnectVisibility = Visibility.Collapsed;
                    }

                    await Task.Delay(TimeSpan.FromSeconds(5));
                }
            });
            thread.Start();
        }
        //Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

      
        public void PlayerModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
           // if (e.PropertyName == "SomeProperty")
           //     RaisePropertyChanged("ViewModelCopyOfSomeProperty");
        }

        public ObservableCollection<PaneViewModel> Panes
        {
            get;
            set;
        }

        public ICommand NewDocumentCommand
        {
            get
            {
                if (newDocumentCommand == null)
                    newDocumentCommand = new DelegateCommand(this.CreateNewDocument);

                return newDocumentCommand;
            }
        }

        public Action<Stream> SaveAction { get; set; }
        
        public Action<Stream> LoadAction { get; set; }

        public ICommand SaveCommand
        {
            get
            {
                if (saveCommand == null)
                    saveCommand = new DelegateCommand(Save);

                return saveCommand;
            }
        }

        public ICommand LoadCommand
        {
            get
            {
                if (loadCommand == null)
                    loadCommand = new DelegateCommand(Load);

                return loadCommand;
            }
        }

      
        public void Load(object param)
        {
           

            //C:\ProgramData\IsolatedStorage\k0ipcpsw.qr1\ict01cmq.sgg\Url.4vp4ns1glzhv1sqew1usboozpts5cbeb\AssemFiles
            using (IsolatedStorageFile storage = IsolatedStorageFile.GetMachineStoreForAssembly())
            {
                var path1 = storage.GetType().GetField("m_RootDir", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(storage).ToString();

                //if (storage.FileExists(newDocumentsFileName))
                //{
                //    var xmlSerializer = new XmlSerializer(this.Panes.GetType());
                //    using (var isoStream = storage.OpenFile(newDocumentsFileName, FileMode.Open))
                //    {
                //        isoStream.Seek(0, SeekOrigin.Begin);
                //        var documents = (IEnumerable<PaneViewModel>)xmlSerializer.Deserialize(isoStream);
                //        this.Panes.Clear();
                //        foreach (var document in documents)
                //        {
                //            this.Panes.Add(document);
                //        }
                //    }
                //}
                //else
                {
                    // Initial layout in Docking
                    //this.Panes.Add(new PaneViewModel(typeof(ErrorList)) { Header = "Error List", InitialPosition = DockState.DockedBottom });
                   // this.Panes.Add(new PaneViewModel(typeof(PropertiesPane)) { Header = "Properties", InitialPosition = DockState.DockedRight });
                    
                    //this.Panes.Add(new PaneViewModel(typeof(ServerExplorer)) {  Header = "Server Explorer", InitialPosition = DockState.DockedLeft, });// ViewModel= (MainWindowViewModel)this
                    
                    //this.Panes.Add(new PaneViewModel(typeof(Output)) { Header = "Output", InitialPosition = DockState.DockedBottom });
                    //this.Panes.Add(new PaneViewModel(typeof(SolutionExplorer)) { Header = "Solution Explorer", InitialPosition = DockState.DockedRight });
                    //this.Panes.Add(new PaneViewModel(typeof(ToolBox)) { Header = "ToolBox", InitialPosition = DockState.DockedLeft });
                }

                //if (storage.FileExists(dockingLayoutFileName))
                //{
                //    using (var isoStream = storage.OpenFile(dockingLayoutFileName, FileMode.Open))
                //    {
                //        isoStream.Seek(0, SeekOrigin.Begin);
                //        this.LoadAction.Invoke(isoStream);
                //    }
                //}


            }
        }

        public void Save(object param)
        {
            if (param == null) return; 
            using (IsolatedStorageFile storage = IsolatedStorageFile.GetMachineStoreForAssembly())
            {
                using (var isoStream = storage.OpenFile(newDocumentsFileName, FileMode.Create))
                {
                    var xmlSerializer = new XmlSerializer(this.Panes.GetType());
                    xmlSerializer.Serialize(isoStream, this.Panes);
                }

                using (var isoStream = storage.OpenFile(dockingLayoutFileName, FileMode.Create))
                {
                    isoStream.Seek(0, SeekOrigin.Begin);
                    this.SaveAction.Invoke(isoStream);
                }
            }
        }

        private void CreateNewDocument(object param)
        { 
            foreach (PaneViewModel model in this.Panes)
            {
                if (model.TypeName.Contains(((String)param)))
                {
                    model.IsActive = true; return;
                }
                //if (((String)param).Equals("建立出庫單"))
                //{
                //    if (model.TypeName.Contains("UC_00建立出庫單A") && !model.TypeName.Contains("UC_00建立出庫單A2") )
                //    {
                //        model.IsActive = true; return;
                //    }

                //}
                //if (((String)param).Equals("建立出庫單-由物料"))
                //{
                //    if (model.TypeName.Contains(("UC_00建立出庫單A2")))
                //    {
                //        model.IsActive = true; return;
                //    }

                //}
            }  
            
            
            if (((String)param).Equals("建立入庫單"))
            {
                PaneViewModel pvm = new PaneViewModel(typeof(UC_00建立入庫單), this)
                {
                    Header = "建立入庫單",
                    IsDocument = true,
                };
               
                this.Panes.Add(pvm); 
            }
            else if (((String)param).Equals("入庫單狀態"))
            {
                //UC_00入庫單狀態
                this.Panes.Add(new PaneViewModel(typeof(UC_00入庫單狀態SplitMain), this)
                //this.Panes.Add(new PaneViewModel(typeof(UC_00入庫單狀態), this)
                {
                    Header = "入庫單狀態",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("入庫單歷史資料"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_00入庫單歷史資料), this)
                {
                    Header = "入庫單歷史資料",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("建立出庫單"))
            {
                PaneViewModel pvm = new PaneViewModel(typeof(UC_00建立出庫單A), this)
                {
                    Header = "建立出庫單",
                    IsDocument = true,
                };

                this.Panes.Add(pvm);
            }
            //else if (((String)param).Equals("建立出庫單-由物料"))
            //{
            //    PaneViewModel pvm = new PaneViewModel(typeof(UC_00建立出庫單A2), this)
            //    {
            //        Header = "建立出庫單-由物料",
            //        IsDocument = true,
            //    };

            //    this.Panes.Add(pvm);
            //}
            else if (((String)param).Equals("出庫單狀態"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_00出庫單狀態SplitMain), this)
                {
                    Header = "出庫單狀態",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("出庫單歷史資料"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_00出庫單歷史資料), this)
                {
                    Header = "出庫單歷史資料",
                    IsDocument = true,
                });
            }
            //查詢庫存物料
            else if (((String)param).Equals("挪位單作業"))
            {
                PaneViewModel pvm = new PaneViewModel(typeof(UC_00挪位單作業), this)
                {
                    Header = "挪位單作業",
                    IsDocument = true,
                };

                this.Panes.Add(pvm);
            }
            else if (((String)param).Equals("挪位單狀態"))
            {
                PaneViewModel pvm = new PaneViewModel(typeof(UC_00挪位單狀態), this)
                {
                    Header = "挪位單狀態",
                    IsDocument = true,
                };

                this.Panes.Add(pvm);
            }
            else if (((String)param).Equals("挪位歷史資料"))
            {
                PaneViewModel pvm = new PaneViewModel(typeof(UC_00挪位單歷史資料), this)
                {
                    Header = "挪位單歷史資料",
                    IsDocument = true,
                };

                this.Panes.Add(pvm);
            }//進出庫總表
            else if (((String)param).Equals("進出庫總表"))
            {
                PaneViewModel pvm = new PaneViewModel(typeof(UC_04進出庫總表), this)
                {
                    Header = "進出庫總表",
                    IsDocument = true,
                };

                this.Panes.Add(pvm);
            }
            else if (((String)param).Equals("查詢庫存物料"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_02查詢_庫存), this)
                {
                    Header = "查詢庫存物料",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("廠商管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_01設定_廠商管理), this)
                {
                    Header = "廠商管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("客戶管理"))
            {
               
                this.Panes.Add(new PaneViewModel(typeof(UC_01設定_客戶管理), this)
                {
                    Header = "客戶管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("人員管理"))
            {

                this.Panes.Add(new PaneViewModel(typeof(UC_01設定_人員管理), this)
                {
                    Header = "人員管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("人員群組管理"))
            {

                this.Panes.Add(new PaneViewModel(typeof(UC_01設定_人員群組管理), this)
                {
                    Header = "人員群組管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("物料管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_01設定_物料管理), this)
                {
                    Header = "物料管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("儲位管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_01設定_儲位管理_New), this)
                {
                    Header = "儲位管理",
                    IsDocument = true,
                });
            }

            else if (((String)param).Equals("資料庫設定"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_01設定_資料庫設定), this)
                {
                    Header = "資料庫設定",
                    IsDocument = true,                   
                });
            } //UC_01設定_資料庫設定
            else if (((String)param).Equals("儲位總表"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_02查詢_儲位總表), this)
                {
                    Header = "儲位總表",
                    IsDocument = true,
                });
            }  
             
        }

        public ICommand SelectionChangedCommand { get; set; }
        private void OnSelectionChanged(object parameter)
        {
            var args = (SelectionChangedEventArgs)parameter;
            if (args.AddedItems.Count > 0)
            {
                foreach (var item in args.AddedItems)
                {
                    var newItem = (RadTreeViewItem)item;
                    string title = (string)newItem.Header;
                    CreateNewDocument(title);
                }
            }            
        }

        public void RemovePane(PaneViewModel pane)
        {           
            this.Panes.Remove(pane);
        }

        private void ServerExplorerTreeView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        { /*
           *  // Get a reference to the treeview 
                Telerik.Windows.Controls.RadTreeView treeView = sender as Telerik.Windows.Controls.RadTreeView; 
 
            //  Get the currently selected items 
                ObservableCollection<Object> selectedItems = treeView.SelectedItems; 
                // Get the newly added items to the collection 
                IList addedItems = e.AddedItems; 
                // Get the removed items from the collection 
                IList removedItems = e.RemovedItems; 
            */

            Telerik.Windows.Controls.RadTreeView treeView = sender as Telerik.Windows.Controls.RadTreeView;
            ObservableCollection<Object> selectedItems = treeView.SelectedItems;
            IList addedItems = e.AddedItems;

            foreach (RadTreeViewItem item in addedItems)
            {
                string title = (string)item.Header;
               // MainWindowViewModel dc = (MainWindowViewModel)this.DataContext;
               // dc.SelectedItem = (String)title;
                break;
            }

        }
    }
}