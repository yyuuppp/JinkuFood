using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
 
namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {

        #region ContractList

        //public void MoveToContractList(int mode, String 合約編號)
        //{

        //    string queryString = "";
           
           
        //    try
        //    {
        //        string _ConnectionString = Constr();
        //        if (mode==0)
        //            queryString = @"INSERT dbo.ContractList " +
        //                           "SELECT * FROM dbo.ContractListTmp " +
        //                           "WHERE 合約編號='" + 合約編號 + "'";
        //        else if (mode == 1)
        //            queryString = @"INSERT dbo.ContractListHistory " +
        //                           "SELECT * FROM dbo.ContractList " +
        //                           "WHERE 合約編號='" + 合約編號 + "'";
           

        //        DbConnection(_ConnectionString, queryString, new string[] { });
        //        LogWriter.WriteTraceLog("{MoveToContractList} " + queryString);
 
        //    }
        //    catch (Exception ex)
        //    {

        //        LogWriter.ShowErrMsg(ex);
        //        throw ex;
        //    }
        //    finally
        //    {
        //        LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString);
        //    }

        //}
        public void UpdateContractList狀態( String 合約編號, String 合約狀態)
        {
            string queryString = "";
            string _ConnectionString = Constr();
            String table =  "ContractList";
          
            
            queryString = "UPDATE  "  + table + "  SET 合約狀態='" + 合約狀態 + "'  where 合約編號='" + 合約編號 + "'";

            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{UpdateContractList狀態} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }


        }
       
        public virtual Boolean UpdateContractList(in String 合約編號, String 合約名稱, String 合約描述, String 稅額計算方式,
            String 客戶編號, String 客戶簡稱, String 業務人員, String 合約起始日, String 合約結束日, String 預估數量, String 預估放置天數, String 備註)
        {
            string queryString = "";
            string _ConnectionString = Constr();

            queryString = "UPDATE  ContractList SET 合約名稱=@DbData1, 合約描述=@DbData2,稅額計算方式=@DbData3, 客戶編號=@DbData4,客戶簡稱=@DbData5,業務人員=@DbData6,合約起始日=@DbData7,合約結束日=@DbData8,預估數量=@DbData9,預估放置天數=@DbData10, 備註=@DbData11 where 合約編號='" + 合約編號 + "'";

            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { 合約編號, 合約名稱, 合約描述 , 稅額計算方式 , 客戶編號 , 客戶簡稱, 業務人員, 合約起始日, 合約結束日, 預估數量, 預估放置天數, 備註 });
                LogWriter.WriteTraceLog("{UpdateContractList} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return false;

        }
        public virtual Boolean DeleteContractList( String 合約編號 = "")
        {
            string _ConnectionString = Constr();
            string condition = "1=1";
            string table =  "ContractList";
           

            if (!String.IsNullOrEmpty(合約編號)) condition += " AND 合約編號='" + 合約編號.Trim() + "' ";


            string queryString = "DELETE FROM dbo." + table + " WHERE " + condition;
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{DeleteContractList} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            return true;
        }
             

        //public virtual Boolean InsertContractList(String 合約編號, String 合約名稱, String 合約描述,
        //           String 合約狀態, String 稅額計算方式,
        //           String 客戶編號, String 客戶簡稱, String 業務人員, String 合約起始日, String 合約結束日, String 預估數量, String 預估放置天數, String 備註)

        //{
        //    string _ConnectionString = Constr();


        //    string queryString =
        //        " INSERT INTO  dbo.ContractList " +
        //        " ([合約編號],[合約名稱], [合約描述],[合約狀態],[稅額計算方式],[客戶編號],[客戶簡稱],[業務人員],[合約起始日],[合約結束日],[預估數量],[預估放置天數],[備註] ) " +
        //        " VALUES(@DbData0, @DbData1,  @DbData2,  @DbData3,  @DbData4,  @DbData5,  @DbData6,  @DbData7,  @DbData8,  @DbData9,  @DbData10,  @DbData11, @DbData12 )";

        //    try
        //    {
        //        DataTable dt = DbConnection(_ConnectionString, queryString, new string[] {
        //            合約編號, //1
        //            合約名稱,
        //            合約描述,合約狀態,
        //            稅額計算方式,
        //            客戶編號,
        //            客戶簡稱,
        //            業務人員,
        //            合約起始日,
        //            合約結束日,
        //            預估數量,
        //            預估放置天數,
        //            備註
        //        });
        //        LogWriter.WriteTraceLog("{InsertContractList} " + queryString);
        //    }
        //    catch (Exception ex)
        //    {
        //        LogWriter.ShowErrMsg(ex);
        //        throw ex;
        //    }
        //    return true;
        //}

        public virtual Boolean InsertContractList(String 合約編號, String 合約名稱, String 合約描述, 
            String 合約狀態,  String 稅額計算方式, 
            String 客戶編號, String 客戶簡稱, String 業務人員, String 合約起始日, String 合約結束日, String 預估數量, String 預估放置天數 , String 備註)

        {
            string _ConnectionString = Constr();


            string queryString =
                " INSERT INTO  dbo.ContractList " +
                " ([合約編號],[合約名稱], [合約描述],[合約狀態],[稅額計算方式],[客戶編號],[客戶簡稱],[業務人員],[合約起始日],[合約結束日],[預估數量],[預估放置天數],[備註] ) " +
                " VALUES(@DbData0, @DbData1,  @DbData2,  @DbData3,  @DbData4,  @DbData5,  @DbData6,  @DbData7,  @DbData8,  @DbData9,  @DbData10,  @DbData11, @DbData12 )";

            try
            {
                DataTable dt = DbConnection(_ConnectionString, queryString, new string[] {
                    合約編號, //1
                    合約名稱,
                    合約描述,合約狀態,
                    稅額計算方式,
                    客戶編號,
                    客戶簡稱,
                    業務人員,
                    合約起始日,
                    合約結束日,
                    預估數量,
                    預估放置天數,
                    備註
                });
                LogWriter.WriteTraceLog("{InsertContractList} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            return true;
        }

        //mode 0: edited 1:created 2:history 
        //virtual public DataTable GetContractList( String 合約編號 = "", String 客戶編號="", String 合約狀態="")
        //{
        //    DataTable d = null;
        //    string _ConnectionString = Constr();
        //    String condition = " 1=1 ";
        //    String table = "ContractList";
            

        //    if (!String.IsNullOrEmpty(合約編號.Trim())) condition += " AND 合約編號 = '" + 合約編號.Trim() + "'  ";
        //    if (!String.IsNullOrEmpty(客戶編號.Trim())) condition += " AND 客戶編號 = '" + 客戶編號.Trim() + "'  ";
        //    if (!String.IsNullOrEmpty(合約狀態.Trim())) condition += " AND 合約狀態 = '" + 合約狀態.Trim() + "'  ";

        //    string queryString = "SELECT  * FROM dbo." + table + "  WHERE " + condition;

        //    try
        //    {
        //        d = DbConnection(_ConnectionString, queryString, new string[] { });
        //        return d;
        //    }
        //    catch (Exception ex)
        //    {
        //        LogWriter.ShowErrMsg(ex);
        //        throw ex;
        //    }

        //    return d;
        //}

        virtual public DataTable GetContractList(String 合約編號 = "", String 客戶編號 = "", String 合約狀態 = "", DateTime? 檢查日期 =null)
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            String table = "ContractList";


            if (!String.IsNullOrEmpty(合約編號.Trim())) condition += " AND 合約編號 = N'" + 合約編號.Trim() + "'  ";
            if (!String.IsNullOrEmpty(客戶編號.Trim())) condition += " AND 客戶編號 = N'" + 客戶編號.Trim() + "'  ";
            if (!String.IsNullOrEmpty(合約狀態.Trim())) condition += " AND 合約狀態 = N'" + 合約狀態.Trim() + "'  ";
            if (檢查日期 != null)
            {
                condition += " AND 合約結束日 >= '" + ((DateTime)檢查日期).ToString("yyyy-MM-dd HH:mm:ss") + "'" ;
                condition += " AND 合約起始日 <= '" + ((DateTime)檢查日期).ToString("yyyy-MM-dd HH:mm:ss") + "'" ;
            }

            string queryString = "SELECT  * FROM dbo." + table + "  WHERE " + condition;

            try
            {
                d = DbConnection(_ConnectionString, queryString, new string[] { });
                return d;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return d;
        }


        #endregion


        #region ContractListDetail
        public virtual Boolean UpdateContractListDetail(in String 合約編號, in String 合約名稱, in String 合約明細名稱, String 合約明細描述,
            decimal 倉租單價 ,   String 倉租計價單位, String 倉租類型, decimal 入庫單價, decimal 出庫單價, String 入出庫計價單位, String 貨幣編號, String 備註)
        {
            string queryString = "";
            string _ConnectionString = Constr();

            queryString = "UPDATE  ContractListDetail SET 合約名稱=@DbData1, 合約明細名稱=@DbData2,合約明細描述=@DbData3, 倉租單價=@DbData4,倉租計價單位=@DbData5,倉租類型=@DbData6,入庫單價=@DbData7,出庫單價=@DbData8,入出庫計價單位=@DbData9,貨幣編號=@DbData10, 備註=@DbData11  where 合約編號='" + 合約編號 + "' AND 合約名稱='" + 合約名稱 + "' AND 合約明細名稱='" + 合約明細名稱 + "'" ;

            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { 合約編號, 合約名稱, 合約明細名稱, 合約明細描述, 倉租單價.ToString(), 倉租計價單位, 倉租類型, 入庫單價.ToString(), 出庫單價.ToString(), 入出庫計價單位, 貨幣編號, 備註  });
                LogWriter.WriteTraceLog("{UpdateContractListDetail} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return false;

        }
        public virtual Boolean DeleteContractListDetail(String 合約編號 = "", String 合約名稱="", String 合約明細名稱="")
        {
            string _ConnectionString = Constr();
            string condition = "1=1";

            if (!String.IsNullOrEmpty(合約編號.Trim())) condition += " AND 合約編號 = '" + 合約編號.Trim() + "'  ";
            if (!String.IsNullOrEmpty(合約名稱.Trim())) condition += " AND 合約名稱 = '" + 合約名稱.Trim() + "'  ";
            if (!String.IsNullOrEmpty(合約明細名稱.Trim())) condition += " AND 合約明細名稱 = '" + 合約明細名稱.Trim() + "'  ";
              

            string queryString = "DELETE FROM dbo.ContractListDetail WHERE " + condition;
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{DeleteContractListDetail} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            return true;
        }


        public virtual Boolean InsertContractListDetail(String 合約編號, String 合約名稱, String 合約明細名稱, String 合約明細描述,
            decimal 倉租單價 ,   String 倉租計價單位, String 倉租類型, decimal 入庫單價, decimal 出庫單價, String 入出庫計價單位, String 貨幣編號, String 備註)

        {
            string _ConnectionString = Constr();


            string queryString =
                " INSERT INTO  dbo.ContractListDetail " +
                " ([合約編號],[合約名稱], [合約明細名稱],[合約明細描述],[倉租單價]  ,[倉租計價單位],[倉租類型],[入庫單價],[出庫單價],[入出庫計價單位],[貨幣編號],[備註] ) " +
                " VALUES(@DbData0, @DbData1,  @DbData2,  @DbData3,  @DbData4,  @DbData5,  @DbData6,  @DbData7,  @DbData8,  @DbData9,  @DbData10,  @DbData11   )";

            try
            {
                DataTable dt = DbConnection(_ConnectionString, queryString, new string[] {
                    合約編號, //1
                    合約名稱,
                    合約明細名稱,
                    合約明細描述,
                    倉租單價.ToString(),  
                    倉租計價單位,
                    倉租類型,
                    入庫單價.ToString(),
                    出庫單價.ToString(),
                    入出庫計價單位,
                    貨幣編號,
                    備註
                });
                LogWriter.WriteTraceLog("{InsertContractListDetail} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            return true;
        }

        virtual public DataTable GetContractListDetail(String 合約編號 = "", String 合約名稱="", String 合約明細名稱="", String 合約明細描述="", String 合約狀態 = "", String 客戶編號="")
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            if (!String.IsNullOrEmpty(合約編號.Trim())) condition += "and 合約編號 = '" + 合約編號.Trim() + "'  ";
            if (!String.IsNullOrEmpty(合約名稱.Trim())) condition += "and 合約名稱 = '" + 合約名稱.Trim() + "'  ";
            if (!String.IsNullOrEmpty(合約明細名稱.Trim())) condition += "and 合約明細名稱 = '" + 合約明細名稱.Trim() + "'  ";
            if (!String.IsNullOrEmpty(合約明細描述.Trim())) condition += "and 合約明細描述 = '" + 合約明細描述.Trim() + "'  ";
            if (!String.IsNullOrEmpty(合約狀態.Trim())) condition += "and 合約狀態 = '" + 合約狀態.Trim() + "'  ";
            if (!String.IsNullOrEmpty(客戶編號.Trim())) condition += "and 客戶編號 = '" + 客戶編號.Trim() + "'  ";

            string queryString = "SELECT  * FROM dbo.ContractListDetailView where " + condition;

            try
            {
                d = DbConnection(_ConnectionString, queryString, new string[] { });
                return d;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return d;
        }

        #endregion
        #region ContractGoods

         

        public virtual Boolean UpdateContractGoods(String 合約編號,  String 合約名稱, String 合約明細名稱,   in String 物料編號 , in String 客戶編號)
        {
            string queryString = "";
            string _ConnectionString = Constr();

            queryString = "UPDATE  ContractGoods SET 合約編號=@DbData0, 合約名稱=@DbData1,合約明細名稱=@DbData2 where 物料編號='" + 物料編號 + "' And 客戶編號='" + 客戶編號 + "'" ;

            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { 合約編號, 合約名稱, 合約明細名稱  });
                LogWriter.WriteTraceLog("{UpdateContractGoods} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return false;

        }
        public virtual Boolean DeleteContractGoods(String 客戶編號="", String 合約編號 = "", String 合約明細名稱="",  String 物料編號="" )
        {
            string _ConnectionString = Constr();
            string condition = "1=1";

            if (!String.IsNullOrEmpty(客戶編號)) condition += " AND 客戶編號='" + 客戶編號.Trim() + "' ";
            if (!String.IsNullOrEmpty(合約編號)) condition += " AND 合約編號='" + 合約編號.Trim() + "' ";
            if (!String.IsNullOrEmpty(合約明細名稱)) condition += " AND 合約明細名稱='" + 合約明細名稱.Trim() + "' ";
            if (!String.IsNullOrEmpty(物料編號)) condition += " AND 物料編號='" + 物料編號.Trim() + "' ";
            

            string queryString = "DELETE FROM dbo.ContractGoods WHERE " + condition;
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{DeleteContractGoods} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            return true;
        }


        public virtual Boolean InsertContractGoods(String 客戶編號, String 合約編號, String 合約名稱, String 合約明細名稱 , String 物料編號, String 物料品名)

        {
            string _ConnectionString = Constr();


            string queryString =
                " INSERT INTO  dbo.ContractGoods " +
                " ([客戶編號], [合約編號],[合約名稱], [合約明細名稱],  [物料編號],[物料品名]  ) " +
                " VALUES(@DbData0, @DbData1,  @DbData2,  @DbData3,  @DbData4, @DbData5   )";

            try
            {
                DataTable dt = DbConnection(_ConnectionString, queryString, new string[] {
                    客戶編號,
                    合約編號, //1
                    合約名稱,
                    合約明細名稱,                    
                    物料編號,
                    物料品名
                });
                LogWriter.WriteTraceLog("{InsertContractGoods} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            return true;
        }

         
        virtual public DataTable GetContractGoods(String 合約狀態, String 客戶編號="", String 合約編號 = "", 
            String 合約名稱="", String 合約明細名稱="", String 物料編號="", String 物料品名=""  )
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 ";

            if (!String.IsNullOrEmpty(合約狀態.Trim())) condition += "and 合約狀態 = @DbData0  ";
            if (!String.IsNullOrEmpty(客戶編號.Trim())) condition += "and 客戶編號 = @DbData1  ";
            if (!String.IsNullOrEmpty(合約編號.Trim())) condition += "and 合約編號 = @DbData2  ";
            if (!String.IsNullOrEmpty(物料編號.Trim())) condition += "and 物料編號 = @DbData3  ";
            if (!String.IsNullOrEmpty(合約名稱.Trim())) condition += "and 合約名稱 = @DbData4  ";
            if (!String.IsNullOrEmpty(合約明細名稱.Trim())) condition += "and 合約明細名稱 = @DbData5  ";
            if (!String.IsNullOrEmpty(物料品名.Trim())) condition += "and 物料品名 like '%@DbData6%'  ";
            


            string queryString = "SELECT  * FROM dbo.ContractGoodsView where " + condition;

            try
            {
                d = DbConnection(_ConnectionString, queryString, new string[] { 合約狀態.Trim(), 客戶編號.Trim(), 合約編號.Trim(), 物料編號.Trim(), 合約名稱.Trim(), 合約明細名稱.Trim(), 物料品名.Trim() });
                return d;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            return d;
        }

        #endregion

     
        public DataTable GetJOINContractPrice(String 合約編號)
        {
            string _ConnectionString = Constr();
            string queryString =  
                 " SELECT a.合約編號, a.入庫單價  " +
                 " FROM dbo.ContractListDetail a " +
                 " INNER JOIN dbo.ContractList b " +
                 " ON a.合約編號 = b.合約編號 AND a.合約編號 = '" + 合約編號 + "'";
             
            try
            {
                DataTable dt = DbConnection(_ConnectionString, queryString, new string[] {                     
                });

                LogWriter.WriteTraceLog("{GetJOINContractPrice} " + queryString);
                return dt;                 
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
             
        }
    }
}
