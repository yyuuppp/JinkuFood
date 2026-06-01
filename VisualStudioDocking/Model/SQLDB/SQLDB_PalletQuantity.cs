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

        public DataTable GetPalletType() //目前沒用到此function 
        {
            string _ConnectionString = Constr();
            string queryString = "SELECT  * FROM dbo.PalletType " ;
            DataTable d = null ; 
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
        public virtual Boolean DeletePalletQuantity(String 客戶編號 = "", String 物料編號 = "", String 棧板類型 = "")
        {
            string _ConnectionString = Constr();
            string condition = "1=1";
            if (!String.IsNullOrEmpty(客戶編號.Trim())) condition += " AND 客戶編號 = '" + 客戶編號.Trim() + "'  ";
            if (!String.IsNullOrEmpty(物料編號.Trim())) condition += " AND 物料編號 = '" + 物料編號.Trim() + "'  ";
            if (!String.IsNullOrEmpty(棧板類型)) condition += " AND 棧板類型='" + 棧板類型.Trim() + "' ";
            string queryString = "DELETE FROM dbo.PalletQuantity WHERE " + condition;
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{DeletePalletQuantity} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            return true;
        }
        virtual public DataTable GetPalletQuantity(String 客戶編號="", String 物料編號="", String 棧板類型 = "")
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 ";

            if (!String.IsNullOrEmpty(客戶編號.Trim())) condition += " AND 客戶編號 = '" + 客戶編號.Trim() + "'  ";
            if (!String.IsNullOrEmpty(物料編號.Trim())) condition += " AND 物料編號 = '" + 物料編號.Trim() + "'  ";
            if (!String.IsNullOrEmpty(棧板類型.Trim())) condition += " AND 棧板類型 = '" + 棧板類型.Trim() + "'  ";           
            string queryString = "SELECT  * FROM dbo.PalletQuantity WHERE " + condition;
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

        public virtual Boolean UpdatePalletQuantity(in String 客戶編號, in String 物料編號, in String 棧板類型, float 商品數量)
        {
            string queryString = "";
            string _ConnectionString = Constr();

            queryString = "UPDATE  PalletQuantity SET 商品數量=@DbData0 where 物料編號='" + 物料編號 + "' AND 棧板類型='" + 棧板類型 + "' AND　客戶編號='" + 客戶編號 + "'" ;

            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { 商品數量.ToString() });
                LogWriter.WriteTraceLog("{UpdatePalletQuantity} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return false;

        }

        public virtual Boolean InsertPalletQuantity(String 客戶編號, String 物料編號 , String 物料品名, String 棧板類型, float 商品數量)
        {
            string _ConnectionString = Constr();
            string queryString = " INSERT INTO dbo.PalletQuantity ([客戶編號],[物料編號],[物料品名], [棧板類型],[商品數量]) VALUES(@DbData0, @DbData1, @DbData2, @DbData3, @DbData4)";
            try
            {
                DataTable dt = DbConnection(_ConnectionString, queryString, new string[] {
                    客戶編號,
                    物料編號,物料品名,
                    棧板類型, //1
                    商品數量.ToString()  //2 
                });
                LogWriter.WriteTraceLog("{InsertPalletQuantity} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            return true;
        }


    }
}
