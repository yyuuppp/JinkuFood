using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZXing.QrCode.Internal;
using System.Security.Policy;

namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
       // public static String WMSPath =  "TaiJinnWMS";

        //public static String 儲位編號檔案名稱 = "LocationFile.xlsx";
        public static String 單筆標籤範本檔案 = "單筆標籤範本檔案.xlsx";
        public static String 群組標籤範本檔案 = "群組標籤範本檔案.xlsx";
        public static String 出貨單範本檔案 = "出貨單範本.xlsx";
        public static String QRCode檔案 = "qrcode.jpg";
        public static String Tag檔案 = "tag.jpg"; 

        //public static String[] 範本列表 = {  儲位編號檔案名稱  , 單筆標籤範本檔案, 群組標籤範本檔案, 
        //                               出貨單範本檔案 };


        private static String WMSPath()
        {
            return MyStaticValues.資料庫名稱 + "WMS"; 
        }
        public static String Get出庫單範本檔案()
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + WMSPath() + "\\";

            if (!Directory.Exists(path))
            {
                DirectoryInfo di = Directory.CreateDirectory(path);
            }
            return path + 出貨單範本檔案;
        }
        public static String GetTagImage檔案()
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + WMSPath() + "\\";

            if (!Directory.Exists(path))
            {
                DirectoryInfo di = Directory.CreateDirectory(path);
            }
            return path + Tag檔案;
        }
        public static String GetQRCodeImage檔案()
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + WMSPath() + "\\";

            if (!Directory.Exists(path))
            {
                DirectoryInfo di = Directory.CreateDirectory(path);
            }
            return path + QRCode檔案;
        }
        public static String Get單筆標籤範本檔案FilePath()
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + WMSPath() + "\\";

            if (!Directory.Exists(path))
            {
                DirectoryInfo di = Directory.CreateDirectory(path);
            }
            return path + 單筆標籤範本檔案;
        }
        public static String Get群組標籤範本檔案FilePath()
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + WMSPath() + "\\";

            if (!Directory.Exists(path))
            {
                DirectoryInfo di = Directory.CreateDirectory(path);
            }
            return path + 群組標籤範本檔案;
        }
       
    }
}
