using BespokeFusion;
using Microsoft.VisualStudio.DesignTools.Extensibility.Interaction;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
 
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;
using VisualStudioDocking.PagingDatagrid;
using VisualStudioDocking.ViewModel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// U查進出庫總表.xaml 的互動邏輯
    /// </summary>
    public partial class U查進出庫總表 : System.Windows.Controls.UserControl, INotifyPropertyChanged

    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
        
        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        SearchViewModel svm = new SearchViewModel();
        public SearchViewModel SearchViewModel
        {
            get
            {
                return svm;
            }
            set
            {
                svm = value;
                NotifyPropertyChanged("SearchViewModel");
            }
        }

        private class 出入庫總表
        {
            public String 物料編號 { get; set; }
            public String 物料品名 { get; set; }
            public float 庫存 { get; set; }
            public float 總入庫數量 { get; set; }
            public float 總出庫數量 { get; set; }
        }

        Boolean onload = false;

        #region for pagingdatagrid 
        PagingViewModel _pagingviewmodel = new PagingViewModel();
        public PagingViewModel pagingviewmodel
        {
            get
            {
                return _pagingviewmodel;
            }
            set
            {
                _pagingviewmodel = value;
                NotifyPropertyChanged("pagingviewmodel");
            }
        }

        #endregion for pagingdatagrid 
        private void LoadingData()
        {
            try
            {
                
                dtpicker區間起.SelectedDate = DateTime.Parse(DateTime.Now.AddDays(-30).Year + "/" + DateTime.Now.AddDays(-30).Month + "/" + DateTime.Now.AddDays(-30).Day + " " + "00:00:00");
                dtpicker區間訖.SelectedDate = DateTime.Parse(DateTime.Now.Year + "/" + DateTime.Now.Month + "/" + DateTime.Now.Day + " " + "23:59:59");
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
        public U查進出庫總表()
        {
            InitializeComponent();
            this.DataContext = this;
            

            gridSearchField.DataContext = SearchViewModel;
             
                LoadingData();
                onload = true;
            

        }
        #region for pagingdatagrid 
        private 出入庫總表 GetEmpDataTableRow(DataRow dr)
        {
            出入庫總表 oEmp = new 出入庫總表();
            oEmp.物料品名 = dr["物料品名"].ToString();
            oEmp.物料編號 = dr["物料編號"].ToString();
            oEmp.總入庫數量 = float.Parse(dr["總入庫數量"].ToString());
            oEmp.總出庫數量 = float.Parse(dr["總出庫數量"].ToString());
            oEmp.庫存 = float.Parse(dr["庫存"].ToString());

            return oEmp;
        }
        public List<object> OnLoadingData()
        {
            List<出入庫總表> list = new List<出入庫總表>() ;
            try
            {               
                SQLDB mysql = new SQLDB();
                table = mysql.Get出入庫總表(dt區間起, dt區間迄, txt物料編號.Text, txt物料品名.Text);

                list = new List<出入庫總表>(
                    (from dRow in table.AsEnumerable()
                    select (GetEmpDataTableRow(dRow)))
                    );
               
                return ((IEnumerable)list).Cast<object>().ToList();
                

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
            return ((IEnumerable)list).Cast<object>().ToList();
        }


        #endregion  for pagingdatagrid 
        DateTime dt區間起;
        DateTime dt區間迄;
        private void SearchCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(SearchViewModel.入庫日期起) || String.IsNullOrEmpty(SearchViewModel.入庫日期迄))
                {
                    MaterialMessageBox.ShowError(@"尚未輸入搜尋日期起迄");
                    return;
                }


                if (DateTime.TryParse(SearchViewModel.入庫日期起 + " 00:00:00", out dt區間起) == false)
                {
                    MaterialMessageBox.ShowError(@"區間日期起格式不正確");
                    return;
                }
                if (DateTime.TryParse(SearchViewModel.入庫日期迄 + " 23:59:59", out dt區間迄) == false)
                {
                    MaterialMessageBox.ShowError(@"區間日期迄格式不正確");
                    return;
                }



                if (dt區間起 > dt區間迄)
                {
                    MaterialMessageBox.ShowError("區間起時間>區間訖", "錯誤");
                    return;
                }

                #region for pagingdatagrid  
                pagingviewmodel.loaddatahandler += OnLoadingData;
                pagingviewmodel.LoadData();

                pagingviewmodel.loaddatahandler -= OnLoadingData;


                #endregion for pagingdatagrid 
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
            
        }

        private void PerformSearch()
        {
            try
            {
                if (String.IsNullOrEmpty(SearchViewModel.入庫日期起) || String.IsNullOrEmpty(SearchViewModel.入庫日期迄))
                {
                    MaterialMessageBox.ShowError(@"尚未輸入搜尋日期起迄");
                    return;
                }


                if (DateTime.TryParse(SearchViewModel.入庫日期起 + " 00:00:00", out dt區間起) == false)
                {
                    MaterialMessageBox.ShowError(@"區間日期起格式不正確");
                    return;
                }
                if (DateTime.TryParse(SearchViewModel.入庫日期迄 + " 23:59:59", out dt區間迄) == false)
                {
                    MaterialMessageBox.ShowError(@"區間日期迄格式不正確");
                    return;
                }



                if (dt區間起 > dt區間迄)
                {
                    MaterialMessageBox.ShowError("區間起時間>區間訖", "錯誤");
                    return;
                }

                SQLDB mysql = new SQLDB();
                table = mysql.Get出入庫總表(dt區間起, dt區間迄, txt物料編號.Text, txt物料品名.Text);
                rePortDataGrid.DataContext = table.DefaultView;



            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        DataTable table; 
        private void btn匯出總表_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CultureInfo defined = new CultureInfo("en-US");

                defined.DateTimeFormat.ShortDatePattern = "yyyy/MM/dd";
                defined.DateTimeFormat.LongTimePattern = "HH:mm:ss";
                var a = defined.DateTimeFormat.GetAllDateTimePatterns();
                Thread.CurrentThread.CurrentCulture = defined;

                if (table.Rows.Count == 0)
                {
                    MaterialMessageBox.ShowError("無資料存檔!");
                    return; 
                }
                 
                
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "xls files (*.*)|*.xlsx";
                saveFileDialog1.Title = "Save an excel File";
                saveFileDialog1.ShowDialog();
                if (saveFileDialog1.FileName != "")
                {
                    // Saves the Image via a FileStream created by the OpenFile method.  

                    //載入Excel檔案
                    ExcelPackage.License.SetNonCommercialOrganization("yyuuppp");
                    using (ExcelPackage ep = new ExcelPackage())
                    {
                        ExcelWorksheet sheet = ep.Workbook.Worksheets.Add("區間-"
                            + dtpicker區間起.SelectedDate.Value.Date.ToString("yyMMdd") + "-"
                            + dtpicker區間訖.SelectedDate.Value.Date.ToString("yyMMdd"));//取得Sheet1

                        ////寫入標題文字
                        sheet.Cells[1, 1].Value = "區間:";
                        sheet.Cells[1, 2].Value = dtpicker區間起.SelectedDate.Value.Date.ToString("yyyy/MM/dd HH:mm:ss");
                        sheet.Cells[1, 3].Value = dtpicker區間訖.SelectedDate.Value.Date.ToString("yyyy/MM/dd HH:mm:ss");
                        sheet.Cells[2, 1].LoadFromDataTable(table, true);

                        //建立檔案
                        using (FileStream createStream = new FileStream(saveFileDialog1.FileName, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                        {
                            try
                            {
                                ep.SaveAs(createStream);//存檔
                                MaterialMessageBox.Show("存檔成功!");
                            }
                            catch (Exception ex)
                            {
                                MaterialMessageBox.ShowError(ex.Message);
                                MaterialMessageBox.Show("存檔失敗!");
                            }

                        }//end using 
                    }//end   using 

                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);

            }
        }
    
    }
}
