using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Windows.Markup;
 
namespace VisualStudioDocking.Model
{

    public enum PERMISSION
    {
        [Description("一般")]
        GENERAL = 0,
        [Description("員工")]
        EMPLOYEE = 1,
        [Description("管理員")]
        ADMIN = 2

    }


    public static class ToolType
    {
        public static string 編號 = "編號";
        public static string 日期 = "日期";
        public static string 使用者登入 = "使用者登入"; 
        public static string 備註 = "備註";
    }
    public static class EmployeeHistoryType
    {
        public static string 工號 = "工號";
        public static string 姓名 = "姓名";
        public static string 密碼 = "密碼"; 
        public static string 權限 = "權限";
        public static string 修改日期 = "修改日期";
        public static string 修改人工號 = "修改人工號"; 
    }
    public static class EmployeeType
    {
        public static string 工號 = "工號";
        public static string 姓名 = "姓名";
        public static string 密碼 = "密碼";
        public static string 權限 = "權限"; 
    }
    //mapped with SQL DB 
    public static class OrderType
    {        
        public static string GUID = "識別元";
        public static string RCMD = "作業別"; 
        public static string OrderNo = "單號"; 
        public static string OrderStatus = "狀態";
        public static string IndividualProgress = "進度"; 
        public static string Dispatcher = "派送人員";
        public static string AssignedEmployee = "執行人員";
        public static string 派送日期 = "派送日期";
        public static string 預定日期 = "預定日期";
        public static string 執行日期 =  "執行日期"; //實際執行日期 ; 
        public static string PickUpQuantity = "取貨數量"; 
       public static string TotalPickUpQuantity = "總取貨數量";

        public static string PickUpTotal = "取貨總重";
        public static string TotalPickUpTotal = "總取貨總重";
       

    }
    public static class MaterialType //對應到dbo.Material 
    {
        public static string MaterialId  = "物料編號" ;
        public static string StkInNo = "入庫編號"; //unique id 
        public static string OldStkInNo = "舊入庫編號"; //unique id 
        public static string StkOutNo = "出庫編號";
        public static string InventoryNo = "盤點編號"; 

        public static string Name = "物料品名";
        public static string 成分 = "成分";

        public static string 原料分類 = "原料分類";
        public static string 貨品分類 = "貨品分類";

        public static string 最小庫存單位 = "最小庫存單位";  //for materialinfo 
        public static string 單位總重 = "單位總重"; //for materialinfo 


        public static string Location = "位置";
        public static string CompanyName = "客戶編號";
        //public static string FarmerName = "農戶名";
        public static string FROM_Aount = "原始數量"; 
        public static string Amount = "數量";
        public static string 板數 = "板數";
        public static string Total = "總重";
        public static string Inventory_Amount = "盤點數量";
        public static string Inventory_Total = "盤點總重"; 
        public static string Unit = "單位";
       
        public static string 收貨日期 = "收貨日期";
        public static string 入庫日期 = "入庫日期";  //實際入庫日期
        public static string 出庫日期 = "出庫日期";
        public static string 有效期限 = "有效期限";
        public static string Details = "說明";           //description
        public static string ExtMessage1 = "備註1";
        public static string ExtMessage2 = "備註2";
        public static string 製造日期 = "製造日期";
        public static string 榨汁日 = "榨汁日";

        public static string FROM_LOC = "原始位置";
        public static string OLD_STKIN_NO = "舊入庫編號";

        public static string 合約編號 = "合約編號";
        public static string 合約明細名稱 = "合約明細名稱";
        public static string 棧板類型 = "棧板類型";
        public static string 租賃棧板 = "租賃棧板";   //Y N 
        public static string 棧板租賃起 = "棧板租賃起";
        public static string 棧板租賃迄 = "棧板租賃迄";
        public static string 管制碼 = "管制碼"; 

    }
    public class attr
    {
        public string desc { get; set; }
        public string value { get; set; } 
        public attr(string value)
        {
            this.value = value; 
        }
    }

    public class MyMaterial
    {
        private attr _OldStkInNo;
        public attr OldStkInNo
        {
            get { return _OldStkInNo; }
            set
            {
                _OldStkInNo = value;
                _OldStkInNo.desc = MaterialType.OldStkInNo;
            }
        }

        private attr _StkInNo;
        public attr StkInNo
        {
            get { return _StkInNo; }
            set
            {
                _StkInNo = value;
                _StkInNo.desc = MaterialType.StkInNo;
            }
        }

        // Auto-Impl Properties for trivial get and set
        private attr _MaterialId;
        public attr MaterialId
        {
            get { return _MaterialId; }
            set
            {
                _MaterialId = value;
                _MaterialId.desc = MaterialType.MaterialId;
            }
        }

        private attr _Name;
        public attr Name
        {
            get { return _Name; }
            set
            {
                _Name = value;
                _Name.desc = MaterialType.Name;
            }
        }
        private attr _成分;
        public attr 成分
        {
            get { return _成分; }
            set
            {
                _成分 = value;
                _成分.desc = MaterialType.成分;
            }
        }
  
        private attr _Location;
        public attr Location
        {
            get { return _Location; }
            set
            {
                _Location = value;
                _Location.desc = MaterialType.Location;
            }
        }

        private attr _CompanyName;
        public attr CompanyName
        {
            get { return _CompanyName; }
            set
            {
                _CompanyName = value;
                _CompanyName.desc = MaterialType.CompanyName;
            }
        }
       
        private attr _Amount;
        public attr Amount
        {
            get { return _Amount; }
            set
            {
                _Amount = value;
                _Amount.desc = MaterialType.Amount;
            }
        }

        private attr _Total;
        public attr Total
        {
            get { return _Total; }
            set
            {
                _Total = value;
                _Total.desc = MaterialType.Total;
            }
        }
        private attr _Unit;
        public attr Unit
        {
            get { return _Unit; }
            set
            {
                _Unit = value;
                _Unit.desc = MaterialType.Unit;
            }
        }
       

        private attr _預定日期;
        public attr 預定日期
        {
            get { return _預定日期; }
            set
            {
                _預定日期 = value;
                _預定日期.desc =  OrderType.預定日期;
            }
        }

        private attr _庫存天數;
        public attr 庫存天數
        {
            get { return _庫存天數; }
            set
            {
                _庫存天數 = value;
                _庫存天數.desc = "庫存天數";
            }
        }

        private attr _收貨日期;
        public attr 收貨日期
        {
            get { return _收貨日期; }
            set
            {
                _收貨日期 = value;
                _收貨日期.desc = MaterialType.收貨日期;
            }
        }

        private attr _STKInDate;
        public attr STKInDate
        {
            get { return _STKInDate; }
            set
            {
                _STKInDate = value;
                _STKInDate.desc =  MaterialType.入庫日期;
            }
        }

        private attr _有效期限;
        public attr 有效期限
        {
            get { return _有效期限; }
            set
            {
                _有效期限 = value;
                _有效期限.desc = MaterialType.有效期限;
            }
        }
        private attr _製造日期;
        public attr 製造日期
        {
            get { return _製造日期; }
            set
            {
                _製造日期 = value;
                _製造日期.desc = MaterialType.製造日期;
            }
        }

        private attr _榨汁日;
        public attr 榨汁日
        {
            get { return _榨汁日; }
            set
            {
                _榨汁日 = value;
                _榨汁日.desc = MaterialType.榨汁日;
            }
        }
       


        private attr _Details;
        public attr Details
        {
            get { return _Details; }
            set
            {
                _Details = value;
                _Details.desc = MaterialType.Details;
            }
        }

        private attr _ExtMessage1;
        public attr ExtMessage1
        {
            get { return _ExtMessage1; }
            set
            {
                _ExtMessage1 = value;
                _ExtMessage1.desc = MaterialType.ExtMessage1;
            }
        }
        private attr _ExtMessage2;
        public attr ExtMessage2
        {
            get { return _ExtMessage2; }
            set
            {
                _ExtMessage2 = value;
                _ExtMessage2.desc = MaterialType.ExtMessage2;
            }
        }
        private attr _FROM_LOC;
        public attr FROM_LOC
        {
            get { return _FROM_LOC; }
            set
            {
                _FROM_LOC = value;
                _FROM_LOC.desc = MaterialType.FROM_LOC;
            }
        }

        private attr _合約編號;
        public attr 合約編號
        {
            get { return _合約編號; }
            set
            {
                _合約編號 = value;
                _合約編號.desc = MaterialType.合約編號;
            }
        }
        private attr _合約明細名稱;
        public attr 合約明細名稱
        {
            get { return _合約明細名稱; }
            set
            {
                _合約明細名稱 = value;
                _合約明細名稱.desc = MaterialType.合約明細名稱;
            }
        }

        private attr _棧板類型;
        public attr 棧板類型
        {
            get { return _棧板類型; }
            set
            {
                _棧板類型 = value;
                _棧板類型.desc = MaterialType.棧板類型;
            }
        }
        private attr _租賃棧板;
        public attr 租賃棧板
        {
            get { return _租賃棧板; }
            set
            {
                _租賃棧板 = value;
                _租賃棧板.desc = MaterialType.租賃棧板;
            }
        }


        private attr _管制碼;
        public attr 管制碼
        {
            get { return _管制碼; }
            set
            {
                _管制碼 = value;
                _管制碼.desc = MaterialType.管制碼;
            }
        }
        public List<T> getDesc<T>()
        {
            var fieldValues = this.GetType().GetProperties();

            List<String> tmp = new List<String>();
            foreach (PropertyInfo info in fieldValues)
            {
                //var infot = (this.GetType().GetRuntimeProperty(f.Name)); 
                var value = info.GetValue(this, null);
                if (value != null)
                    tmp.Add(((attr)value).desc);
            }
            return tmp as List<T>;
        }
    }
    
    public class StkOutMaterial : MyMaterial
    {
       
        private attr _PickUpQuantity;
        public attr PickUpQuantity
        {
            get { return _PickUpQuantity; }
            set
            {
                _PickUpQuantity = value;
                _PickUpQuantity.desc = OrderType.PickUpQuantity;
            }
        }

        private attr _PickUpTotal;
        public attr PickUpTotal
        {
            get { return _PickUpTotal; }
            set
            {
                _PickUpTotal = value;
                _PickUpTotal.desc = OrderType.PickUpTotal;
            }
        }
        public StkOutMaterial()
        {
            StkInNo = new attr(null);
            OldStkInNo = new attr(null); 
            MaterialId = new attr(null);
            Name = new attr(null);

            合約編號 = new attr(null);
            合約明細名稱 =  new attr(null);
            棧板類型 =   new attr(null);
            租賃棧板 = new attr(null); 

            Location = new attr(null);
            CompanyName = new attr(null);
            
            Amount = new attr(null);
            Total = new attr(null); 
            Unit = new attr(null);

            收貨日期 = new attr(null); 
            STKInDate = new attr(null);
            預定日期 = new attr(null); 
            有效期限 = new attr(null);
            PickUpQuantity = new attr(null);
            PickUpTotal = new attr(null); 

            Details = new attr(null);
            ExtMessage1 = new attr(null);
            ExtMessage2 = new attr(null);
            製造日期 = new attr(null);
            榨汁日 = new attr(null);
            成分 = new attr(null);
            庫存天數 = new attr(null); 
            FROM_LOC = new attr(null);

            管制碼 = new attr(null);
        }

    }
    public class StkInMaterial : MyMaterial
    {
        
        public  StkInMaterial()
        {
            StkInNo = new attr(null);
            OldStkInNo = new attr(null); 
            MaterialId = new attr(null);
            Name = new attr(null);

            合約編號 = new attr(null);
            合約明細名稱 = new attr(null);
            棧板類型 = new attr(null);
            租賃棧板 = new attr(null);
            Location = new attr(null);
            CompanyName = new attr(null);
             
            Amount = new attr(null);
            Total = new attr(null); 
            Unit = new attr(null);
           
            收貨日期 = new attr(null);  //進貨日
            預定日期 = new attr(null); //預定入庫日期 
            STKInDate = new attr(null);    //入庫日期
            有效期限 = new attr(null);  //有效期限
            製造日期 = new attr(null);      
            榨汁日 = new attr(null); 
            Details = new attr(null);
            ExtMessage1 = new attr(null);
            ExtMessage2 = new attr(null);
            成分 = new attr(null);
            FROM_LOC = new attr(null);

            管制碼 = new attr(null);
        }
     


        
    }
    public class tClient
    {
        // Auto-Impl Properties for trivial get and set
        public string Name { get; set; }
    }

    //public class tTrxStockInList
    //{
    //    public String I01_StockInListId { get; set; }
    //    public String I02_OrderNo { get; set; }
    //    public String I03_Id_Material { get; set; }
    //    public DateTime I04_ScheduledTime { get; set; }
    //    public String I05_Status { get; set; }

    //    public DateTime C01_CreateTime { get; set; }
    //}/
}


