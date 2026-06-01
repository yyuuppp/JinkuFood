using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking.Model
{
    public enum 物料編號種類
    {
        [Description("自訂")]
        FROM_SELF_DEFINED = 0,
        [Description("由客戶")]
        FROM_CUSTOMER_DEFINED = 1,
    }

    public enum 出庫單種類
    {
        [Description("由入庫單來")]
        FROM_STKIN_LIST = 0,
        [Description("由選擇物料")]
        FROM_MATERIAL_SELECTED = 1,
    }
    public enum 單號種類
    {
        [Description("入庫單號")]
        STKIN = 0,
        [Description("出庫單號")]
        STKOT = 1,
        [Description("盤點單號")]
        INVENTORY = 2,
        [Description("需求單號")]
        REQUEST = 3,
        [Description("物料編號")]
        MATERIALNO = 4,
        [Description("領貨編號")]
        PICKING = 5,
        [Description("儲位變更單號")]
        CHG_LOC = 6,
        [Description("雜項單號")]
        MISCELLANEOUE = 7,
        [Description("結帳單號")]
        BILLING = 8,
        [Description("入庫數量變更單號")]
        CHG_STKIN_AMOUNT = 9,
        [Description("出庫數量變更單號")]
        CHG_STKOT_AMOUNT = 10,
        [Description("雜項合約單號")]
        MIS_CONTRACT = 11,
        [Description("棧板外租單號")]
        PALLET_RENT_ORDER_NO = 12,
        [Description("棧板合約單號")]
        PALLET_RENT_CONTRACT_NO = 13,
        [Description("庫存移轉單號")]
        MATERIALS_TRANSFER_NO = 14,
        NULL

    }
    public enum RCMD
    {
        [Description("入庫單")]
        STKIN = 0,
        [Description("出庫單")]
        STKOT,
        [Description("盤點單")]
        INVENTORY,
        [Description("領料單")]
        PICKING,
        [Description("結帳單編號")]
        BILLING_NO,
        [Description("雜項合約單")]
        MIS_CONTRACT,
        [Description("雜項單")]
        MIS_ORDERS,
        [Description("儲位變更單")]
        CHG_LOC,
        [Description("入庫數量變更單")]
        CHG_STKIN_AMOUNT,
        [Description("出庫數量變更單")]
        CHG_STKOUT_AMOUNT,
        [Description("入庫刪單")]
        DEL_STKIN,
        [Description("出庫刪單")]
        DEL_STKOT,
        [Description("棧板出租單")]
        PALLET_RENTAL,
        [Description("棧板合約單")]
        PALLET_RENT_CONTRACT,
        [Description("庫存移轉單")]
        MATERIALS_TRANSFER,
        NULL
    }

    public enum PROGRESS_STATUS
    {
        [Description("未處理")]    //已接收 尚未處理
        INITIAL = 0,
        [Description("已派送PDA")]    //已接收 尚未處理
        SEND_PDA = 1,
        [Description("PDA執行成功")]    // admin已收到
        PDA_SUCCESS = 2,
        [Description("預定入庫")]    // admin已收到
        PRE_STOCK_IN = 3,
        [Description("已入庫")]    // admin已收到
        STOCK_IN = 4,

        [Description("預定出庫")]    // admin已收到
        PRE_STOCK_OUT = 5,
        [Description("已出庫")]    // admin已收到
        STOCK_OUT = 6,

        [Description("已取消")]    // admin已收到
        CANCELED = 7,
        //[Description("成功待確認")]    // admin已收到
        //WAIT_CONFIRM = 1,
        //[Description("取消待確認")]    // admin已收到
        //WAIT_CONCELED = 2,
        //[Description("成功已確認")]    // admin 已處理完
        //OK_CONFIRMED = 3,
        //[Description("取消已確認")]
        //CANCELED_CONFIRMED = 4
    }

    public enum ORDER_STATUS
    {
        [Description("已創建")]        //已創建單號 但尚未入Queue 
        INITIAL = 0,
        //[Description("已派送")]        //已入Queue 
        //SEND = 1,        
        //[Description("部分已執行")]       //專人已部分確認完
        //PARTIAL_FINISHED = 2,
        //[Description("全部已執行")]        //專人已確認完 包含裡面中間有取消的 
        //ALL_FINISHED = 3,
        [Description("已結束")]         //已入歷史單
        CLOSED = 4,
        [Description("已取消")]        //取消 整單都是取消 
        CANCELED = 5,
        [Description("派送中")]        //取消 整單都是取消 
        DELIVERED = 6
    }

 

}
