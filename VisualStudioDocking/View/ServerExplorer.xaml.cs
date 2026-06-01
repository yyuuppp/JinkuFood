using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Linq.Dynamic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;
using VisualStudioDocking.Model;
using BespokeFusion;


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
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                //Boolean connected = Tools.IsPortOpen(MyStaticValues.連線主機, MyStaticValues.連線埠口, TimeSpan.FromSeconds(5));

                //step 
                if (MyStaticValues.支援人員群組 == false)
                {
                    tvitem員工管理.Items.Remove(tvitem人員群組管理);
                }

                if (MyStaticValues.支援客戶 == false)
                {
                    tvitem設定.Items.Remove(tvitem客戶管理);
                }

                if (MyStaticValues.支援供應商 == false)
                {
                    tvitem設定.Items.Remove(tvitem供應商管理);
                }

                //tvitem儲位總表
                if (MyStaticValues.支援儲位總表 == false)
                {
                    tvitem查詢作業.Items.Remove(tvitem儲位總表);
                }

                if (MyStaticValues.支援進出庫總表 == false)
                {
                    tvitem查詢作業.Items.Remove(tvitem進出庫總表);
                }

                if (MyStaticValues.支援挪位 == false)
                {
                    ServerExplorerTreeView.Items.Remove(tvitem庫內作業);
                }

                if (MyStaticValues.支援出庫單 == false)
                {
                    ServerExplorerTreeView.Items.Remove(tvitem出庫作業);
                }

                if (MyStaticValues.支援需求單 == false)
                {
                    ServerExplorerTreeView.Items.Remove(tvitem需求作業);
                }

                //  MyLogin.LoginUserName = "sysadmin";
                if (MyLogin.LoginUserName != null)
                {
                    if (MyLogin.LoginUserName.Equals("sysadmin") == false)
                    {
                        tvitem設定.Items.Remove(tvitem系統參數設定);
                    }

                    if (MyLogin.LoginUserID.Equals("admin")
                        || MyLogin.LoginUserName.Equals("admin")
                        || MyLogin.LoginUserName.Equals("sysadmin")
                        || MyLogin.LoginUserID.Equals("sysadmin"))
                    {

                    }
                    else if (MyStaticValues.ReadConnection())
                    {

                        if (db.Employees.Where(s => s.工號.Equals(MyLogin.LoginUserID)).Any())
                        {
                            Employee e = db.Employees.Where(s => s.工號.Equals(MyLogin.LoginUserID)).FirstOrDefault();
                            String 權限 = e.權限;
                            System.Collections.Generic.List<EmployeeGroup> empgroup = db.EmployeeGroups.Where(s => s.群組名稱.Equals(權限)).ToList();
                            if (empgroup != null)
                            {

                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("員工管理")).FirstOrDefault().啟用狀態 == false)
                                {
                                    tvitem設定.Items.Remove(tvitem員工管理);
                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("客戶管理")).FirstOrDefault().啟用狀態 == false)
                                {
                                    tvitem設定.Items.Remove(tvitem客戶管理);
                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("供應商管理")).FirstOrDefault().啟用狀態 == false)
                                {
                                    tvitem設定.Items.Remove(tvitem供應商管理);

                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("物料管理")).FirstOrDefault().啟用狀態 == false)
                                {
                                    tvitem設定.Items.Remove(tvitem物料管理);

                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("儲位管理")).FirstOrDefault().啟用狀態 == false)
                                {
                                    tvitem設定.Items.Remove(tvitem儲位建構);

                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("資料庫設定")).FirstOrDefault().啟用狀態 == false)
                                {
                                    tvitem設定.Items.Remove(tvitem資料庫設定);

                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("系統參數設定")).FirstOrDefault().啟用狀態 == false)
                                {
                                    tvitem設定.Items.Remove(tvitem系統參數設定);
                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("建立入庫單")).FirstOrDefault().啟用狀態 == false)
                                {
                                    tvitem入庫作業.Items.Remove(tvitem建立入庫單);
                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("入庫單狀態")).FirstOrDefault().啟用狀態 == false)

                                {
                                    tvitem入庫作業.Items.Remove(tvitem入庫單管理);

                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("入庫單歷史資料")).FirstOrDefault().啟用狀態 == false)
                                {
                                    tvitem入庫作業.Items.Remove(tvitem入庫單查詢);
                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("建立出庫單")).FirstOrDefault().啟用狀態 == false)
                                {
                                    tvitem出庫作業.Items.Remove(tvitem建立出庫單);
                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("出庫單狀態")).FirstOrDefault().啟用狀態 == false)
                                {
                                    tvitem出庫作業.Items.Remove(tvitem出庫單管理);
                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("出庫單歷史資料")).FirstOrDefault().啟用狀態 == false)
                                {
                                    tvitem出庫作業.Items.Remove(tvitem出庫單歷史資料);
                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("挪位單作業")).FirstOrDefault().啟用狀態 == false)
                                {
                                    tvitem庫內作業.Items.Remove(tvitem挪位單作業);
                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("挪位單狀態")).FirstOrDefault().啟用狀態 == false)

                                {
                                    tvitem庫內作業.Items.Remove(tvitem挪位單狀態);
                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("挪位單歷史資料")).FirstOrDefault().啟用狀態 == false)

                                {
                                    tvitem庫內作業.Items.Remove(tvitem挪位歷史資料);
                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("查詢庫存物料")).FirstOrDefault().啟用狀態 == false)

                                {
                                    tvitem查詢作業.Items.Remove(tvitem查詢庫存物料);

                                }
                                if ((bool)empgroup.Where(s => s.功能名稱.Equals("進出庫總表")).FirstOrDefault().啟用狀態 == false)

                                {
                                    tvitem查詢作業.Items.Remove(tvitem進出庫總表);
                                }
                                //if ((bool)empgroup.Where(s => s.功能名稱.Equals("需求單作業")).FirstOrDefault().啟用狀態 == false)
                                //{
                                //    tvitem需求作業.Items.Remove(tvitem建立需求單);
                                //}
                                //if ((bool)empgroup.Where(s => s.功能名稱.Equals("需求單狀態")).FirstOrDefault().啟用狀態 == false)

                                //{
                                //    tvitem需求作業.Items.Remove(tvitem需求單狀態);
                                //}
                                //if ((bool)empgroup.Where(s => s.功能名稱.Equals("需求單歷史資料")).FirstOrDefault().啟用狀態 == false)

                                //{
                                //    tvitem需求作業.Items.Remove(tvitem需求單歷史資料);
                                //}

                            }

                        }
                        ;

                    }
                }


                if (MyStaticValues.支援需求單 == false)
                {
                    var 倉儲作業 = tvitem倉儲作業;

                    if (倉儲作業.Items.Contains(tvitem需求作業))
                        倉儲作業.Items.Remove(tvitem需求作業);
                }

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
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