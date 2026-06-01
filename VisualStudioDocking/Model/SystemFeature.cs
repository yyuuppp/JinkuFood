using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking.Model
{
    public class SystemFeature
    {

        public static void LoadingSystemFeatures()
        {
            if (ToolsShared.GetRegistData("PDA_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("PDA_Support")) == false)
                MyStaticValues.支援PDA = Boolean.Parse(ToolsShared.GetRegistData("PDA_Support"));


            MyStaticValues.Support_PagingDataGrid = true;


            if (ToolsShared.GetRegistData("需求單_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("需求單_Support")) == false)
                MyStaticValues.支援需求單 = Boolean.Parse(ToolsShared.GetRegistData("需求單_Support"));
            //支援出庫單
            if (ToolsShared.GetRegistData("出庫單_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("出庫單_Support")) == false)
                MyStaticValues.支援出庫單 = Boolean.Parse(ToolsShared.GetRegistData("出庫單_Support"));

            if (ToolsShared.GetRegistData("製令單_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("製令單_Support")) == false)
                MyStaticValues.支援製令單 = Boolean.Parse(ToolsShared.GetRegistData("製令單_Support"));

            if (ToolsShared.GetRegistData("後退式_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("後退式_Support")) == false)
                MyStaticValues.支援後退式 = Boolean.Parse(ToolsShared.GetRegistData("後退式_Support"));

            if (ToolsShared.GetRegistData("手動新增儲位支援_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("手動新增儲位支援_Support")) == false)
                MyStaticValues.支援手動新增儲位 = Boolean.Parse(ToolsShared.GetRegistData("手動新增儲位支援_Support"));


            if (ToolsShared.GetRegistData("人員群組_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("人員群組_Support")) == false)
                MyStaticValues.支援人員群組 = Boolean.Parse(ToolsShared.GetRegistData("人員群組_Support"));

            if (ToolsShared.GetRegistData("儲位總表_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("儲位總表_Support")) == false)
                MyStaticValues.支援儲位總表 = Boolean.Parse(ToolsShared.GetRegistData("儲位總表_Support"));

            if (ToolsShared.GetRegistData("客戶_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("客戶_Support")) == false)
                MyStaticValues.支援客戶 = Boolean.Parse(ToolsShared.GetRegistData("客戶_Support"));

            if (ToolsShared.GetRegistData("供應商_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("供應商_Support")) == false)
                MyStaticValues.支援供應商 = Boolean.Parse(ToolsShared.GetRegistData("供應商_Support"));


            if (ToolsShared.GetRegistData("進出庫總表_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("進出庫總表_Support")) == false)
                MyStaticValues.支援進出庫總表 = Boolean.Parse(ToolsShared.GetRegistData("進出庫總表_Support"));


            if (ToolsShared.GetRegistData("挪位_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("挪位_Support")) == false)
                MyStaticValues.支援挪位 = Boolean.Parse(ToolsShared.GetRegistData("挪位_Support"));

            if (ToolsShared.GetRegistData("支援印表機列印標籤_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("支援印表機列印標籤")) == false)
                MyStaticValues.支援印表機列印標籤 = Boolean.Parse(ToolsShared.GetRegistData("支援印表機列印標籤_Support"));

            if (ToolsShared.GetRegistData("入庫單必填客戶編號_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("入庫單必填客戶編號_Support")) == false)
                MyStaticValues.入庫單必填客戶編號 = Boolean.Parse(ToolsShared.GetRegistData("入庫單必填客戶編號_Support"));

            if (ToolsShared.GetRegistData("入庫單顯示客戶編號_Support") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("入庫單顯示客戶編號_Support")) == false)
                MyStaticValues.入庫單顯示客戶編號 = Boolean.Parse(ToolsShared.GetRegistData("入庫單顯示客戶編號_Support"));


            if (!System.Reflection.Assembly.GetExecutingAssembly().GetName().Name.Contains("FisherWMS"))
            {
                MyStaticValues.支援PDA = false;
                MyStaticValues.Support_PagingDataGrid = false;
                MyStaticValues.支援需求單 = false;
                MyStaticValues.支援出庫單 = true;
                MyStaticValues.支援製令單 = true;
                MyStaticValues.支援後退式 = false;
                MyStaticValues.支援手動新增儲位 = true;
                MyStaticValues.支援人員群組 = true;
                MyStaticValues.支援儲位總表 = true;
                MyStaticValues.支援客戶 = true;
                MyStaticValues.支援供應商 = true;
                MyStaticValues.支援進出庫總表 = true;
                MyStaticValues.支援挪位 = true;
                MyStaticValues.支援印表機列印標籤 = true;
                MyStaticValues.入庫單必填客戶編號 = true;
                MyStaticValues.入庫單顯示客戶編號 = true;

            }
            else if (System.Reflection.Assembly.GetExecutingAssembly().GetName().Name.Contains("FisherWMS"))
            {
                MyStaticValues.支援PDA = false;
                MyStaticValues.Support_PagingDataGrid = false;
                MyStaticValues.支援需求單 = true;
                MyStaticValues.支援出庫單 = false;
                MyStaticValues.支援製令單 = false;
                MyStaticValues.支援後退式 = false;
                MyStaticValues.支援手動新增儲位 = false;
                MyStaticValues.支援人員群組 = true;
                MyStaticValues.支援儲位總表 = true;
                MyStaticValues.支援客戶 = true;
                MyStaticValues.支援供應商 = true;
                MyStaticValues.支援進出庫總表 = true;
                MyStaticValues.支援挪位 = true;
                MyStaticValues.支援印表機列印標籤 = false;
                MyStaticValues.入庫單必填客戶編號 = false;
                MyStaticValues.入庫單顯示客戶編號 = true;

            }

        }
    }
}
