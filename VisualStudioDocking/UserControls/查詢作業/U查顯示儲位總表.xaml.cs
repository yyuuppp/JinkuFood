using BespokeFusion;
using OfficeOpenXml;
using Spire.Xls;
using Spire.Xls.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// U查儲位總表.xaml 的互動邏輯
    /// </summary>
    public partial class U查顯示儲位總表 : UserControl, INotifyPropertyChanged
    {
        SQLDB mysql = new SQLDB();
        
        //CollectionViewSource 層別ViewSource;

        String _Selected倉 = "";

        public String Selected倉
        {
            get
            {
                return _Selected倉;
            }
            set
            {
                _Selected倉 = value;

                NotifyPropertyChanged();
            }
        }
        String _Selected層 = "";

        public String Selected層
        {
            get
            {
                return _Selected層;
            }
            set
            {
                _Selected層 = value;

                NotifyPropertyChanged();
            }
        }

        String _倉儲全部儲位;
        public String 倉儲全部儲位
        {
            get
            {
                return _倉儲全部儲位;
            }
            set
            {
                _倉儲全部儲位 = value;

                NotifyPropertyChanged();
            }
        }

        String _倉儲空儲位;
        public String 倉儲空儲位
        {
            get
            {
                return _倉儲空儲位;
            }
            set
            {
                _倉儲空儲位 = value;

                NotifyPropertyChanged();
            }
        }
        String _此層全部儲位;
        public String 此層全部儲位
        {
            get
            {
                return _此層全部儲位;
            }
            set
            {
                _此層全部儲位 = value;

                NotifyPropertyChanged();
            }
        }
        String _此層空儲位;
        public String 此層空儲位
        {
            get
            {
                return _此層空儲位;
            }
            set
            {
                _此層空儲位 = value;

                NotifyPropertyChanged();
            }
        }

        String _lbl倉儲全部儲位;
        public String lbl倉儲全部儲位
        {
            get
            {
                return _lbl倉儲全部儲位;
            }
            set
            {
                _lbl倉儲全部儲位 = value;

                NotifyPropertyChanged();
            }
        }
        String _lbl倉儲空儲位;
        public String lbl倉儲空儲位
        {
            get
            {
                return _lbl倉儲空儲位;
            }
            set
            {
                _lbl倉儲空儲位 = value;

                NotifyPropertyChanged();
            }
        }
        String _lbl層全部儲位;
        public String lbl層全部儲位
        {
            get
            {
                return _lbl層全部儲位;
            }
            set
            {
                _lbl層全部儲位 = value;

                NotifyPropertyChanged();
            }
        }

        String _lbl層空儲位;
        public String lbl層空儲位
        {
            get
            {
                return _lbl層空儲位;
            }
            set
            {
                _lbl層空儲位 = value;

                NotifyPropertyChanged();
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
        Boolean 勾選儲位;
        public String _點選儲位; 
        public String 點選儲位
        {
            get
            {
                return _點選儲位;
            }
            set
            {
                _點選儲位 = value;
                NotifyPropertyChanged("點選儲位");
            }
        }
        public U查顯示儲位總表(Boolean 勾選儲位)
        {
            this.勾選儲位 = 勾選儲位;
            InitializeComponent();
            this.DataContext = this;

            try
            {
                LoadingData();
                LoadingFromExcel("A", 1);
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        public U查顯示儲位總表()
        {

            InitializeComponent();
            this.DataContext = this;

            try
            {
                LoadingData();
                LoadingFromExcel("A", 1);
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void LoadingData()
        {
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                //TaiJinnEntities db = new TaiJinnEntities();
                //倉別ViewSource = ((CollectionViewSource)(FindResource("倉別ViewSource")));
                //層別ViewSource = ((CollectionViewSource)(FindResource("層別ViewSource")));
                var a = db.Locs.Select(s => s.倉).Distinct().OrderBy(s => s).ToList();

                my倉ListView.ItemsSource = a;
                my層ListView.ItemsSource = null;
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }

        public void LoadingFromExcel(String 倉, int 層)
        {
            try
            {
                Workbook workbook = new Workbook();
                String f = mysql.GetLocationFilePath();
                workbook.LoadFromFile(f, ExcelVersion.Version97to2003);


                Worksheet myWorksheet = workbook.Worksheets[倉 + 層 + "F"]; //select sheet here
                                                                          //LoadSheet(myWorksheet);
                                                                          //DataTable t = new DataTable();
                                                                          //myWorksheet.InsertDataTable(t, true, 1, 1);

                DataTable table = myWorksheet.ExportDataTable();
                dataGridView2.ItemsSource = table.DefaultView;

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        /*
        public static DataTable ExcelDataToDataTable(string filePath, string sheetName, bool hasHeader = true)
        {
            try
            {
                var dt = new DataTable();
                var fi = new FileInfo(filePath);
                // Check if the file exists
                if (!fi.Exists)
                    throw new Exception("File " + filePath + " Does Not Exists");

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                var xlPackage = new ExcelPackage(fi);
                // get the first worksheet in the workbook
                var worksheet = xlPackage.Workbook.Worksheets[sheetName];

                dt = worksheet.Cells[1, 1, worksheet.Dimension.End.Row, worksheet.Dimension.End.Column].ToDataTable(c =>
                {
                    c.FirstRowIsColumnNames = hasHeader;
                });

                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message); 
                return null;
            }
        }
        public void LoadingGrid(String 倉, int 層)
        {
            TaiJinnEntities db = new TaiJinnEntities();
            var t = db.Locs.Where(s => s.倉.Equals(倉) && s.層 == 層).ToList();
            var max行 = t.Select(s => s.行).Max();
            var max列 = t.Select(s => s.行).Max();

            List<List<String>> lsts = new List<List<String>>();

            for (int i = 0; i < (int)max列; i++)
            {
                lsts.Add(new List<String>());

                for (int j = 0; j < (int)max行; j++)
                {
                    var c = t.Where(s => s.行 == i + 1 && s.列 == j + 1).FirstOrDefault();
                    if (c == null)
                        lsts[i].Add("");
                    else
                        lsts[i].Add(c.位置);
                }
            }

            // lst.ItemsSource = lsts;

        }
        */




        private void OnDoubleClick(object sender, MouseButtonEventArgs e)
        {
         //   var a = 0;
        }




        private void CellBtn_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                String 儲位 = ((Button)sender).Content.ToString();
                if (勾選儲位)
                    this.點選儲位 = 儲位;
                else
                {
                    U查顯示儲位總表_儲位細項 win = new U查顯示儲位總表_儲位細項(儲位);
                    win.Show();
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }



        private void 確認CommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                int i層 = -1;
                if (string.IsNullOrEmpty(_Selected倉) == false && int.TryParse(_Selected層, out i層) == true)
                {
                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                  
                   
                    if (i層 != -1)
                        LoadingFromExcel(_Selected倉, i層);

                    int total倉儲儲位 = db.LocDetailViews.Where(s => s.標籤.StartsWith(_Selected倉)).Count();  
                    int 空倉儲儲位 = db.LocDetailViews.Where(s => s.標籤.StartsWith(_Selected倉) && String.IsNullOrEmpty(s.物料編號) == true).Count();

                    string 標籤 = _Selected倉 + i層 + "F"; 
                    int total該層儲位 = db.LocDetailViews.Where(s => s.標籤.StartsWith(標籤)).Count();
                    int 該層空儲位 = db.LocDetailViews.Where(s => s.標籤.StartsWith(標籤) && String.IsNullOrEmpty(s.物料編號) == true).Count();
                    倉儲全部儲位 = total倉儲儲位.ToString();
                    倉儲空儲位 = 空倉儲儲位.ToString(); 
                    此層全部儲位 = total該層儲位.ToString();
                    此層空儲位 = 該層空儲位.ToString();

                    lbl倉儲全部儲位 = _Selected倉 +  "倉全部儲位";
                    lbl倉儲空儲位 = _Selected倉 + "倉空儲位";
                    lbl層全部儲位 = "層" + i層 + "全部儲位";
                    lbl層空儲位 = "層" + i層 + "空儲位";
                } 
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void Select倉_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                String 倉 = (String)e.AddedItems[0];

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                var b = db.Locs.Where(s => s.倉.Equals(倉)).Select(s => s.層).Distinct().OrderBy(s => s).ToList();
                 
                my層ListView.ItemsSource = b;// null;

                 

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void dataGridView2_CurrentCellChanged(object sender, EventArgs e)
        {
           
        }

        private void 確認儲位CommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                 
                if (IsModal(Window.GetWindow(this)))
                {
                    Window.GetWindow(this).DialogResult = true;
                    Window.GetWindow(this).Close();
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        public bool IsModal(Window window)
        {
            // Access the private _showingAsDialog field using reflection
            FieldInfo field = typeof(Window).GetField("_showingAsDialog", BindingFlags.Instance | BindingFlags.NonPublic);
            if (field != null)
            {
                return (bool)field.GetValue(window);
            }
            return false; // Fallback if the field is not found (e.g., in future WPF versions)
        }
    }
}
