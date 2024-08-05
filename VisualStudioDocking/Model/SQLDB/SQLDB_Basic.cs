using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisualStudioDocking.Model.SQLDB;
namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
        static protected String _Constr = "";
        public static String ServerStr = "";
        public static String Constr()
        {
            String StockType = ToolsShared.GetRegistData("Stock");

            String db名 = "TaiJinn";
            

            String tmp = ToolsShared.GetRegistData("server_engine");
            if (tmp == null) tmp = "";
            ServerStr = tmp;
            _Constr = @"Persist Security Info=False;Integrated Security=false;
                        User ID=PDA_USER;Password=wms; Initial Catalog=" + db名 + ";Server=";
            return _Constr + ServerStr;
        }
        public delegate void SQLStatusHandler(Boolean Connected);  //一個函式 Type
        static public event SQLStatusHandler onSQLStatusChange; //宣告物件 

        public static bool IsServerConnected( )
        {

            try
            {
                
                using (var connection = new SqlConnection(Constr()))
                {
                    var query = "select 1";
                    Console.WriteLine("Executing: {0}", query);

                    var command = new SqlCommand(query, connection);

                    connection.Open();
                    Console.WriteLine("SQL Connection successful.");

                    command.ExecuteScalar();
                    Console.WriteLine("SQL Query execution successful.");

                    return true; 
                }
            }
            catch (Exception ex)
            {
                return false; 
                Console.WriteLine("Failure: {0}", ex.Message);
            }
        }

        //https://stackoverflow.com/questions/3064846/use-event-and-delegate-in-subclass
        //宣告為virtual 使繼承的類型可以實作  
        protected virtual void OnSQLStatusChanged(Boolean Connected)
        {
            if (onSQLStatusChange != null)
            {
                onSQLStatusChange(Connected);
            }
        }

       

        public virtual object WebConfigurationManager { get; private set; }
         
        public bool ExIsReady()
        {

            Boolean connected = false;

            try
            {
                string strQuery_AllAttachments = "select 1 ";

                SqlDataAdapter adapter1 = new SqlDataAdapter();
                SqlCommand cmd1 = new SqlCommand();
                string _ConnectionString = Constr();
                using (SqlConnection objConn = new SqlConnection(_ConnectionString))
                {
                    cmd1.Connection = objConn;  // use connection object
                    cmd1.CommandText = strQuery_AllAttachments; // set query to use      
                    cmd1.Connection.Open();
                    connected = ((int)cmd1.ExecuteScalar()) == 1;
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
            
            return connected;


        }
    }
}
