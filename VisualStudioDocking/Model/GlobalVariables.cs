using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
  
namespace VisualStudioDocking.Model
{
    public enum LOC_STATUS
    {
        [Description("")]        //已創建單號 但尚未入StkIn
        無 = 0,
        [Description("有物料")]
        有物料 = 1,
        [Description("入庫中")]         //已結束 
        入庫中 = 2,
       // [Description("挑選中")]         //已結束 
       // 挑選中 = 3
    }
     
    public enum FORM_TYPE
    {
        [Description("管理")]        //已創建單號 但尚未入StkIn
        MANAGE = 0,
        [Description("歷史資料")]
        HISTORY = 1
    }
    public enum PALLET_ORDER_STATUS
    {
        [Description("已創建")]        //已創建單號 但尚未入StkIn
        CREATED = 0,
        [Description("已處理")]
        SOLVED = 1,
        [Description("已刪除")]         //已結束 
        DELETED = 2,
        [Description("已收款")]
        PAID = 3
    }

    public enum PALLET_CONTRACT_STATUS
    {
        [Description("已創建")]        //已創建單號 但尚未入StkIn
        CREATED = 0,
        [Description("已撤銷")]         //已結束 
        REVOKED = 1 
    }

    public enum MATERIALS_TRANSFER_STATUS
    {
        [Description("已創建")]        //已創建單號 但尚未入StkIn
        CREATED = 0,
        [Description("已執行")]         //已執行結束
        EXECUTED = 1

    }
    public enum CONTRACT_GOOD_TRANSFER_STATUS
    {
        [Description("已創建")]        //已創建單號 但尚未入StkIn
        CREATED = 0,      
        [Description("已執行")]         //已執行結束
        EXECUTED = 1
    }
    public enum CONTRACT_STATUS
    {
        [Description("已創建")]        //已創建單號 但尚未入StkIn
        CREATED = 0,      
        //[Description("已撤銷")]         //沒有執行 直接刪除 XXX 
        //REVOKED = 1,
        [Description("編輯中")]         //已結束 
        EDITED = 2,
        [Description("已終止")]         //已終止 (有執行 已過期)
        FINISHED = 3
    }
    public enum MIS_CONTRACT_STATUS
    {

        [Description("已創建")]        //已創建單號 但尚未入StkIn
        CREATED = 0,
        [Description("已撤銷")]         //已結束 
        REVOKED = 1,
        [Description("編輯中")]         //已結束 
        EDITED = 2
    }

    public enum STOCK_STATUS
    {
        [Description("已創建")]        //已創建單號 但尚未入StkIn
        CREATED = 0,
        [Description("已結單")]         //已執行StkIn (只存在history table) 
        FINISHED = 1,
        [Description("已撤銷")]         //在管理頁面被刪除掉  (只存在history table) 
        REVOKED = 2,
        //[Description("換約作業")]         //已結束 (只存在history table) 
        //CHANGED_CONTRACT = 3
    }

    public enum BILLING_STATUS
    {
        [Description("未處理")]
        PROCESSING = 0,
        [Description("已收款")]
        SOLVED = 1 
    }
    public enum MISCELLANEOUE_STATUS  //Miscellaneous
    {
        [Description("未處理")]         
        PROCESSING = 0,
        [Description("已處理")]     
        SOLVED = 1,
        [Description("已收款")]
        PAID = 2
    }
   

    //public enum 權限類別
    //{
    //    [Description("入庫開單")]
    //    入庫開單 =0,
    //    [Description("出庫開單")]
    //    出庫開單 ,
    //    [Description("雜項單合約作業")]
    //    雜項單合約作業,
    //    [Description("雜項開單")]
    //    雜項開單,
    //    [Description("板租開單")]
    //    板租開單,       
    //    [Description("創建儲位")]
    //    創建儲位 ,
    //    [Description("物料品號管理")]
    //    物料品號管理,
    //    [Description("員工管理")]
    //    員工管理,
    //    [Description("客戶管理")]
    //    客戶管理,
    //    [Description("庫存變更")]
    //    庫存變更,
    //    [Description("結帳作業")]
    //    結帳作業,
    //    [Description("合約作業")]
    //    合約作業,
    //    [Description("資料庫設定")]
    //    資料庫設定,
    //    [Description("入庫管理")]
    //    入庫管理,
    //    [Description("出庫管理")]
    //    出庫管理,
    //    [Description("雜項單管理")]
    //    雜項單管理

    //}

    public enum MQ狀態
    {
        [Description("Connected")]
        Connected = 0,
        [Description("Disconnected")]
        Disconnected = 1,
        NULL
    }
    public enum 登入公司別
    {
        [Description("JAHer")]
        JAHer = 0,
        [Description("Taijinn")]
        Taijinn = 1,
        [Description("TsunChuA")]
        TsunChuA = 2,
        [Description("TsunChuB")]
        TsunChuB = 3,
        [Description("TsunChuC")]
        TsunChuC = 4,
        [Description("GinXian")]
        GinXian = 5,
        NULL
    }

    public enum PROGRAM_VERSION
    {
        [Description("冠南")]
        冠南 = 0,
        [Description("植享家")]
        植享家 = 1,

        NULL
    }

    public static class GlobalVariables
    {
        public static PROGRAM_VERSION version = PROGRAM_VERSION.NULL; 
    }

   
}
