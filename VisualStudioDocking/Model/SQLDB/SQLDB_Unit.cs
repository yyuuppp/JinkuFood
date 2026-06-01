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

         public DataTable GetUnit(String 單位)
        {
            if (單位.Contains("'"))
                單位 = 單位.Replace("'", "''");

            DataTable d = null;
            string _ConnectionString = Constr();
            string queryString = "SELECT  * FROM dbo.Unit where 單位='" + 單位 + "'";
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
         public DataTable GetUnit( )
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            
            string queryString = "SELECT  * FROM dbo.Unit";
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
      
        
        public Boolean CheckUnitExists(string 單位)
        {

            if (單位.Contains("'"))
                單位 = 單位.Replace("'", "''");

            DataTable d = null;
            string _ConnectionString = Constr();
            string queryString = "SELECT  * FROM dbo.Unit where 單位='" + 單位 + "'";
            try
            {
                d = DbConnection(_ConnectionString, queryString, new string[] { });
                if (d == null) return false;
                if (d.Rows.Count == 0) return false;
                return true;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

        }
        public Boolean DeleteUnit(String 單位)
        {
            string _ConnectionString = Constr();

            string queryString = "DELETE FROM dbo.Unit WHERE 單位='" + 單位 + "' "; 
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{DeleteUnit} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }
            return true;
        }
        
        public Boolean InsertUnit(String unit )
        {
            if (unit.Contains("'"))
                unit = unit.Replace("'", "''");
            

            string _ConnectionString = Constr();
            string queryString =
                " INSERT INTO  dbo.Unit  ([單位] ) VALUES ('" +
                unit + "'" + 
                ")";

            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{InsertUnit} " + queryString);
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
