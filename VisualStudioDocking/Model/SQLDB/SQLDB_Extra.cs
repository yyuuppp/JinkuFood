using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
      

        public virtual void ReleaseLocationTableLockKey()
        {
            try
            {
                string _ConnectionString = Constr();
                String queryString = "select * from dbo.LocationTableLock";
                DataTable d;
                d = DbConnection(_ConnectionString, queryString, new string[] { });
                String LockKey = "";
                String LockTime = "";
                DataRow row = d.Rows[0];
                LockKey = row["LockKey"].ToString();
                LockTime = row["LockTime"].ToString();
                queryString = "UPDATE dbo.LocationTableLock SET LockKey='false' ," +
                         " LockTime=''";
                DbConnection(_ConnectionString, queryString, new string[] { });
                //LogWriter.WriteDBTrxLog("{ReleaseLocaqtionTableLockKey} " + queryString);
            }
            catch (Exception ex)
            {
                //LogWriter.WriteDBTrxLog(ex.Message);
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

        }
        public virtual void GetLocationTableLockKey()
        {
            string _ConnectionString = Constr();
            String queryString = "select * from dbo.LocationTableLock";
            DataTable d;
            while (true)
            {
                String LockKey = "";
                String LockTime = "";

                d = DbConnection(_ConnectionString, queryString, new string[] { });
                if (d.Rows.Count > 0)
                {
                    foreach (DataRow row in d.Rows)
                    {
                        LockKey = row["LockKey"].ToString();
                        LockTime = row["LockTime"].ToString();
                    }
                    if (LockKey.Equals("False") || (LockKey.Equals("")))
                    {
                        //yyyy-MM-dd HH:mm:ss

                        queryString = "UPDATE dbo.LocationTableLock SET LockKey='True' ," +
                            " LockTime='" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                        DbConnection(_ConnectionString, queryString, new string[] { });
                        //LogWriter.WriteDBTrxLog("{GetLocationTableLockKey} " + queryString);
                        break;
                    }
                    else
                    {

                        DateTime dt = DateTime.Parse(LockTime);  //DateTime.ParseExact(LockTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                        if ((DateTime.Now - dt).TotalSeconds > 5) // 等5秒鐘 
                        {  //超時太久 reset. 

                            queryString = "UPDATE dbo.LocationTableLock SET LockKey='True' ," +
                           " LockTime='" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                            DbConnection(_ConnectionString, queryString, new string[] { });
                            //LogWriter.WriteDBTrxLog("{GetLocationTableLockKey} " + queryString);
                            break;
                        }
                    }
                }
            }
        }

    }
}
