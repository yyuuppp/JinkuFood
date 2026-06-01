using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace VisualStudioDocking.Model
{
    public static class MyStaticValues
    {
        public static 登入公司別 login_公司別 { get; set; }
        public static String 資料庫名稱 { get; set; }
        public static Boolean Support_PagingDataGrid{ get; set; }

        public static Boolean 支援PDA { get; set; }
        public static Boolean 支援需求單 { get; set; }

        public static Boolean 支援出庫單 { get; set; }
        public static Boolean 支援製令單 { get; set; }        
        public static Boolean 支援後退式 { get; set; }
        public static Boolean 支援手動新增儲位 { get; set; }
        public static Boolean 支援人員群組 { get; set; }  

        public static Boolean 支援儲位總表 { get; set; }

        public static Boolean 支援客戶 { get; set; }

        public static Boolean 支援供應商 { get; set; }

        public static Boolean 支援進出庫總表 { get; set; }

        public static Boolean 支援挪位 { get; set; }

        public static Boolean 支援印表機列印標籤 { get; set; }

        public static Boolean 入庫單顯示客戶編號 { get; set; }
        public static Boolean 入庫單必填客戶編號 { get; set; } 


        //public static 倉儲種類 倉儲種類 { get; set; } = 倉儲種類.BACKEND; 

        public static String 連線主機 = "127.0.0.1";
        public static int 連線埠口 = 1433;

        public static String 印表機IP = ""; 
        public static int 印表機埠口 = 9100;

        public static Boolean 印表機USB = false; 
        public static Semaphore semaphore = new Semaphore(1, 1);    //for logwriter 
        public static Semaphore semaphore_db = new Semaphore(1, 1); //for db 

        public static 物料編號種類 my物料編號種類 = 物料編號種類.FROM_SELF_DEFINED; 
        public static Boolean db_inline { get; set; }
        public static Boolean usr_inline { get; set; }  //剛開始登入頁面用離線模式進來  ==> 沒用了 
       
        public static ListViewItem msg_list_view;
        public static Stack<String> received_messages = new Stack<String>();
        public static Dictionary<string, string> MyDicInit = new Dictionary<string, string>();

        private static ReaderWriterLockSlim cacheLock = new ReaderWriterLockSlim();
        private static Boolean Connected { get; set; } = false; 
        public static Boolean ReadConnection()
        {
            cacheLock.EnterReadLock();
            try
            {
                return Connected;
            }
            finally
            {
                cacheLock.ExitReadLock();
            }
        }

        public static void WriteConnection(Boolean value)
        {
            cacheLock.EnterWriteLock();
            try
            {
                Connected = value;

            }
            catch (Exception ex) { }
            finally
            {
                cacheLock.ExitWriteLock();
            }
            
        }


        public static void CopyPropertiesTo<T, TU>(this T source, TU dest)
        {
            var sourceProps = typeof(T).GetProperties().Where(x => x.CanRead).ToList();
            var destProps = typeof(TU).GetProperties()
                    .Where(x => x.CanWrite)
                    .ToList();

            foreach (var sourceProp in sourceProps)
            {
                if (destProps.Any(x => x.Name == sourceProp.Name))
                {
                    var p = destProps.First(x => x.Name == sourceProp.Name);
                    if (p.CanWrite)
                    { // check if the property can be set or no.
                        p.SetValue(dest, sourceProp.GetValue(source, null), null);
                    }
                }

            }

        }
    }
}
