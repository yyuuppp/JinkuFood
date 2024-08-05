using MaterialDesignThemes.Wpf;
using Microsoft.VisualStudio.DesignTools.Extensibility.Interaction;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media.Media3D;
using VisualStudioDocking.Model;
using VisualStudioDocking.ViewModel;
using static VisualStudioDocking.UserCnontrolVM.VM_00建立出庫單B;

namespace VisualStudioDocking.UserCnontrolVM
{
    public partial class VM_00建立出庫單B : INotifyPropertyChanged
    {


        public class MaterialExt : Material, INotifyPropertyChanged
        {
            bool isChecked = false;

            public bool IsChecked
            {
                get { return isChecked; }
                set
                {
                    isChecked = value;
                    NotifyPropertyChanged("IsChecked");
                }
            }

            String _出庫數量; /*Nullable<String>*/
            public String 出庫數量
            {
                get { return _出庫數量; }
                set
                {
                    if (value != null)
                    {
                        double result;
                        if (String.IsNullOrEmpty(value))
                        {
                            _出庫數量 = value;
                        }
                        else if (double.TryParse(value, out result) == false)
                        {
                            System.Windows.Forms.MessageBox.Show("出庫數量須為數字.");
                            return; 
                        }
                        else if (result > 數量)
                        {
                            System.Windows.Forms.MessageBox.Show("出庫數量須小於數量.");
                            return; 
                        }
                        else
                            _出庫數量 = value;
                    }

                    else
                    {
                        _出庫數量 = value;
                    }
                    NotifyPropertyChanged("出庫數量");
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

        }
        public ObservableCollection<MaterialExt> MaterialData { get; }
            = new ObservableCollection<MaterialExt>();

        public ObservableCollection<StockOutListPallet> palletData { get; set; }
           = new ObservableCollection<StockOutListPallet>();

        #region SearchCmd 

        //public Material selectedMaterialItem = new Material(); 
        //public Material SelectedMaterialItem  { 
        //    get { 
        //        return selectedMaterialItem; 
        //    } 
        //    set { selectedMaterialItem = value; NotifyPropertyChanged("SelectedMaterialItem");  
        //    } 
        //}

        SearchViewModel svm = new SearchViewModel();
        public SearchViewModel SearchViewModel
        {
            get
            {
                return svm;
            }
            set
            {
                svm = value;
                NotifyPropertyChanged("SearchViewModel");
            }
        }

        //FlaggedCheckedCommand
        private ICommand _checkCommand;
        public ICommand CheckCommand
        {
            get { return new DelegateCommand<MaterialExt>(On勾選更改); }
        }

        ////FlaggedCheckedCommand
        //private ICommand _checkCommand2;
        //public ICommand CheckCommand2
        //{
        //    get { return new DelegateCommand<MaterialExt>(On勾選2); }
        //}
        //public void On勾選2(MaterialExt material)
        //{
        //    material.出庫數量 = material.數量.ToString();
        //}
        //private ICommand _uncheckCommand2;
        //public ICommand UnCheckCommand2
        //{
        //    get { return new DelegateCommand<MaterialExt>(OnUn勾選2); }
        //}
        //public void OnUn勾選2(MaterialExt material)
        //{
        //    material.出庫數量 = null;
        //}

        private ICommand _數量ChangedCommand;
        public ICommand 數量ChangedCommand
        {
            get { return new DelegateCommand<object>(On數量更改); }
        }


        //public ICommand Preview數量ChangedCommand
        //{
        //    get { return new DelegateCommand<object>(IsAllowedInput); }
        //}
        //void 出庫數量_PreviewTextInput(object parameter)
        //{
        //    var values = (object[])parameter;
        //    var material = (MaterialExt)values[0];
        //    string 出庫數量 = (String)values[1];//出庫數量 
        //}
        private ICommand _searchCommand;

        public ICommand SearchCommand
        {
            get { return new DelegateCommand<object>(SearchMaterials); }
        }
        //public bool CanExecute(object parameter)
        //{
        //    var values = (object[])parameter;
        //    if (values[1] == null) return true;

        //    var material = (MaterialExt)values[0];
        //    string 出庫數量 = (String)values[1];//出庫數量 

        //    if (String.IsNullOrEmpty(出庫數量)) return true;

        //    if ((double)(material.數量) < double.Parse(出庫數量))
        //        return false;
        //    else
        //        return true;
        //}
        public void On數量更改(object parameter)
        {

            var values = (object[])parameter;
            var material = (MaterialExt)values[0];
            string 出庫數量 = (String)values[1];//出庫數量 


            Boolean findit = false;
            double result = 0;
            if (double.TryParse(出庫數量, out result) == false) return;
            if (result == 0)
            {
                material.IsChecked = false;
            }
            else
            {
                material.IsChecked = true;
            }
            foreach (var l in palletData)
            {
                if (l.入庫編號.Equals(material.入庫編號))
                {
                    l.數量 = result; findit = true;
                }
            }
            if (findit == false)
            {
                //客戶編號 總重
                StockOutListPallet pallet = new StockOutListPallet()
                {
                    入庫編號 = material.入庫編號,
                    物料編號 = material.物料編號,
                    物料品名 = material.物料品名,
                    位置 = material.位置,
                    單位 = material.單位,
                    客戶編號 = material.客戶編號,
                    入庫日期 = material.入庫日期,
                    收貨日期 = material.收貨日期,
                    數量 = result,
                    狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)
                };
                palletData.Add(pallet);
            }
        }
        public void On勾選更改(MaterialExt material)
        {
            //String jj = SelectedMaterialItem.物料編號; 
            //MessageBox.Show(jj); 

            if (material.IsChecked == true)
            {
                material.出庫數量 = material.數量.ToString();
                Boolean findit = false;
                foreach (var l in palletData)
                {
                    if (l.入庫編號.Equals(material.入庫編號))
                    {
                        l.數量 = material.數量; findit = true;
                    }
                }
                if (findit == false)
                {
                    //客戶編號 總重
                    StockOutListPallet pallet = new StockOutListPallet()
                    {
                        入庫編號 = material.入庫編號,
                        物料編號 = material.物料編號,
                        物料品名 = material.物料品名,
                        位置 = material.位置,
                        單位 = material.單位,
                        客戶編號 = material.客戶編號,
                        入庫日期 = material.入庫日期,
                        收貨日期 = material.收貨日期,
                        數量 = material.數量,
                        狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)
                    };
                    palletData.Add(pallet);
                }
            }
            else if (material.IsChecked == false)
            {
                material.出庫數量 = null;
                Boolean findit = false;
                foreach (var l in palletData)
                {
                    if (l.入庫編號.Equals(material.入庫編號))
                    {
                        palletData.Remove(l); material.出庫數量 = null; material.IsChecked = false; return;
                    }
                }

            }



        }
        private void SearchMaterials(object context)
        {
            //this is called when the button is clicked

            MaterialData.Clear();

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            List<Material> list = db.Materials.ToList();
            foreach (var l in list)
            {
                MaterialExt material = new MaterialExt()
                {
                    入庫編號 = l.入庫編號,
                    物料編號 = l.物料編號,
                    物料品名 = l.物料品名,
                    位置 = l.位置,
                    客戶編號 = l.客戶編號,
                    數量 = l.數量,
                    總重 = l.總重,
                    單位 = l.單位,
                    收貨日期 = l.收貨日期,
                    入庫日期 = l.入庫日期,
                    製造日期 = l.製造日期,
                    有效期限 = l.有效期限,
                    到期通知 = l.到期通知,
                    說明 = l.說明,
                    備註1 = l.備註1,
                    管制碼 = l.管制碼,
                    租賃棧板 = l.租賃棧板
                };


                MaterialData.Add(material);
            }
        }
        #endregion


        //private bool IsAllowedInput(MaterialExt material) //  object sender, TextCompositionEventArgs e)
        //{
        //    double result;
        //    if (double.TryParse(material.出庫數量, out result) == false) return false;
        //    if (result > material.數量)
        //        return false;

        //    return true;
        //    Regex regex = new Regex("[^0-9.-]+");
        //    e.Handled = regex.IsMatch(e.Text);
        //}
    }
}
