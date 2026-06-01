using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.IO;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows;
using System.Data;
using System.ComponentModel;


using System.Globalization;
 
using System.Threading;

namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
        public static String JAHerWMSPath = "JAHerWMS";
        public static String 儲位編號檔案名稱 = "LocationFile.xlsx";

        public static String 儲位編號檔案名稱TSA = "LocationFileTSA.xlsx";
        public static String 儲位編號檔案名稱TSB = "LocationFileTSB.xlsx";
        public static String 儲位編號檔案名稱TSC = "LocationFileTSC.xlsx";

        public static String 請款單檔案名稱 = "請款單範本.xlsx";
        public static String 請款單雜項檔案名稱 = "請款雜項單範本.xlsx";
        public static String 庫存統計單檔案名稱 = "庫存統計單範本.xlsx";//合約庫存
        public static String 日出入明細範本名稱 = "日出入明細範本.xlsx";
        public static String 日出入明細範本名稱_依日期排列 = "日出入明細範本_依日期排列.xlsx";
        public static String 入庫明細範本名稱 = "入庫明細範本.xlsx";

        public static String 出庫明細範本名稱 = "出庫明細範本.xlsx";
        public static String 庫存表範本名稱 = "庫存表範本.xlsx"; //客戶端_庫存明細
        public static String 歷史庫存範本名稱 = "歷史庫存範本.xlsx"; //歷史某日 客戶端_庫存明細
        public static String 入庫簽單 = "入庫簽單.xlsx";
        public static String 出庫簽單 = "出庫簽單.xlsx";

        

        public static String[] 範本列表 = { 儲位編號檔案名稱, 儲位編號檔案名稱TSA, 儲位編號檔案名稱TSB, 儲位編號檔案名稱TSC,
            請款單檔案名稱, 請款單雜項檔案名稱,
            庫存統計單檔案名稱, 日出入明細範本名稱 ,日出入明細範本名稱_依日期排列,  入庫明細範本名稱, 出庫明細範本名稱,
            庫存表範本名稱, 歷史庫存範本名稱, 入庫簽單, 出庫簽單 };

        public String GetLocationFilePath()
        {
            if (MyStaticValues.login_公司別 == 登入公司別.TsunChuA || MyStaticValues.login_公司別 == 登入公司別.TsunChuB || MyStaticValues.login_公司別 == 登入公司別.TsunChuC)
            {
                JAHerWMSPath = "TsunChuWMS";
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.Taijinn || MyStaticValues.login_公司別 == 登入公司別.GinXian )
            {
                JAHerWMSPath = "TaijinnWMS";
            }
            else
            {
                JAHerWMSPath = "JAHerWMS";
            }
            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + JAHerWMSPath + "\\";

            if (Directory.Exists(path))
            {

            }
            else
            {
                DirectoryInfo di = Directory.CreateDirectory(path);
            }

            if (MyStaticValues.login_公司別 == 登入公司別.TsunChuA)
            {
                return path + 儲位編號檔案名稱TSA;

            }
            else if (MyStaticValues.login_公司別 == 登入公司別.TsunChuB)
            {
                return path + 儲位編號檔案名稱TSB;
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.TsunChuC)
            {
                return path + 儲位編號檔案名稱TSC;
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.GinXian)
            {
                return path + 儲位編號檔案名稱;
            }
            else
            {
                return path + 儲位編號檔案名稱;
            }
        }
        public String GetEnvFolderPath()
        {
            if (MyStaticValues.login_公司別 == 登入公司別.TsunChuA || MyStaticValues.login_公司別 == 登入公司別.TsunChuB || MyStaticValues.login_公司別 == 登入公司別.TsunChuC)
            {
                JAHerWMSPath = "TsunChuWMS";
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.Taijinn || MyStaticValues.login_公司別 == 登入公司別.GinXian)
            {
                JAHerWMSPath = "TaijinnWMS";
            }
            else
            {
                JAHerWMSPath = "JAHerWMS";
            }

            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + JAHerWMSPath + "\\";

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
                    ////需下載新檔案 
                    //if (file.Exists == true)
                    //{
                    //    file.Delete();
                    //}
                }

                if ((t != null) && (t.Rows.Count > 0))
                {
                    //下載新檔案 
                    SaveAttachment(file.FullName, t.Rows[0]["id"].ToString());
                }
            }
        }
        public virtual void DownloadLocationFile()
        {
            // Thread thread1 = new Thread(() =>
            //  {

            FileInfo file = new FileInfo(GetLocationFilePath());

            string[] tmp = new string[] { 儲位編號檔案名稱, 儲位編號檔案名稱TSA, 儲位編號檔案名稱TSB, 儲位編號檔案名稱TSC };

            foreach (var a in tmp)
            {

                DataTable t = GetDocument(a);
                if (file.Exists)
                {
                    DateTime 本地端檔案日期 = file.LastWriteTime;

                    if ((t != null) && (t.Rows.Count > 0))
                    {
                        DateTime DB端檔案日期 = DateTime.Parse(t.Rows[0]["createTime"].ToString());
                        if (DateTime.Compare(本地端檔案日期, DB端檔案日期) >= 0) return;

                    }
                    //需下載新檔案 
                    if (file.Exists == true)
                    {
                        file.Delete();
                    }
                }

                if ((t != null) && (t.Rows.Count > 0))
                {
                    //下載新檔案 
                    SaveAttachment(GetLocationFilePath(), t.Rows[0]["id"].ToString());
                }

                if (MyStaticValues.login_公司別 == 登入公司別.Taijinn) //草屯的下載一個就好了 
                    break;
            }



            // });
            // thread1.Start();
        }

        public virtual void CreateAttachment(string strFile) //儲位建構 呼叫用 把file放到DB上 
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
