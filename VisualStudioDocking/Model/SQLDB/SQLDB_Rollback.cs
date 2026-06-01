using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisualStudioDocking.Model.SQLDB;
namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
        public SqlConnection Connection { get => _Connection; set => _Connection = value; }
        private SqlConnection _Connection;

        private SqlTransaction _transaction;
        private SqlTransaction Transaction
        {
            get
            {
                return _transaction;
            }
            set
            {
                _transaction = value;
            }
        }



        public void Initialize()
        {
            Connection = new SqlConnection(Constr());
        }


        public void BeginTransaction()
        {
            // Open the connection, if needed
            if (Connection.State != ConnectionState.Open)
                Connection.Open();
            // Create the transaction and assign it to the Transaction property
            Transaction = this.Connection.BeginTransaction();
            // Attach the transaction to the Adapters
            //foreach (SqlCommand command in this.CommandCollection)
            // {
            //     command.Transaction = this.Transaction;
            // }
            // this.Adapter.InsertCommand.Transaction = this.Transaction;
            // this.Adapter.UpdateCommand.Transaction = this.Transaction;
            // this.Adapter.DeleteCommand.Transaction = this.Transaction;

        }
        public void CommitTransaction()
        {
            // Commit the transaction
            this.Transaction.Commit();
            // Close the connection
            this.Connection.Close();
        }
        public void RollbackTransaction()
        {
            // Rollback the transaction
            this.Transaction.Rollback();
            // Close the connection
            this.Connection.Close();
        }
        public void Finalize()
        {
            this.Transaction.Dispose();
            this.Transaction = null;
            this.Connection.Close();
            this.Connection = null;
        }

        public enum TransactionType
        {
            Enabled, Disabled
        }
        public TransactionType TransType { get => transType; set => transType = value; }

        private TransactionType transType = TransactionType.Disabled;
        public void SetTransType(TransactionType type)
        {
            this.TransType = type;
        }
        public DataTable DbConnection(string _ConnectionString, string queryString, string[] DataInArry)
        {
            MyStaticValues.semaphore_db.WaitOne();

            Boolean connected = true;
            DataTable dt = null;//輸出
            String result = "";

            try
            {
                //for 其他原本的連線使用  
                if (TransType == TransactionType.Disabled)
                {

                    Connection = null; //先把前面的清掉  
                    Connection = new SqlConnection(Constr());
                    Connection.Open();
                }
                SqlCommand cmd = new SqlCommand(queryString, Connection);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Clear();

                if (TransType == TransactionType.Enabled)
                    cmd.Transaction = this.Transaction;

                //參數設定
                int i = 0;
                foreach (var p in DataInArry)
                {
                    SqlParameter sp = new SqlParameter("@DbData" + i, SqlDbType.NVarChar, 255)
                    {
                        Value = p
                    };

                    cmd.Parameters.Add(sp);

                    //cmd.Parameters.AddWithValue("@DbData" + i, p); 

                    //cmd.Parameters.Add(new SqlParameter("@DbData" + i, p));
                    // Console.WriteLine(" [DbConnection] queryString {0}",  p );
                    i++;
                }


                SqlDataReader dr = cmd.ExecuteReader();
                dt = new DataTable();
                dt.Load(dr);
                dr.Close();

                //for 其他原本的連線使用  
                if (TransType == TransactionType.Disabled)
                {
                    if (Connection != null) Connection.Close();
                    Connection = null;
                }
            }
            catch (SqlException sqlex)
            {
                connected = false;

                //Tools.ShowMsgBox("SQL DB連線異常, 請設定伺服器引擎!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                //LogWriter.WriteExceptionLog(sqlex);
                result = "Error";

                MyStaticValues.semaphore_db.Release();

                throw sqlex;
            }
            catch (Exception ex)
            {
                //LogWriter.ShowErrMsg(ex);
                result = "Error";
                MyStaticValues.semaphore_db.Release();
                throw ex;
            }
            finally
            {
                String lower = queryString.ToLower();
                //if (lower.Contains("select") == false)
                //    LogWriter.WriteDBTrxLog("[" + result + "]" + queryString);
            }

            MyStaticValues.semaphore_db.Release();

            OnSQLStatusChanged(connected);

            MyStaticValues.db_inline = connected;

            return dt;
        }
    }
}
