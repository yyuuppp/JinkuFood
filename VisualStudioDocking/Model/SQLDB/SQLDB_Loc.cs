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
using System.Windows.Forms;
 

namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
        virtual public Boolean CheckMaterialExistInLoc(String 位置)
        {
            DataTable dt = null;
            
            try
            { 
                string _ConnectionString = Constr();
                string queryString =
                    "SELECT  * FROM dbo.Material  WHERE  " + MaterialType.Location + "='" + 位置.Trim() + "' and 數量>0 ";
                dt = DbConnection(_ConnectionString, queryString, new string[] { });               
            }
            
            catch (Exception ex)
            {
                //RadMessageBox.Show("CheckMaterialExistInLoc失敗!", "錯誤!", MessageBoxButtons.OK, RadMessageIcon.Error);
                LogWriter.ShowErrMsg(ex);
                return false;
            }
            if (dt == null) return false;
            if (dt.Rows.Count > 0) return true;
            else return false;
        }
        virtual public Boolean CheckLocExist(String 位置)
        {
            DataTable dt = null;
            try
            {
                string _ConnectionString = Constr();
                string queryString =  "SELECT  * FROM dbo.Loc  WHERE  位置='" + 位置.Trim() + "'";

                dt = DbConnection(_ConnectionString, queryString, new string[] { });
            }

            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                return false;
            }
            if (dt == null) return false;
            if (dt.Rows.Count > 0) return true;
            else return false;
        }

        public virtual DataTable GetLocationInfo(String location="")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string condition = "1=1";
            if (!String.IsNullOrEmpty(location)) condition += " AND 位置='" + location + "'"; 
            string queryString = "SELECT * FROM dbo.Loc WHERE " + condition ;

            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return dt;
        }
        virtual public DataTable GetLocations(String 標籤="")
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            string condition = " 1=1 ";
            if (!String.IsNullOrEmpty(標籤)) condition += " AND 標籤='" + 標籤 + "'"; 
            string queryString = " SELECT * FROM dbo.Loc WHERE " + condition ;
            try
            {
                d = DbConnection(_ConnectionString, queryString, new string[] { });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return d;
        }
        public virtual Boolean UpdateLocInfo(String locationid)
        {
            if (locationid == "") return false;

            string _ConnectionString = Constr();

            if (locationid.Contains("'"))
                locationid = locationid.Replace("'", "''");


            string queryString = string.Format("UPDATE Loc SET "
                    + MaterialType.Location + "='" + locationid + "'  " +
                       "WHERE   " + MaterialType.Location + "='" + locationid + "' ");

           // Tools.ShowStatusLabel(statusStrip, toolStripStatusLabel, MsgTag.LOG,
           //              "新增 位置=[" + locationid + "] ");
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{UpdateLocInfo} " + queryString);
                return true;

            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }
        }
        public virtual Boolean InsertLoc(String locationid, String 標籤)
        {
            string _ConnectionString = Constr();
          

            string queryString =
                " INSERT INTO  dbo.Loc  ([位置],[標籤]) VALUES ('" +
                locationid.Trim()  + "','" + 標籤 + 
                "')";
            
           // Tools.ShowStatusLabel(statusStrip, toolStripStatusLabel,  MsgTag.LOG,
            //              "新增 位置=[" + locationid + "]");
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{InsertLoc} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }


            return true;
        }
        public virtual Boolean DeleteLoc_All()
        {
            string _ConnectionString = Constr();
            string queryString = "DELETE  FROM dbo.Loc ";
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{DeleteLoc_All} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }
            return true;
        }

    }
}
