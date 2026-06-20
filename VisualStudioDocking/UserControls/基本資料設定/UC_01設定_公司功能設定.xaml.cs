using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
using BespokeFusion;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace VisualStudioDocking.UserControls.基本資料設定.公司管理
{
    public partial class UC_01設定_公司功能設定 : UserControl, INotifyPropertyChanged
    {
        public ObservableCollection<CompanyInfoDto> CompanyData { get; set; }
            = new ObservableCollection<CompanyInfoDto>();

        public ObservableCollection<PrivilegeNode> CompanyPrivilegeData { get; set; }
            = new ObservableCollection<PrivilegeNode>();

        private CompanyInfoDto _SelectedCompany;
        public CompanyInfoDto SelectedCompany
        {
            get { return _SelectedCompany; }
            set
            {
                _SelectedCompany = value;
                NotifyPropertyChanged();
            }
        }

        public UC_01設定_公司功能設定()
        {
            InitializeComponent();
            DataContext = this;

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                EnsureCompanyTreeViewPrivilegeTable(db);
            }

            LoadCompanies();
        }

        private void EnsureCompanyTreeViewPrivilegeTable(TaiJinnEntities db)
        {
            string sql = @"
IF OBJECT_ID(N'[dbo].[CompanyTreeViewPrivileges]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CompanyTreeViewPrivileges](
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [CompanyCode] NVARCHAR(50) NOT NULL,
        [ItemName] NVARCHAR(200) NOT NULL,
        [IsEnabled] BIT NOT NULL DEFAULT(0),
        [CreatedAt] DATETIME NOT NULL DEFAULT(GETDATE()),
        [UpdatedAt] DATETIME NULL
    );

    CREATE UNIQUE INDEX UX_CompanyTreeViewPrivileges
    ON [dbo].[CompanyTreeViewPrivileges]([CompanyCode], [ItemName]);
END
";
            db.Database.ExecuteSqlCommand(sql);
        }

        private void LoadCompanies()
        {
            CompanyData.Clear();

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                var list = db.Database.SqlQuery<CompanyInfoDto>(@"
SELECT CompanyCode, CompanyName, IsEnabled
FROM CompanyInfos
WHERE IsEnabled = 1
ORDER BY CompanyCode
").ToList();

                foreach (var item in list)
                    CompanyData.Add(item);
            }

            SelectedCompany = CompanyData.FirstOrDefault();

            if (SelectedCompany != null)
                LoadCompanyPrivileges();
        }

        private void ComboBox公司_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadCompanyPrivileges();
        }

        private void LoadCompanyPrivileges()
        {
            if (SelectedCompany == null) return;

            CompanyPrivilegeData.Clear();

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                var treeItems = db.Database.SqlQuery<TreeViewItemInfoDto>(@"
SELECT ItemName, HeaderText, ParentItemName, TreeLevel, SortOrder, TreePath
FROM TreeViewItemInfos
ORDER BY TreeLevel, SortOrder
").ToList();

                var enabledItemNames = db.Database.SqlQuery<string>(@"
SELECT ItemName
FROM CompanyTreeViewPrivileges
WHERE CompanyCode = @CompanyCode
AND IsEnabled = 1
",
                    new SqlParameter("@CompanyCode", SelectedCompany.CompanyCode)
                ).ToHashSet();

                var dict = treeItems.ToDictionary(
                    x => x.ItemName,
                    x => new PrivilegeNode
                    {
                        ItemName = x.ItemName,
                        Name = x.HeaderText,
                        ParentItemName = x.ParentItemName,
                        TreeLevel = x.TreeLevel,
                        SortOrder = x.SortOrder,
                        TreePath = x.TreePath,
                        IsChecked = enabledItemNames.Contains(x.ItemName)
                    });

                foreach (var item in treeItems.OrderBy(x => x.TreeLevel).ThenBy(x => x.SortOrder))
                {
                    var node = dict[item.ItemName];

                    if (string.IsNullOrWhiteSpace(item.ParentItemName))
                    {
                        CompanyPrivilegeData.Add(node);
                    }
                    else if (dict.ContainsKey(item.ParentItemName))
                    {
                        dict[item.ParentItemName].Items.Add(node);
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedCompany == null)
            {
                MaterialMessageBox.ShowError("請先選擇公司");
                return;
            }

            var allNodes = FlattenPrivileges(CompanyPrivilegeData).ToList();

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                foreach (var p in allNodes)
                {
                    string sql = @"
IF EXISTS(
    SELECT 1 FROM CompanyTreeViewPrivileges
    WHERE CompanyCode = @CompanyCode
    AND ItemName = @ItemName
)
BEGIN
    UPDATE CompanyTreeViewPrivileges
    SET IsEnabled = @IsEnabled,
        UpdatedAt = GETDATE()
    WHERE CompanyCode = @CompanyCode
    AND ItemName = @ItemName
END
ELSE
BEGIN
    INSERT INTO CompanyTreeViewPrivileges
    (
        CompanyCode,
        ItemName,
        IsEnabled,
        CreatedAt
    )
    VALUES
    (
        @CompanyCode,
        @ItemName,
        @IsEnabled,
        GETDATE()
    )
END
";
                    db.Database.ExecuteSqlCommand(
                        sql,
                        new SqlParameter("@CompanyCode", SelectedCompany.CompanyCode),
                        new SqlParameter("@ItemName", p.ItemName),
                        new SqlParameter("@IsEnabled", p.IsChecked)
                    );
                }
            }

            MaterialMessageBox.Show("公司功能設定已儲存");
        }

        private IEnumerable<PrivilegeNode> FlattenPrivileges(IEnumerable<PrivilegeNode> source)
        {
            foreach (var item in source)
            {
                yield return item;

                foreach (var child in FlattenPrivileges(item.Items))
                    yield return child;
            }
        }

        public class PrivilegeNode : INotifyPropertyChanged
        {
            public string ItemName { get; set; }
            public string ParentItemName { get; set; }
            public int TreeLevel { get; set; }
            public int SortOrder { get; set; }
            public string TreePath { get; set; }

            private string _Name;
            public string Name
            {
                get { return _Name; }
                set { _Name = value; NotifyPropertyChanged(); }
            }

            private bool _IsChecked;
            public bool IsChecked
            {
                get { return _IsChecked; }
                set
                {
                    if (_IsChecked == value) return;

                    _IsChecked = value;
                    NotifyPropertyChanged();

                    foreach (var child in Items)
                        child.IsChecked = value;
                }
            }

            public ObservableCollection<PrivilegeNode> Items { get; set; }
                = new ObservableCollection<PrivilegeNode>();

            public event PropertyChangedEventHandler PropertyChanged;
            private void NotifyPropertyChanged([CallerMemberName] string name = "")
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }

        public class CompanyInfoDto
        {
            public string CompanyCode { get; set; }
            public string CompanyName { get; set; }
            public bool IsEnabled { get; set; }
        }

        public class TreeViewItemInfoDto
        {
            public string ItemName { get; set; }
            public string HeaderText { get; set; }
            public string ParentItemName { get; set; }
            public int TreeLevel { get; set; }
            public int SortOrder { get; set; }
            public string TreePath { get; set; }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
