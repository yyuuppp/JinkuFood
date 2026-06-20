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
using System.Collections.Generic;
using System.Data.SqlClient;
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

            // 先存 XAML 原始 TreeView 結構
            if (true) SyncServerExplorerTreeViewToDatabase();
            //2023.10.16 step 2 
            LoadingPrivilege();
        }

        #region SyncServerExplorerTreeViewToDatabase
        public class CompanyTreeViewPrivilegeDto
        {
            public string ItemName { get; set; }
            public bool IsEnabled { get; set; }
        }
        private void ApplyCompanyPrivilege(ItemCollection items, List<CompanyTreeViewPrivilegeDto> companyPrivileges)
        {
            for (int i = items.Count - 1; i >= 0; i--)
            {
                if (!(items[i] is RadTreeViewItem item))
                    continue;

                bool keep = HasCompanyPrivilege(item, companyPrivileges);

                if (!keep)
                {
                    items.Remove(item);
                }
            }
        }
       
        private bool HasCompanyPrivilege(
    RadTreeViewItem item,
    List<CompanyTreeViewPrivilegeDto> companyPrivileges)
        {
            string itemName = item.Name ?? "";
           

            bool selfEnabled =
                companyPrivileges.Any(x =>
                    x.ItemName == itemName &&
                    x.IsEnabled == true);

            bool childEnabled = false;

            for (int i = item.Items.Count - 1; i >= 0; i--)
            {
                if (!(item.Items[i] is RadTreeViewItem child))
                    continue;

                bool keepChild = HasCompanyPrivilege(child, companyPrivileges);

                if (!keepChild)
                {
                    item.Items.Remove(child);
                }
                else
                {
                    childEnabled = true;
                }
            }

            return selfEnabled || childEnabled;
        }
        private void SyncServerExplorerTreeViewToDatabase()
        {
            try
            {
                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    EnsureTreeViewItemTable(db);

                    for (int i = 0; i < ServerExplorerTreeView.Items.Count; i++)
                    {
                        if (ServerExplorerTreeView.Items[i] is RadTreeViewItem item)
                        {
                            SaveTreeViewItem(db, item, null, 0, i, "");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("儲存 XAML TreeView 結構失敗：" + ex.Message);
            }
        }
        private void EnsureTreeViewItemTable(TaiJinnEntities db)
        {
            string sql = @"
                IF OBJECT_ID(N'[dbo].[TreeViewItemInfos]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[TreeViewItemInfos](
                        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [ItemName] NVARCHAR(200) NOT NULL,
                        [HeaderText] NVARCHAR(200) NULL,
                        [ParentItemName] NVARCHAR(200) NULL,
                        [TreeLevel] INT NOT NULL,
                        [SortOrder] INT NOT NULL,
                        [TreePath] NVARCHAR(1000) NULL,
                        [CreatedAt] DATETIME NOT NULL DEFAULT(GETDATE()),
                        [UpdatedAt] DATETIME NULL
                    );

                    CREATE UNIQUE INDEX UX_TreeViewItemInfos_ItemName
                    ON [dbo].[TreeViewItemInfos]([ItemName]);
                END
                ";
            db.Database.ExecuteSqlCommand(sql);

            AddColumnIfNotExists(db, "TreeViewItemInfos", "ItemName", "NVARCHAR(200) NOT NULL DEFAULT('')");
            AddColumnIfNotExists(db, "TreeViewItemInfos", "HeaderText", "NVARCHAR(200) NULL");
            AddColumnIfNotExists(db, "TreeViewItemInfos", "ParentItemName", "NVARCHAR(200) NULL");
            AddColumnIfNotExists(db, "TreeViewItemInfos", "TreeLevel", "INT NOT NULL DEFAULT(0)");
            AddColumnIfNotExists(db, "TreeViewItemInfos", "SortOrder", "INT NOT NULL DEFAULT(0)");
            AddColumnIfNotExists(db, "TreeViewItemInfos", "TreePath", "NVARCHAR(1000) NULL");
            AddColumnIfNotExists(db, "TreeViewItemInfos", "CreatedAt", "DATETIME NOT NULL DEFAULT(GETDATE())");
            AddColumnIfNotExists(db, "TreeViewItemInfos", "UpdatedAt", "DATETIME NULL");
        }
        private void AddColumnIfNotExists(
                TaiJinnEntities db,
                string tableName,
                string columnName,
                string columnDefinition)
        {
                        string sql = $@"
            IF COL_LENGTH('dbo.{tableName}', '{columnName}') IS NULL
            BEGIN
                ALTER TABLE [dbo].[{tableName}]
                ADD [{columnName}] {columnDefinition}
            END
            ";
            db.Database.ExecuteSqlCommand(sql);
        }
        private void SaveTreeViewItem(
                TaiJinnEntities db,
                RadTreeViewItem item,
                string parentItemName,
                int level,
                int sortOrder,
                string parentPath)
        {
            string itemName = item.Name;
            string headerText = item.Header == null ? "" : item.Header.ToString();

            if (string.IsNullOrWhiteSpace(itemName))
            {
                itemName = headerText;
            }

            string treePath = string.IsNullOrWhiteSpace(parentPath)
                ? headerText
                : parentPath + " > " + headerText;

            string sql = @"
                IF NOT EXISTS (
                    SELECT 1 FROM [dbo].[TreeViewItemInfos]
                    WHERE [ItemName] = @ItemName
                )
                BEGIN
                    INSERT INTO [dbo].[TreeViewItemInfos]
                    (
                        [ItemName],
                        [HeaderText],
                        [ParentItemName],
                        [TreeLevel],
                        [SortOrder],
                        [TreePath],
                        [CreatedAt]
                    )
                    VALUES
                    (
                        @ItemName,
                        @HeaderText,
                        @ParentItemName,
                        @TreeLevel,
                        @SortOrder,
                        @TreePath,
                        GETDATE()
                    )
                END
                ELSE
                BEGIN
                    UPDATE [dbo].[TreeViewItemInfos]
                    SET
                        [HeaderText] = @HeaderText,
                        [ParentItemName] = @ParentItemName,
                        [TreeLevel] = @TreeLevel,
                        [SortOrder] = @SortOrder,
                        [TreePath] = @TreePath,
                        [UpdatedAt] = GETDATE()
                    WHERE [ItemName] = @ItemName
                END
                ";

            db.Database.ExecuteSqlCommand(
                sql,
                new SqlParameter("@ItemName", itemName),
                new SqlParameter("@HeaderText", headerText),
                new SqlParameter("@ParentItemName", (object)parentItemName ?? DBNull.Value),
                new SqlParameter("@TreeLevel", level),
                new SqlParameter("@SortOrder", sortOrder),
                new SqlParameter("@TreePath", treePath)
            );

            for (int i = 0; i < item.Items.Count; i++)
            {
                if (item.Items[i] is RadTreeViewItem child)
                {
                    SaveTreeViewItem(db, child, itemName, level + 1, i, treePath);
                }
            }
        }
        
        #endregion
        private void LoadingPrivilege()
        {
            try
            {
                if (MyLogin.LoginUserName == "sysadmin") return;
                 

                {
                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    // 先根據公司功能決定選單是否顯示
                    string companyCode = MyStaticValues.資料庫名稱; // 這裡請改成你實際登入者的公司代號欄位

                    if (!string.IsNullOrWhiteSpace(companyCode))
                    {
                        var companyPrivileges = db.Database.SqlQuery<CompanyTreeViewPrivilegeDto>(@"
                            SELECT ItemName, IsEnabled
                            FROM CompanyTreeViewPrivileges
                            WHERE CompanyCode = @CompanyCode
                            ",
                            new SqlParameter("@CompanyCode", companyCode)
                        ).ToList();

                        if (companyPrivileges != null && companyPrivileges.Count > 0)
                        {
                            ApplyCompanyPrivilege(ServerExplorerTreeView.Items, companyPrivileges);
                        }
                    }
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

                                #region check privilege from employeegroup 
                                List<EmployeeGroup> empgroup = db.EmployeeGroups
                                    .Where(s => s.群組名稱.Equals(權限))
                                    .ToList();

                                if (empgroup != null && empgroup.Count > 0)
                                {
                                    ApplyEmployeeGroupPrivilege(ServerExplorerTreeView.Items, empgroup);
                                }
                                /*
                                System.Collections.Generic.List<EmployeeGroup> empgroup = db.EmployeeGroups.Where(s => s.群組名稱.Equals(權限)).ToList();
                                if (empgroup != null)
                                {

                                    if ((bool)empgroup.Where(s => s.功能名稱.Equals("列印模板設定")).FirstOrDefault().啟用狀態 == false)
                                    {
                                        tvitem設定.Items.Remove(tvitem列印模板設定);
                                    }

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
                                        tvitem庫內作業.Items.Remove(tvitem挪位單歷史資料);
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
                                */
                                #endregion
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

               

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void ApplyEmployeeGroupPrivilege(
                  ItemCollection items,
                  List<EmployeeGroup> empgroup)
        {
            for (int i = items.Count - 1; i >= 0; i--)
            {
                if (!(items[i] is RadTreeViewItem item))
                    continue;

                bool keep = HasPrivilege(item, empgroup);

                if (!keep)
                {
                    items.Remove(item);
                }
            }
        }
        private bool HasPrivilege(
                RadTreeViewItem item,
                List<EmployeeGroup> empgroup)
        {
            string header = item.Header?.ToString() ?? "";

            bool selfEnabled =
                empgroup.Any(x =>
                    x.功能名稱 == header &&
                    x.啟用狀態 == true);

            bool childEnabled = false;

            for (int i = item.Items.Count - 1; i >= 0; i--)
            {
                if (!(item.Items[i] is RadTreeViewItem child))
                    continue;

                bool keepChild = HasPrivilege(child, empgroup);

                if (!keepChild)
                {
                    item.Items.Remove(child);
                }
                else
                {
                    childEnabled = true;
                }
            }

            return selfEnabled || childEnabled;
        }
        private bool RemoveTreeViewItemByHeader(ItemCollection items, string headerText)
        {
            for (int i = items.Count - 1; i >= 0; i--)
            {
                if (items[i] is RadTreeViewItem item)
                {
                    string header = item.Header == null ? "" : item.Header.ToString();

                    if (header.Trim().Equals(headerText.Trim()))
                    {
                        items.Remove(item);
                        return true;
                    }

                    bool removed = RemoveTreeViewItemByHeader(item.Items, headerText);
                    if (removed)
                    {
                        return true;
                    }
                }
            }

            return false;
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