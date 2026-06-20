using BespokeFusion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.UserControls.人員群組管理
{
    /// <summary>
    /// WN_01_設定_人員群組管理_新增.xaml 的互動邏輯
    /// </summary>
    public partial class WN_01_設定_人員群組管理_新增 : Window, INotifyPropertyChanged
    {

       
        private String _群組名稱 = "";
        public String 群組名稱
        {
            get
            {
                return _群組名稱;
            }
            set
            {
                _群組名稱 = value;

                NotifyPropertyChanged("群組名稱");
 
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
        public WN_01_設定_人員群組管理_新增()
        {
            InitializeComponent();
            this.DataContext = this; 

        }       

        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(群組名稱))
            {
                MaterialMessageBox.ShowError("群組名稱不可為空!");
                return; 
            }
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            if (db.EmployeeGroups.Where(s=>s.群組名稱.Equals(群組名稱)).Any())
            {
                MaterialMessageBox.ShowError("此群組名稱已存在");
                return; 
            }
            //var 功能清單 = new[]
            //{
            //    "儲位管理",
            //    "入庫單歷史資料",
            //    "入庫單狀態",
            //    "出庫單歷史資料",
            //    "出庫單狀態",
            //    "員工管理",
            //    "客戶管理",
            //    "供應商管理",
            //    "建立入庫單",
            //    "建立出庫單",
            //    "挪位單作業",
            //    "挪位單歷史資料",
            //    "挪位單狀態",
            //    "查詢庫存物料",
            //    "物料管理",
            //    "資料庫設定",
            //    "進出庫總表",
            //    "儲位總表"
            //};
            string companyCode = MyStaticValues.資料庫名稱;

            var 功能清單 = db.Database.SqlQuery<string>(@"
                SELECT t.HeaderText
                FROM TreeViewItemInfos t
                INNER JOIN CompanyTreeViewPrivileges c
                    ON t.ItemName = c.ItemName
                WHERE c.CompanyCode = @CompanyCode
                AND c.IsEnabled = 1
                ",
            new SqlParameter("@CompanyCode", companyCode)
            ).ToList();

            foreach (var 功能 in 功能清單)
            {
                db.EmployeeGroups.Add(new EmployeeGroup
                {
                    群組名稱 = 群組名稱,
                    功能名稱 = 功能,
                    啟用狀態 = false
                });
            }
            //db.EmployeeGroups.Add(new EmployeeGroup { 群組名稱 = 群組名稱 , 
            //    儲位管理 = false , 
            //    入庫單歷史資料 = false , 
            //    入庫單狀態 = false,  出庫單歷史資料 = false , 出庫單狀態 = false , 
            //    員工管理 = false, 客戶管理 = false, 供應商管理 = false, 建立入庫單 = false, 
            //    建立出庫單 = false, 挪位單作業 = false, 挪位單歷史資料 = false, 
            //    挪位單狀態 = false, 查詢庫存物料 = false, 物料管理 = false, 資料庫設定 = false, 
            //    進出庫總表 = false , 儲位總表 = false 
            //    });
            db.SaveChanges(); 

            this.DialogResult = true;
            this.Close();
        }

        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close(); 
        }
    }
}
