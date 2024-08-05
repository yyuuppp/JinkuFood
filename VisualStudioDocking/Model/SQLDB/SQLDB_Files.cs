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
        public static String WMSPath = "TaiJinnWMS";

        public static String 儲位編號檔案名稱 = "LocationFile.xlsx";
        public static String 單筆標籤範本檔案 = "單筆標籤範本檔案.xlsx";
        public static String 群組標籤範本檔案 = "群組標籤範本檔案.xlsx";
        public static String QRCode檔案 = "qrcode.jpg";
        public static String Tag檔案 = "tag.jpg"; 

        public static String[] 範本列表 = { 儲位編號檔案名稱  , 單筆標籤範本檔案, 群組標籤範本檔案 };


        public static String GetTagImage檔案()
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + WMSPath + "\\";

            if (!Directory.Exists(path))
            {
                DirectoryInfo di = Directory.CreateDirectory(path);
            }
            return path + Tag檔案;
        }
        public static String GetQRCodeImage檔案()
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + WMSPath + "\\";

            if (!Directory.Exists(path))
            {
                DirectoryInfo di = Directory.CreateDirectory(path);
            }
            return path + QRCode檔案;
        }
        public static String Get單筆標籤範本檔案FilePath()
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + WMSPath + "\\";

            if (!Directory.Exists(path))
            {
                DirectoryInfo di = Directory.CreateDirectory(path);
            }
            return path + 單筆標籤範本檔案;
        }
        public static String Get群組標籤範本檔案FilePath()
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + WMSPath + "\\";

            if (!Directory.Exists(path))
            {
                DirectoryInfo di = Directory.CreateDirectory(path);
            }
            return path + 群組標籤範本檔案;
        }
        public String GetLocationFilePath()
        {                        
            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + WMSPath + "\\";
            if (!Directory.Exists(path))            
            {
                DirectoryInfo di = Directory.CreateDirectory(path);
            }           
            return path + 儲位編號檔案名稱;
            
        }
        public String GetEnvFolderPath()
        {
             
            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + WMSPath + "\\";

            if (Directory.Exists(path))
            {

            }
            else
            {
                DirectoryInfo di = Directory.CreateDirectory(path);
            }
            return path;

        }
        public void DeleteEverythingExcept(String strDirLocalt)
        {
            try
            {
                string[] filePaths = Directory.GetFiles(strDirLocalt);
                foreach (string filePath in filePaths)
                {
                    FileInfo f = new FileInfo(filePath);
                    var name = f.Name;
                    Boolean notDelete = false;
                    for (int i = 0; i < 範本列表.Length; i++)
                    {
                        if (name.Equals(範本列表[i]))
                        {
                            notDelete = true;
                        }
                        //if (!name.Equals(日出入明細範本名稱) && !name.Equals(儲位編號檔案名稱) && !name.Equals(請款單檔案名稱) && !name.Equals(請款單雜項檔案名稱) && !name.Equals(庫存統計單檔案名稱) && (f.Extension.Equals(".xls") || f.Extension.Equals(".xlsx")))
                        //{
                        //    File.Delete(filePath);
                        //}
                    }
                    if (notDelete == false && (f.Extension.Equals(".xls") || f.Extension.Equals(".xlsx")))
                    {
                        File.Delete(filePath);
                    }

                }
            }
            catch (IOException)
            {

            }
        }
        public DataTable GetDocument(String fname)
        {
            Boolean connected = false;
            DataTable table = new DataTable();
            try
            {
                string strQuery_AllAttachments = "select * from [Documents] WHERE fileName='" + fname + "' ORDER BY ID DESC ";

                SqlDataAdapter adapter1 = new SqlDataAdapter();
                SqlCommand cmd1 = new SqlCommand();
                string _ConnectionString = Constr();
                using (SqlConnection objConn = new SqlConnection(_ConnectionString))
                {
                    cmd1.Connection = objConn;  // use connection object
                    cmd1.CommandText = strQuery_AllAttachments; // set query to use
                    adapter1.MissingSchemaAction = MissingSchemaAction.AddWithKey;  //grab schema
                    adapter1.SelectCommand = cmd1; //
                    adapter1.Fill(table);  // fill the data table as specified           
                    connected = true;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                //return null;
            }

            if (onSQLStatusChange != null)
                onSQLStatusChange(connected);
            MyStaticValues.db_inline = connected;

            return table;
        }
        public void Download範本File()
        {
            DeleteEverythingExcept(GetEnvFolderPath());

            for (int i = 0; i < 範本列表.Length; i++)
            {
                FileInfo file = new FileInfo(GetEnvFolderPath() + 範本列表[i]);
                DataTable t = GetDocument(範本列表[i]);

                if (file.Exists)
                {
                    DateTime 本地端檔案日期 = file.LastWriteTime;

                    if ((t != null) && (t.Rows.Count > 0))
                    {
                        DateTime DB端檔案日期 = DateTime.Parse(t.Rows[0]["createTime"].ToString());
                        //local的資料比較新 不用下載  
                        if (DateTime.Compare(本地端檔案日期, DB端檔案日期) >= 0) continue;
                        //local資料太舊 需下載新檔案 
                        file.Delete();
                    }
                   
                }

                if ((t != null) && (t.Rows.Count > 0))
                {
                    //下載新檔案 
                    SaveAttachment(file.FullName, t.Rows[0]["id"].ToString());
                }
            }
        }
        public void CreateAttachment(string strFile) //儲位建構 呼叫用 把file放到DB上 
        {
            Boolean connected = false;
            try
            {
                FileInfo file = new FileInfo(strFile);
                string strQuery_AllAttachments_AllFields = "select * from [Documents]";
                string _ConnectionString = Constr();
                using (SqlConnection objConn = new SqlConnection(_ConnectionString))
                {
                    SqlDataAdapter objAdapter = new SqlDataAdapter(strQuery_AllAttachments_AllFields, objConn);
                    objAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                    SqlCommandBuilder objCmdBuilder = new SqlCommandBuilder(objAdapter);
                    DataTable objTable = new DataTable();
                    FileStream objFileStream = new FileStream(strFile, FileMode.Open, FileAccess.Read);
                    int intLength = Convert.ToInt32(objFileStream.Length);
                    byte[] objData;
                    objData = new byte[intLength];
                    DataRow objRow;
                    string[] strPath = strFile.Split(Convert.ToChar(@"\"));
                    objAdapter.Fill(objTable);

                    objFileStream.Read(objData, 0, intLength);
                    objFileStream.Close();

                    objRow = objTable.NewRow();
                    objRow["fileName"] = strPath[strPath.Length - 1]; //clip the full path - we just want last part!
                    objRow["fileSize"] = intLength / 1024; // KB instead of bytes
                    objRow["createTime"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");// file.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss");
                    objRow["attachment"] = objData;  //our file
                    objTable.Rows.Add(objRow); //add our new record
                    objAdapter.Update(objTable);
                    connected = true;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);

            }

            if (onSQLStatusChange != null)
                onSQLStatusChange(connected);
            MyStaticValues.db_inline = connected;
        }

        private void SaveAttachment(String strFileToSave, String strId)
        {
            try
            {
                if (!string.IsNullOrEmpty(strId))
                {
                    string strQuery_GetAttachmentById = "select * from [Documents] where [id] = @attachId";
                    string _ConnectionString = Constr();
                    using (SqlConnection objConn = new SqlConnection(_ConnectionString))
                    {
                        SqlCommand sqlCmd = new SqlCommand(strQuery_GetAttachmentById, objConn);
                        sqlCmd.Parameters.AddWithValue("@attachId", strId);
                        SqlDataAdapter objAdapter = new SqlDataAdapter(sqlCmd);
                        DataTable objTable = new DataTable();
                        DataRow objRow;
                        objAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                        SqlCommandBuilder sqlCmdBuilder = new SqlCommandBuilder(objAdapter);
                        objAdapter.Fill(objTable);
                        objRow = objTable.Rows[0];

                        byte[] objData;
                        objData = (byte[])objRow["attachment"];

                        FileStream objFileStream = new FileStream(strFileToSave, FileMode.Create, FileAccess.Write);
                        objFileStream.Write(objData, 0, objData.Length);
                        objFileStream.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
    }
}
