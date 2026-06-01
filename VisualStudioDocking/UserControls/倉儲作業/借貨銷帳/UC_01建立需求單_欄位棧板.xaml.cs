using BespokeFusion;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VisualStudioDocking.UserControls.借貨銷帳
{
    /// <summary>
    /// UC_00建立出庫單A_欄位棧板.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01建立需求單_欄位棧板 : UserControl,INotifyPropertyChanged
    {
        CollectionViewSource employeeViewSource;
        private int isDirty;

        public int IsDirty
        {
            get { return isDirty; }
            set { 
                isDirty = value;
                NotifyPropertyChanged(nameof(IsDirty));
            }
        }

        private StockOutRequestListPallet selectedPallet = new StockOutRequestListPallet();
        public StockOutRequestListPallet SelectedPallet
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
        public StockOutRequestList StockOutRequestList
        {
            get { return (StockOutRequestList)GetValue(StockOutRequestListProperty); }
            set { SetValue(StockOutRequestListProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StockOutRequestList.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutRequestListProperty =
            DependencyProperty.Register("StockOutRequestList", typeof(StockOutRequestList), typeof(UC_01建立需求單_欄位棧板));

        public StockInList ChosenList
        {
            get { return (StockInList)GetValue(ChosenListProperty); }
            set { SetValue(ChosenListProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ChosenList.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ChosenListProperty =
            DependencyProperty.Register("ChosenList", typeof(StockInList), typeof(UC_01建立需求單_欄位棧板));//, new PropertyMetadata(0)


        public StockOutRequestListMaterial SelectedMaterial
        {
            get { 
                return (StockOutRequestListMaterial)GetValue(SelectedMaterialProperty); }
            set { 
                SetValue(SelectedMaterialProperty, value); 
            }
        }

        // Using a DependencyProperty as the backing store for SelectedMaterial.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedMaterialProperty =
            DependencyProperty.Register("SelectedMaterial", typeof(StockOutRequestListMaterial), typeof(UC_01建立需求單_欄位棧板));//, new PropertyMetadata(0)


        public ObservableCollection<StockOutRequestListPallet> StockOutRequestListPalletData
        {
            get { return (ObservableCollection<StockOutRequestListPallet>)GetValue(StockOutRequestListPalletDataProperty); }
            set
            {
                SetValue(StockOutRequestListPalletDataProperty, value);
                NotifyPropertyChanged("StockOutRequestListPalletData"); 
            }
        }  

        // Using a DependencyProperty as the backing store for StockOutRequestListPalletData.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutRequestListPalletDataProperty =
            DependencyProperty.Register("StockOutRequestListPalletData", typeof(ObservableCollection<StockOutRequestListPallet>), typeof(UC_01建立需求單_欄位棧板), new PropertyMetadata(new ObservableCollection<StockOutRequestListPallet>()));


        public ObservableCollection<StockOutRequestListPallet> StockOutRequestListSingleMaterialPalletData
        {
            get { return (ObservableCollection<StockOutRequestListPallet>)GetValue(StockOutRequestListSingleMaterialPalletDataProperty); }
            set
            {
                SetValue(StockOutRequestListSingleMaterialPalletDataProperty, value);
                NotifyPropertyChanged("StockOutRequestListSingleMaterialPalletData");
            }
        }

        // Using a DependencyProperty as the backing store for StockOutRequestListPalletData.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutRequestListSingleMaterialPalletDataProperty =
            DependencyProperty.Register("StockOutRequestListSingleMaterialPalletData", typeof(ObservableCollection<StockOutRequestListPallet>), typeof(UC_01建立需求單_欄位棧板), new PropertyMetadata(new ObservableCollection<StockOutRequestListPallet>()));



        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
       
        public UC_01建立需求單_欄位棧板()
        {          
            InitializeComponent();
            DataContext = this;
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            employeeViewSource = ((CollectionViewSource)(FindResource("employeeViewSource")));
            db.Employees.Load();
            employeeViewSource.Source = db.Employees.Local;

        }
        

        /*
        //如果有新增/刪除 出庫pallet 
        public void Collection_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs args)
        {
           
            //You get notified here two times.
            if (args.OldItems != null)
                foreach (StockOutRequestListPallet oldItem in args.OldItems)
                    oldItem.PropertyChanged -= item_PropertyChanged;

            if (args.NewItems != null)
                foreach (StockOutRequestListPallet newItem in args.NewItems)
                    newItem.PropertyChanged += item_PropertyChanged;

            IsDirty++;
            計算出庫數量 = (double)StockOutRequestListPalletData.Where(s=>s.序號 == SelectedMaterial.序號).Sum(s => s.數量);
            if (SelectedMaterial !=null)
                SelectedMaterial.數量 = 計算出庫數量; 
        }

        //如果出庫pallet的數量有修改 
        private void item_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs args)
        {                
            計算出庫數量 = (double)StockOutRequestListPalletData.Where(s => s.序號 == SelectedMaterial.序號).Sum(s => s.數量);
            if (SelectedMaterial != null)  SelectedMaterial.數量 = 計算出庫數量;
        }  
        */
        private double _計算需求數量 = 0;
        public double 計算需求數量 { get { return _計算需求數量;  } set { _計算需求數量 = value; NotifyPropertyChanged(nameof(計算需求數量)); } }
        
        
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            /* Collection_CollectionChanged 方式失敗 在使用新增出庫單, usercontrol時可以成功 , 在修改出庫單時, 修改棧板數量一直無法更新到出庫物料的總數量
            if (StockOutRequestListPalletData != null)
            {
                StockOutRequestListPalletData.CollectionChanged -= Collection_CollectionChanged;
                StockOutRequestListPalletData.CollectionChanged += Collection_CollectionChanged;// new System.Collections.Specialized.NotifyCollectionChangedEventHandler(Collection_CollectionChanged);
            } */

            // 請勿在設計階段載入您的資料。
            // if (!System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            // {
            // 	//請在此載入資料並將結果指派給 CollectionViewSource。
            // 	System.Windows.Data.CollectionViewSource myCollectionViewSource = (System.Windows.Data.CollectionViewSource)this.Resources["Resource Key for CollectionViewSource"];
            // 	myCollectionViewSource.Source = your data
            // }
            var a = 0; 
        }


        //allow double 
        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = (System.Windows.Controls.TextBox)sender;

            string newText;

            if (textBox.SelectionLength == 0)
            {
                newText = textBox.Text.Insert(textBox.SelectionStart, e.Text);
            }
            else
            {
                var textAfterDelete = textBox.Text.Remove(textBox.SelectionStart, textBox.SelectionLength);

                newText = textAfterDelete.Insert(textBox.SelectionStart, e.Text);
            }

            if (double.TryParse(newText, out double value)) {
                e.Handled = false; 
            } else
            {
                e.Handled= true; 
            }

            //bool tmp = Regex.IsMatch(e.Text, "^[0-9]+\\.?[0-9]*$");
            //e.Handled =  !tmp;
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                var k = sender as System.Windows.Controls.TextBox;
                double s = 0;
                if (double.TryParse(k.Text, out s) == false) return;

                if (SelectedMaterial == null) return;
                重新計算總數量();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<TextBox_TextChanged>" + LogWriter.GetExceptionLineNo(ex));
            }
        }
        private void 重新計算總數量()
        {
            try
            {
                if (SelectedMaterial == null) return;
                String 單號 = SelectedMaterial.單號;
                int 序號 = SelectedMaterial.序號;
                //int 次序號 = SelectedMaterial.次序號;
                //var m = StockInListMaterialData.Where(item => item.單號.Equals(單號) && item.序號 == 序號).FirstOrDefault();
                //重新計算Material.總數量 - B 
                SelectedMaterial.數量 = StockOutRequestListPalletData.Where(s => s.單號.Equals(單號) && s.序號 == 序號).Sum(s => s.數量);
                計算需求數量 = (double)SelectedMaterial.數量;
                //m.總數量 = StockInListPalletData.Where(s => s.單號.Equals(單號) && s.序號 == 序號).Sum(s => s.數量);
            }catch(Exception ex)
            {
                MaterialMessageBox.ShowError("<重新計算總數量>" + LogWriter.GetExceptionLineNo(ex));
            }

        }

        private void deletePallet(object sender, RoutedEventArgs e)
        {

            try
            {
                String 單號 = SelectedPallet.單號;

                String 需求編號 = SelectedPallet.需求編號;
                String 入庫編號 = SelectedPallet.入庫編號;
                String 物料編號 = SelectedPallet.物料編號;
                int 序號 = SelectedPallet.序號;
                int 次序號 = SelectedPallet.次序號;

                String 暫存中 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.TEMPORARY);
                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                String 已出庫 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT);

                if (!(SelectedPallet.狀態.Equals(暫存中) || SelectedPallet.狀態.Equals(未處理)))
                {
                    MaterialMessageBox.ShowError("狀態為[" + SelectedPallet.狀態 + "], 不可刪單!");
                    return;
                }

                List<StockOutRequestListPallet> toRemoveds = StockOutRequestListPalletData.Where(s => s.需求編號 == 需求編號 && s.入庫編號.Equals(入庫編號)).ToList();
                foreach (var item in toRemoveds)
                {
                    StockOutRequestListPalletData.Remove(item);
                }

                List<StockOutRequestListPallet> toRemoveds2 = StockOutRequestListSingleMaterialPalletData.Where(s => s.需求編號 == 需求編號 && s.入庫編號.Equals(入庫編號)).ToList();
                foreach (var item in toRemoveds)
                {
                    StockOutRequestListSingleMaterialPalletData.Remove(item);
                }

                //int 新次序號 = 0;
                //foreach (var a in StockOutRequestListPalletData)
                //{
                //    新次序號++;
                //    int 舊次序號 = a.次序號;
                //    a.次序號 = 新次序號;
                //    a.需求編號 = a.單號 + "_" + a.序號.ToString("00") + "_" + a.次序號.ToString("00");                 
                //}
                //新次序號 = 0;
                //foreach (var a in StockOutRequestListSingleMaterialPalletData)
                //{
                //    新次序號++;
                //    int 舊次序號 = a.次序號;
                //    a.次序號 = 新次序號;
                //    a.需求編號 = a.單號 + "_" + a.序號.ToString("00") + "_" + a.次序號.ToString("00");
                //}
                重新計算總數量();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<deletePallet>" + LogWriter.GetExceptionLineNo(ex));
            }
        }
    }
}
