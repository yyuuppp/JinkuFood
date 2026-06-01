using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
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
using VisualStudioDocking.UserCnontrolVM;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_00建立出庫單B_出庫物料列表.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00建立出庫單B_挑選物料_物料列表 : UserControl
    {
        void OnChecked(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < materialDataGrid.Items.Count; i++)
            {
                DataGridRow row = (DataGridRow)materialDataGrid.ItemContainerGenerator.ContainerFromIndex(i);
                CheckBox ch = (CheckBox)materialDataGrid.Columns[0].GetCellContent(row);
                bool ischecked = (bool)ch.IsChecked;

                if (ischecked)
                {
                    row.Background = System.Windows.Media.Brushes.Gray;

                }
                else
                {
                    row.Background = System.Windows.Media.Brushes.White;

                }
            }

        }
        public UC_00建立出庫單B_挑選物料_物料列表()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

            // 請勿在設計階段載入您的資料。
            // if (!System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            // {
            // 	//請在此載入資料並將結果指派給 CollectionViewSource。
            // 	System.Windows.Data.CollectionViewSource myCollectionViewSource = (System.Windows.Data.CollectionViewSource)this.Resources["Resource Key for CollectionViewSource"];
            // 	myCollectionViewSource.Source = your data
            // }
        }

        private void chk勾選數量2_Checked(object sender, RoutedEventArgs e)
        {
            var a = this.DataContext as VM_00建立出庫單B; 

        }

        private void chk勾選數量2_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void 數量TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
