using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Linq.Dynamic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;
using VisualStudioDocking.Model;


namespace VisualStudioDocking.View
{
    /// <summary>
    /// Interaction logic for ServerExplorer.xaml
    /// </summary>
    public partial class ServerExplorer : UserControl 
    {
        public delegate void SelectNodeDelegate(String selectedItem); 
        public event SelectNodeDelegate SelectedNode;
        public ServerExplorer()
        {                       
            InitializeComponent();

            //2023.10.16 step 2 
            LoadingPrivilege();
        }
                            
        private void LoadingPrivilege()
        {
            //Boolean connected = Tools.IsPortOpen(MyStaticValues.連線主機, MyStaticValues.連線埠口, TimeSpan.FromSeconds(5));
           
            //step 
            if (MyStaticValues.ReadConnection())
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                if (db.Employees.Where(s => s.工號.Equals(MyLogin.LoginUserID)).Any())
                {
                    Employee e = db.Employees.Where(s => s.工號.Equals(MyLogin.LoginUserID)).FirstOrDefault();
                    String 權限 = e.權限;
                    EmployeeGroup empgroup = db.EmployeeGroups.Where(s => s.群組名稱.Equals(權限)).FirstOrDefault();
                    if (empgroup != null)
                    {
                        if ((bool)empgroup.員工管理 == false)
                        {
                            tvitem設定.Items.Remove(tvitem員工管理);

                        }
                        if ((bool)empgroup.客戶管理 == false)
                        {
                            tvitem設定.Items.Remove(tvitem客戶管理);

                        }

                        if ((bool)empgroup.廠商管理 == false)
                        {
                            tvitem設定.Items.Remove(tvitem廠商管理);

                        }

                        if ((bool)empgroup.物料管理 == false)
                        {
                            tvitem設定.Items.Remove(tvitem物料管理);

                        }
                        if ((bool)empgroup.儲位管理 == false)
                        {
                            tvitem設定.Items.Remove(tvitem儲位管理);

                        }
                        if ((bool)empgroup.資料庫設定 == false)
                        {
                            tvitem設定.Items.Remove(tvitem資料庫設定);

                        }
                        if ((bool)empgroup.建立入庫單 == false)
                        {
                            tvitem入庫作業.Items.Remove(tvitem建立入庫單);
                        }
                        if ((bool)empgroup.入庫單狀態 == false)
                        {
                            tvitem入庫作業.Items.Remove(tvitem入庫單狀態);

                        }
                        if ((bool)empgroup.入庫單歷史資料 == false)
                        {
                            tvitem入庫作業.Items.Remove(tvitem入庫單歷史資料);
                        }
                        if ((bool)empgroup.建立出庫單 == false)
                        {
                            tvitem出庫作業.Items.Remove(tvitem建立出庫單);
                        }
                        if ((bool)empgroup.出庫單狀態 == false)
                        {
                            tvitem出庫作業.Items.Remove(tvitem出庫單狀態);
                        }
                        if ((bool)empgroup.出庫單歷史資料 == false)
                        {
                            tvitem出庫作業.Items.Remove(tvitem出庫單歷史資料);
                        }
                        if ((bool)empgroup.挪位單作業 == false)
                        {
                            tvitem庫內作業.Items.Remove(tvitem挪位單作業);
                        }
                        if ((bool)empgroup.挪位單狀態 == false)
                        {
                            tvitem庫內作業.Items.Remove(tvitem挪位單狀態);
                        }
                        if ((bool)empgroup.挪位單歷史資料 == false)
                        {
                            tvitem庫內作業.Items.Remove(tvitem挪位歷史資料);
                        }
                        if ((bool)empgroup.查詢庫存物料 == false)
                        {
                            tvitem查詢作業.Items.Remove(tvitem查詢庫存物料);

                        }
                        if ((bool)empgroup.進出庫總表 == false)
                        {
                            tvitem查詢作業.Items.Remove(tvitem進出庫總表);
                        }
                    }

                };

            }

        }
        private void ServerExplorerTreeView_Selected(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            /*
             *     ( e.Source as RadTreeViewItem ).FontSize = 14; 
             *     
             */     
            if (e.Source is RadTreeViewItem)
            {
                if (SelectedNode != null)
                {
                   // String title = ((RadTreeViewItem)e.Source).Header.ToString(); 
                    //SelectedNode(title); 
                }
                //if (((RadTreeViewItem)e.Source).Header.ToString().Contains("建立入庫單") )
                //{
                    
                   
                //}
            }
        }

      
    }
}