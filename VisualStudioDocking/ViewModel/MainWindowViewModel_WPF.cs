using BespokeFusion;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Serialization;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Docking;
using VisualStudioDocking.Model;

using VisualStudioDocking.UserControls;
using VisualStudioDocking.UserControls.人員群組管理;
using VisualStudioDocking.UserControls.修改作業;
using VisualStudioDocking.UserControls.倉租統計;
using VisualStudioDocking.UserControls.借貨銷帳;
using VisualStudioDocking.UserControls.借貨銷帳;
using VisualStudioDocking.UserControls.儲位管理;
using VisualStudioDocking.UserControls.儲位管理.後退式料架;
using VisualStudioDocking.UserControls.入庫單狀態.SplitVersion;
using VisualStudioDocking.UserControls.出庫單狀態.SplitVersion;
using VisualStudioDocking.UserControls.基本資料設定;
using VisualStudioDocking.UserControls.基本資料設定.公司管理;
using VisualStudioDocking.UserControls.客戶端作業;
using VisualStudioDocking.UserControls.客戶管理;
using VisualStudioDocking.UserControls.建立入庫單;
using VisualStudioDocking.UserControls.新建出庫單;
using VisualStudioDocking.UserControls.棧板作業;
using VisualStudioDocking.UserControls.物料管理;
using VisualStudioDocking.UserControls.移位作業;
using VisualStudioDocking.UserControls.轉入庫作業;
using VisualStudioDocking.UserControls.轉出庫作業;
using VisualStudioDocking.UserControls.雜項單管理;
using VisualStudioDocking.View;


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

            InitDocumentMap();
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

        #region 修改CreateNewDocument


        private Dictionary<string, Type> _documentMap;

        private void InitDocumentMap()
        {
            _documentMap = new Dictionary<string, Type>
            {
                { "tvitem建立入庫單", typeof(U入庫單建立) },
                { "tvitem入庫單管理", typeof(U入庫單管理) },
                { "tvitem入庫單歷史資料", typeof(U入庫單歷史) },

                { "tvitem建立出庫單", typeof(U出庫單建立) },
                { "tvitem出庫單管理", typeof(U入庫單管理) },
                { "tvitem出庫單歷史資料", typeof(U入庫單歷史) },

                { "tvitem庫存資料", typeof(UC_01查詢_庫存需求) },

                { "tvitem挪位單作業", typeof(U挪位單作業) },
                { "tvitem挪位單狀態", typeof(U挪位單狀態) },
                { "tvitem挪位單歷史資料", typeof(U挪位單歷史資料) },

                { "tvitem進出庫總表", typeof(U查進出庫總表) },
                { "tvitem儲位總表", typeof(U查顯示儲位總表) },

                { "tvitem供應商管理", typeof(UC_01設定_供應商管理) },
                { "tvitem客戶管理", typeof(UC_01設定_客戶管理) },
                { "tvitem人員管理", typeof(UC_01設定_人員管理) },
                { "tvitem人員群組管理", typeof(UC_01設定_人員群組管理) },

                { "tvitem公司資料管理", typeof(UC_01設定_公司資料管理) },
                { "tvitem公司功能設定", typeof(UC_01設定_公司功能設定) },

                { "tvitem物料建構", typeof(UC_01設定_物料管理) },
                { "tvitem物料建構更改紀錄", typeof(UC_01物料建構更改紀錄) },
                { "tvitem物料棧板設定", typeof(UC_01物料棧板設定) },

                { "tvitem儲位建構", typeof(UC_02設定_後退式料架儲位管理) },
                { "tvitem列印模板設定", typeof(U設定_列印模板設定) },
                { "tvitem資料庫設定", typeof(UC_01設定_資料庫設定) },
                { "tvitem系統參數設定", typeof(UC_01設定_系統參數設定) },

                { "tvitem合約管理", typeof(U合約管理) },
                { "tvitem新建合約", typeof(U合約管理) },
                { "tvitem合約歷史清單", typeof(U合約管理) },

                { "tvitem棧板合約管理", typeof(U棧板合約管理) },
                { "tvitem雜項名稱建構", typeof(U雜項名稱建構) },
                { "tvitem雜項單合約管理", typeof(U雜項單合約管理) },

                { "tvitem新增合約移轉", typeof(U合約移轉新增) },
                { "tvitem合約移轉管理", typeof(U合約移轉管理) },

                { "tvitem新增庫存移轉", typeof(U庫存移轉新增) },
                { "tvitem庫存移轉管理", typeof(U庫存移轉管理) },

                { "tvitem結帳單管理", typeof(U結帳單管理) },
                { "tvitem雜項單明細", typeof(U雜項單明細) },

                { "tvitem貨品庫存", typeof(UC_倉租統計_貨品庫存) },
                { "tvitem合約庫存", typeof(UC_倉租統計_合約庫存) },
                { "tvitem歷史庫存", typeof(UC_倉租統計_歷史庫存) },
                { "tvitem棧板出入庫統計", typeof(UC_倉租統計_棧板出入庫統計) },

                { "tvitem即期物料列表", typeof(U查即期物料列表) },

                { "tvitem儲位變更", typeof(U儲位變更) },
                { "tvitem儲位變更歷史資料", typeof(U儲位變更歷史資料) },

                { "tvitem雜項單管理", typeof(U雜項單管理) },
                { "tvitem雜項單歷史", typeof(U雜項單管理) },

                { "tvitem棧板租單管理", typeof(U棧板租單管理) },
                { "tvitem棧板租單歷史資料", typeof(U棧板租單管理) },
                { "tvitem棧板租單每日統計", typeof(U棧板租單每日統計) },

                { "tvitem修改庫存", typeof(UC_倉儲作業_修改庫存) },
                { "tvitem日出入明細", typeof(U日出入明細) },
                { "tvitem庫存明細", typeof(U庫存明細) },

                { "tvitem查詢庫存物料", typeof(U查庫存) },
            };
        }

        /*
        private void CreateNewDocument(object param)
        {
            foreach (PaneViewModel model in this.Panes)
            {
                if (  (model.Header.Equals(((String)param))))
                {
                    model.IsActive = true; return;
                }

            }


            if (((String)param).Equals("建立入庫單"))
            {
                PaneViewModel pvm = new PaneViewModel(typeof(U入庫單建立), this)
                //PaneViewModel pvm = new PaneViewModel(typeof(UC_00建立入庫單), this)
                {
                    Header = "建立入庫單",
                    IsDocument = true,
                };

                this.Panes.Add(pvm);
            }
            else if (((String)param).Equals("入庫單管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U入庫單管理), this)
                //UC_00入庫單狀態
                //this.Panes.Add(new PaneViewModel(typeof(UC_00入庫單狀態SplitMain), this)
                //this.Panes.Add(new PaneViewModel(typeof(UC_00入庫單狀態), this)
                {
                    Header = "入庫單管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("入庫單查詢"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U入庫單歷史), this)
                {
                    Header = "入庫單查詢",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("建立出庫單"))
            {
                PaneViewModel pvm = new PaneViewModel(typeof(U出庫單建立), this)
                //PaneViewModel pvm = new PaneViewModel(typeof(UC_00建立出庫單A), this)
                {
                    Header = "建立出庫單",
                    IsDocument = true,
                };

                this.Panes.Add(pvm);
            }

            else if (((String)param).Equals("出庫單管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U入庫單管理), this)
                //this.Panes.Add(new PaneViewModel(typeof(UC_00出庫單狀態SplitMain), this)
                {
                    Header = "出庫單管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("出庫單歷史資料"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U入庫單歷史), this)
                //this.Panes.Add(new PaneViewModel(typeof(UC_00出庫單歷史資料), this)
                {
                    Header = "出庫單歷史資料",
                    IsDocument = true,
                });
            }

            else if (((String)param).Equals("庫存資料"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_01查詢_庫存需求), this)
                {
                    Header = "庫存資料",
                    IsDocument = true,
                });
            }
            //查詢庫存物料
            else if (((String)param).Equals("挪位單作業"))
            {
                PaneViewModel pvm = new PaneViewModel(typeof(U挪位單作業), this)
                {
                    Header = "挪位單作業",
                    IsDocument = true,
                };

                this.Panes.Add(pvm);
            }
            else if (((String)param).Equals("挪位單狀態"))
            {
                PaneViewModel pvm = new PaneViewModel(typeof(U挪位單狀態), this)
                {
                    Header = "挪位單狀態",
                    IsDocument = true,
                };

                this.Panes.Add(pvm);
            }
            else if (((String)param).Equals("挪位單歷史資料"))
            {
                PaneViewModel pvm = new PaneViewModel(typeof(U挪位單歷史資料), this)
                {
                    Header = "挪位單歷史資料",
                    IsDocument = true,
                };

                this.Panes.Add(pvm);
            }//進出庫總表
            else if (((String)param).Equals("進出庫總表"))
            {
                PaneViewModel pvm = new PaneViewModel(typeof(U查進出庫總表), this)
                {
                    Header = "進出庫總表",
                    IsDocument = true,
                };

                this.Panes.Add(pvm);
            }
            else if (((String)param).Equals("查詢庫存物料"))
            {
                if (!MyStaticValues.支援需求單)
                {
                    this.Panes.Add(new PaneViewModel(typeof(U查庫存), this)
                    {
                        Header = "查詢庫存物料",
                        IsDocument = true,
                    });
                }
                else
                {
                    this.Panes.Add(new PaneViewModel(typeof(UC_01查詢_庫存需求), this)
                    {
                        Header = "查詢庫存物料",
                        IsDocument = true,
                    });
                }
            }
            else if (((String)param).Equals("供應商管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_01設定_供應商管理), this)
                {
                    Header = "供應商管理",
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
            else if (((String)param).Equals("人員群組管理") && MyStaticValues.支援人員群組 == true)
            {

                this.Panes.Add(new PaneViewModel(typeof(UC_01設定_人員群組管理), this)
                {
                    Header = "人員群組管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("物料建構"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_01設定_物料管理), this)
                {
                    Header = "物料建構",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("物料建構更改紀錄"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_01物料建構更改紀錄), this)
                {
                    Header = "物料建構更改紀錄",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("物料棧板設定"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_01物料棧板設定), this)
                {
                    Header = "物料棧板設定",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("儲位建構"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_02設定_後退式料架儲位管理), this)
                {
                    Header = "儲位管理",
                    IsDocument = true,
                });
            }

            else if (((String)param).Equals("列印模板設定"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U設定_列印模板設定), this)
                {
                    Header = "列印模板設定",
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
                this.Panes.Add(new PaneViewModel(typeof(U查顯示儲位總表), this)
                {
                    Header = "儲位總表",
                    IsDocument = true,
                });
            }
            //系統參數設定
            else if (((String)param).Equals("系統參數設定"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_01設定_系統參數設定), this)
                {
                    Header = "系統參數設定",
                    IsDocument = true,
                });
            }
            //UC_客戶端_合約管理
            else if (((String)param).Equals("合約管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U合約管理), this)
                {
                    Header = "合約管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Equals("新建合約"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U合約管理), this)
                {
                    Header = "新建合約",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("合約歷史"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U合約管理), this)
                {
                    Header = "合約歷史",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("棧板合約管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U棧板合約管理), this)
                {
                    Header = "棧板合約管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("雜項名稱建構"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U雜項名稱建構), this)
                {
                    Header = "棧板合約管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("雜項單合約管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U雜項單合約管理), this)
                {
                    Header = "雜項單合約管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("新增合約移轉"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U合約移轉新增), this)
                {
                    Header = "新增合約移轉",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("合約移轉管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U合約移轉管理), this)
                {
                    Header = "合約移轉管理",
                    IsDocument = true,
                });
            }
            //U庫存移轉新增
            else if (((String)param).Contains("新增庫存移轉"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U庫存移轉新增), this)
                {
                    Header = "新增庫存移轉",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("庫存移轉管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U庫存移轉管理), this)
                {
                    Header = "庫存移轉管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("結帳單管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U結帳單管理), this)
                {
                    Header = "結帳單管理",
                    IsDocument = true,
                });
            }//U雜項單明細
            else if (((String)param).Contains("雜項單明細"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U雜項單明細), this)
                {
                    Header = "雜項單明細",
                    IsDocument = true,
                });
            }//UC_倉租統計_貨品庫存
            else if (((String)param).Contains("貨品庫存"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_倉租統計_貨品庫存), this)
                {
                    Header = "貨品庫存",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("合約庫存"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_倉租統計_合約庫存), this)
                {
                    Header = "合約庫存",
                    IsDocument = true,
                });
            }//
            else if (((String)param).Contains("歷史庫存"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_倉租統計_歷史庫存), this)
                {
                    Header = "歷史庫存",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("棧板出入庫統計"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_倉租統計_棧板出入庫統計), this)
                {
                    Header = "棧板出入庫統計",
                    IsDocument = true,
                });
            }

            else if (((String)param).Contains("即期物料列表"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U查即期物料列表), this)
                {
                    Header = "即期物料列表",
                    IsDocument = true,
                });
            }

            else if (((String)param).Equals("儲位變更"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U儲位變更), this)
                {
                    Header = "儲位變更",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("儲位變更歷史資料"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U儲位變更歷史資料), this)
                {
                    Header = "儲位變更歷史資料",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("雜項單管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U雜項單管理), this)
                {
                    Header = "雜項單管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("雜項單歷史"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U雜項單管理), this)
                {
                    Header = "雜項單歷史",
                    IsDocument = true,
                });
            }
            //U棧板租單管理
            else if (((String)param).Contains("棧板租單管理"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U棧板租單管理), this)
                {
                    Header = "棧板租單管理",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("棧板租單歷史資料"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U棧板租單管理), this)
                {
                    Header = "棧板租單歷史資料",
                    IsDocument = true,
                });
            }

            else if (((String)param).Contains("棧板租單每日統計"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U棧板租單每日統計), this)
                {
                    Header = "棧板租單每日統計",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("修改庫存"))
            {
                this.Panes.Add(new PaneViewModel(typeof(UC_倉儲作業_修改庫存), this)
                {
                    Header = "修改庫存",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("日出入明細"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U日出入明細), this)
                {
                    Header = "日出入明細",
                    IsDocument = true,
                });
            }
            else if (((String)param).Contains("庫存明細"))
            {
                this.Panes.Add(new PaneViewModel(typeof(U庫存明細), this)
                {
                    Header = "庫存明細",
                    IsDocument = true,
                });
            }
        }
        */

        private void CreateNewDocument(object param)
        {
            string itemName = param as string;

            if (string.IsNullOrWhiteSpace(itemName))
                return;

            string header = GetHeaderTextFromTreeViewItemInfos(itemName);

            var existedPane = this.Panes
                .FirstOrDefault(x => x.Header != null && x.Header.Equals(header));

            if (existedPane != null)
            {
                existedPane.IsActive = true;
                return;
            }

            if (_documentMap.ContainsKey(itemName))
            {
                this.Panes.Add(CreatePane(header, _documentMap[itemName]));
                return;
            }

            //MaterialMessageBox.ShowWarning("尚未設定此選單開啟頁面：" + itemName);
        }
        private string GetHeaderTextFromTreeViewItemInfos(string itemName)
        {
            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                var item = db.Database.SqlQuery<TreeViewItemInfoDto>(@"
                    SELECT ItemName, HeaderText
                    FROM TreeViewItemInfos
                    WHERE ItemName = @ItemName
                    ",
                    new System.Data.SqlClient.SqlParameter("@ItemName", itemName)
                ).FirstOrDefault();

                return item == null ? itemName : item.HeaderText;
            }
        }
        public class TreeViewItemInfoDto
        {
            public string ItemName { get; set; }
            public string HeaderText { get; set; }
        }
        private PaneViewModel CreatePane(string header, Type viewType)
        {
            return new PaneViewModel(viewType, this)
            {
                Header = header,
                IsDocument = true,
            };
        }
        #endregion
        public ICommand SelectionChangedCommand { get; set; }
        private void OnSelectionChanged(object parameter)
        {
            var args = (SelectionChangedEventArgs)parameter;
            if (args.AddedItems.Count > 0)
            {
                foreach (var item in args.AddedItems)
                {
                    var newItem = (RadTreeViewItem)item;
                    //string title = (string)newItem.Header;
                    //CreateNewDocument(title);
                    CreateNewDocument(newItem.Name);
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