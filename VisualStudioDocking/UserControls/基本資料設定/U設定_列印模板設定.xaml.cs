using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Data.SqlClient;
using System.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.View;
namespace VisualStudioDocking.UserControls.基本資料設定
{


    public partial class U設定_列印模板設定 : UserControl
    {
        public U設定_列印模板設定()
        {
            InitializeComponent();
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
                        .Where(x => x.IsActive)
                        .OrderBy(x => x.TemplateId)
                        .Select(x => new
                        {
                            x.TemplateId,
                            x.TemplateName,
                            x.SourceTableName,
                            SourceTableDisplayName =
                                x.SourceTableName == "Material" ? "庫存物料" :
                                x.SourceTableName == "StockInListHistory" ? "入庫單" :
                                x.SourceTableName == "StockOutListHistory" ? "出庫單" :
                                x.SourceTableName,
                            x.Remark,
                            x.CreatedAt,
                            x.UpdatedAt
                        })
                        .ToList();

                    dg模板.ItemsSource = list;
                }
            }
            catch (Exception ex)
            {
                string msg = ex.ToString();

                if (ex.InnerException != null)
                    msg += "\r\n\r\nInnerException:\r\n" + ex.InnerException.ToString();

                //MessageBox.Show(msg);
                MessageBoxCustom.Show(
                        "載入模板失敗：" + msg,
                        MessageButtons.Ok,
                        MessageType.Error);
            }
        }

        private int? GetSelectedTemplateId()
        {
            if (dg模板.SelectedItem == null)
                return null;

            dynamic row = dg模板.SelectedItem;
            return row.TemplateId;
        }

        private void btn新增_Click(object sender, RoutedEventArgs e)
        {
            W設定_列印模板新增 win = new W設定_列印模板新增();
            win.Owner = Window.GetWindow(this);

            bool? result = win.ShowDialog();

            if (result == true)
            {
                LoadTemplates();
            }
        }

        private void btn修改_Click(object sender, RoutedEventArgs e)
        {
            int? templateId = GetSelectedTemplateId();

            if (templateId == null)
            {
                MessageBox.Show("請先選擇要修改的模板");
                return;
            }

            W設定_列印模板修改 win = new W設定_列印模板修改(templateId.Value);
            win.Owner = Window.GetWindow(this);

            bool? result = win.ShowDialog();

            if (result == true)
            {
                LoadTemplates();
            }
        }

        private void btn刪除_Click(object sender, RoutedEventArgs e)
        {
            int? templateId = GetSelectedTemplateId();

            if (templateId == null)
            {
                MessageBox.Show("請先選擇要刪除的模板");
                return;
            }

            MessageBoxResult ask = MessageBox.Show(
                "確定要刪除此模板嗎？",
                "確認刪除",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (ask != MessageBoxResult.Yes)
                return;

            try
            {
                using (TaiJinnEntities db = CreateDb())
                {
                    PrintTemplate template = db.PrintTemplates
                    .Include("PrintTemplateColumns")
                    .FirstOrDefault(x => x.TemplateId == templateId.Value);

                    if (template == null)
                    {
                        MessageBox.Show("找不到模板");
                        return;
                    }

                    db.PrintTemplateColumns.RemoveRange(template.PrintTemplateColumns);
                    db.PrintTemplates.Remove(template);

                    db.SaveChanges();
                }

                LoadTemplates();
                MessageBox.Show("刪除完成");
            }
            catch (Exception ex)
            {
                MessageBox.Show("刪除失敗：" + ex.Message);
            }
        }

        private void btn重新整理_Click(object sender, RoutedEventArgs e)
        {
            LoadTemplates();
        }
    }
}