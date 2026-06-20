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
using System.Windows.Shapes;

namespace VisualStudioDocking.UserControls.基本資料設定
{
    /// <summary>
    /// Interaction logic for U查庫存_W選擇列印模板.xaml
    /// </summary>
    public partial class W選擇列印模板 : Window
    {
       
        public int SelectedTemplateId { get; private set; }
        public string SelectedTemplateName { get; private set; }

        private string sourceTableName;

        public W選擇列印模板(string sourceTableName)
        {
            InitializeComponent();

            this.sourceTableName = sourceTableName;
            LoadTemplates();
        }

        private TaiJinnEntities CreateDb()
        {
            return new TaiJinnEntities(new Model1_Func().BuildConnectionString());
        }

        private void LoadTemplates()
        {
            try
            {
                using (TaiJinnEntities db = CreateDb())
                {
                    var list = db.PrintTemplates
                        .Where(x => x.IsActive && x.SourceTableName == sourceTableName)
                        .OrderBy(x => x.TemplateId)
                        .Select(x => new
                        {
                            x.TemplateId,
                            x.TemplateName,
                            x.SourceTableName,
                            SourceTableDisplayName =
                                x.SourceTableName == "Material" ? "庫存物料" :
                                x.SourceTableName == "StockInListPallet" ? "入庫棧板" :
                                x.SourceTableName == "StockOutListPallet" ? "出庫棧板" :
                                x.SourceTableName == "StockInListPalletHistory" ? "入庫棧板歷史" :
                                x.SourceTableName == "StockOutListPalletHistory" ? "出庫棧板歷史" :
                                x.SourceTableName,
                            x.Remark
                        })
                        .ToList();

                    dg模板.ItemsSource = list;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("載入模板失敗：" + ex.Message);
            }
        }

        private void btn確定_Click(object sender, RoutedEventArgs e)
        {
            SelectTemplateAndClose();
        }

        private void dg模板_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            SelectTemplateAndClose();
        }

        private void SelectTemplateAndClose()
        {
            if (dg模板.SelectedItem == null)
            {
                MessageBox.Show("請先選擇模板");
                return;
            }

            dynamic row = dg模板.SelectedItem;

            SelectedTemplateId = row.TemplateId;
            SelectedTemplateName = row.TemplateName;

            DialogResult = true;
            Close();
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
