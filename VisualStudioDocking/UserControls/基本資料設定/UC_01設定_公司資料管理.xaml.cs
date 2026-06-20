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

namespace VisualStudioDocking.UserControls.基本資料設定.公司管理
{
    using BespokeFusion;
    using System;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Windows;
    using System.Windows.Controls;


    public partial class UC_01設定_公司資料管理 : UserControl, INotifyPropertyChanged
    {
        public ObservableCollection<CompanyInfoDto> CompanyData { get; set; }
            = new ObservableCollection<CompanyInfoDto>();

        private CompanyInfoDto _SelectedCompany;
        public CompanyInfoDto SelectedCompany
        {
            get { return _SelectedCompany; }
            set
            {
                _SelectedCompany = value;
                NotifyPropertyChanged();

                if (value != null)
                {
                    CompanyCode = value.CompanyCode;
                    CompanyName = value.CompanyName;
                    IsEnabled = value.IsEnabled;
                }
            }
        }

        private string _CompanyCode;
        public string CompanyCode
        {
            get { return _CompanyCode; }
            set { _CompanyCode = value; NotifyPropertyChanged(); }
        }

        private string _CompanyName;
        public string CompanyName
        {
            get { return _CompanyName; }
            set { _CompanyName = value; NotifyPropertyChanged(); }
        }

        private bool _IsEnabled = true;
        public bool IsEnabled
        {
            get { return _IsEnabled; }
            set { _IsEnabled = value; NotifyPropertyChanged(); }
        }

        public UC_01設定_公司資料管理()
        {
            InitializeComponent();
            DataContext = this;

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                EnsureCompanyInfoTable(db);
            }

            LoadCompanies();
        }

        private void EnsureCompanyInfoTable(TaiJinnEntities db)
        {
            string sql = @"
                    IF OBJECT_ID(N'[dbo].[CompanyInfos]', N'U') IS NULL
                    BEGIN
                        CREATE TABLE [dbo].[CompanyInfos](
                            [Id] INT IDENTITY(1,1) PRIMARY KEY,
                            [CompanyCode] NVARCHAR(50) NOT NULL,
                            [CompanyName] NVARCHAR(100) NOT NULL,
                            [IsEnabled] BIT NOT NULL DEFAULT(1),
                            [Remark] NVARCHAR(500) NULL,
                            [CreatedAt] DATETIME NOT NULL DEFAULT(GETDATE()),
                            [UpdatedAt] DATETIME NULL
                        );

                        CREATE UNIQUE INDEX UX_CompanyInfos_CompanyCode
                        ON [dbo].[CompanyInfos]([CompanyCode]);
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
                    SELECT CompanyCode, CompanyName, IsEnabled, Remark
                    FROM CompanyInfos
                    ORDER BY CompanyCode
                    ").ToList();

                foreach (var item in list)
                    CompanyData.Add(item);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CompanyCode))
            {
                MaterialMessageBox.ShowError("公司代號不可空白");
                return;
            }

            if (string.IsNullOrWhiteSpace(CompanyName))
            {
                MaterialMessageBox.ShowError("公司名稱不可空白");
                return;
            }

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                string sql = @"
                    IF EXISTS(SELECT 1 FROM CompanyInfos WHERE CompanyCode = @CompanyCode)
                    BEGIN
                        UPDATE CompanyInfos
                        SET CompanyName = @CompanyName,
                            IsEnabled = @IsEnabled,
                            UpdatedAt = GETDATE()
                        WHERE CompanyCode = @CompanyCode
                    END
                    ELSE
                    BEGIN
                        INSERT INTO CompanyInfos(CompanyCode, CompanyName, IsEnabled, CreatedAt)
                        VALUES(@CompanyCode, @CompanyName, @IsEnabled, GETDATE())
                    END
                    ";
                db.Database.ExecuteSqlCommand(
                    sql,
                    new SqlParameter("@CompanyCode", CompanyCode.Trim()),
                    new SqlParameter("@CompanyName", CompanyName.Trim()),
                    new SqlParameter("@IsEnabled", IsEnabled)
                );
            }

            LoadCompanies();
            MaterialMessageBox.Show("已儲存公司資料");
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedCompany == null) return;

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                db.Database.ExecuteSqlCommand(
                    "DELETE FROM CompanyInfos WHERE CompanyCode = @CompanyCode",
                    new SqlParameter("@CompanyCode", SelectedCompany.CompanyCode)
                );
            }

            LoadCompanies();
            MaterialMessageBox.Show("已刪除");
        }

        public class CompanyInfoDto
        {
            public string CompanyCode { get; set; }
            public string CompanyName { get; set; }
            public bool IsEnabled { get; set; }
            public string Remark { get; set; }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
