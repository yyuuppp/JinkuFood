using BespokeFusion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows;
using VisualStudioDocking.Model;
using VisualStudioDocking.UserControls;
using Prism.Commands;
using System.Collections.ObjectModel;
 
using System.Xml.Linq;
using GalaSoft.MvvmLight.CommandWpf;

namespace VisualStudioDocking.UserCnontrolVM
{
    public partial class VM_00出庫單狀態 : INotifyPropertyChanged
    {
        public ObservableCollection<StockOutList> StockOutListData { get; }
       = new ObservableCollection<StockOutList>();

        public ObservableCollection<StockOutListPallet> StockOutListPalletData { get; }
       = new ObservableCollection<StockOutListPallet>();

        //gridListChangeCommand 
        private RelayCommand _GridListChangeCommand;
        
        public ICommand GridListChangeCommand
        {
            get { return new DelegateCommand<Object>(OnUpdateListCommand); }

        }
        private void NewDocument()
        {            
        }

        //UpdateListCommand
        private ICommand _UpdateListCommand;
        public ICommand UpdateListCommand
        {
            get { return new DelegateCommand<Object>(OnUpdateListCommand);}
        }
        public void OnUpdateListCommand(object parameter)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            var list = db.StockOutLists.ToList();
            foreach ( var item in list ) { 
                StockOutListData.Add(item);
            }            
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private StockInList selectedList = new StockInList();
        public StockInList SelectedList
        {
            get
            {
                return selectedList;
            }
            set
            {
                selectedList = value;
                NotifyPropertyChanged("SelectedList");
            }
        }
        private StockOutListMaterial selectedMaterial = new StockOutListMaterial();
        public StockOutListMaterial SelectedMaterial
        {
            get
            {
                return selectedMaterial;
            }
            set
            {
                selectedMaterial = value;
                NotifyPropertyChanged("SelectedMaterial");
            }
        }

        private StockOutListPallet selectedPallet = new StockOutListPallet();
        public StockOutListPallet SelectedPallet
        {
            get
            {
                return selectedPallet;
            }
            set
            {
                selectedPallet = value;
                NotifyPropertyChanged("SelectedPallet");
            }
        }

        private void UpdateViewSource()
        {
             
        }
        //private void ModifyCommandHandler(object sender, ExecutedRoutedEventArgs e)
        //{
             
        //}

        //private void SendCommandHandler(object sender, ExecutedRoutedEventArgs e)
        //{
        //    if (SelectedList == null)
        //    {
        //        MaterialMessageBox.ShowError(@"尚未選擇欲派送的入庫單");
        //        return;
        //    }
        //    else
        //    {
        //        CustomMaterialMessageBox msg = new CustomMaterialMessageBox
        //        {
        //            TxtMessage = { Text = "確定發送此入庫單[" + SelectedList.單號 + "]?" },
        //            TxtTitle = { Text = "警告" },
        //            BtnOk = { Content = "Yes" },
        //            BtnCancel = { Content = "No" },

        //        };

        //        msg.Show();
        //        MessageBoxResult results = msg.Result;


        //        if (results == MessageBoxResult.OK)
        //        {
        //            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        //            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

        //            StockInList toSend = db.StockInLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
        //            toSend.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.SEND);

        //            db.SaveChanges();

        //            UpdateViewSource();
        //        }
        //    }

        //}

        private void 切換所選工單(String 單號)
        {
            
        }

        //private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        //{
             
        //}

        //private void DirectCommandHandler(object sender, ExecutedRoutedEventArgs e)
        //{
            


        //}
    }
}
