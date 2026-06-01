using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking.Model
{
    public class ToolsShared
    {   //讀取指定名稱的註冊表的值     

        public static String 入庫單狀態gridMain = "入庫單狀態gridMain";
        public static String 入庫單狀態入庫單列表 = "入庫單狀態入庫單列表";
        public static String 入庫單狀態物料列表 = "入庫單狀態物料列表";
        public static String 入庫單歷史資料gridMain = "入庫單歷史資料gridMain";
        public static String 出庫單狀態gridMain = "出庫單狀態gridMain";
        public static String 出庫單歷史資料gridMain = "出庫單歷史資料gridMain"; 

        
        public static string GetRegistData(string name)
        {
            string registData;
            try
            {
               String assemblyName = Assembly.GetExecutingAssembly().GetName().Name;
                //RegistryHive.LocalMachine是Service時要使用, 此時改回user 
                RegistryKey hkml = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64);
                RegistryKey software = hkml.OpenSubKey("SOFTWARE", false);

                RegistryKey aimdir = software.OpenSubKey(assemblyName, false); //"WMS"
                if (aimdir is null)
                {
                    return null;
                }
                if (aimdir.GetValue(name) is null) return null;
                registData = aimdir.GetValue(name).ToString();
            }
            catch (Exception e)
            {
                return null;
            }
            return registData;
        }
        //以上是讀取的註冊表中HKEY_LOCAL_MACHINE\SOFTWARE目錄下的XXX目錄中名稱為name的註冊表值；

        //2.向註冊表中寫數據     
        public static void WTRegedit(string name, string tovalue)
        {
            try
            {

                String assemblyName = Assembly.GetExecutingAssembly().GetName().Name;
                RegistryKey hklm = Registry.CurrentUser;
                RegistryKey software = hklm.OpenSubKey("SOFTWARE", true);
                RegistryKey aimdir = software.CreateSubKey(assemblyName, true);
                aimdir.SetValue(name, tovalue);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        //以上是在註冊表中HKEY_LOCAL_MACHINE\SOFTWARE目錄下新建XXX目錄並在此目錄下創建名稱為name值為tovalue的註冊表項；     
        //3.刪除註冊表中指定的註冊表項     
        public static void DeleteRegist(string name)
        {
            try
            {
                String assemblyName = Assembly.GetExecutingAssembly().GetName().Name;
                string[] aimnames;
                RegistryKey hkml = Registry.CurrentUser;
                RegistryKey software = hkml.OpenSubKey("SOFTWARE", true);
                RegistryKey aimdir = software.OpenSubKey(assemblyName, true);

                aimdir.DeleteValue(name);
                //aimnames = aimdir.GetSubKeyNames();
                //foreach (string aimKey in aimnames)
                //{
                //    if (aimKey == name)
                //        aimdir.DeleteSubKeyTree(name);
                //}
            }catch(Exception e)
            {

            }
        }
        //以上是在註冊表中HKEY_LOCAL_MACHINE\SOFTWARE目錄下XXX目錄中刪除名稱為name註冊表項； 

        //4.判斷指定註冊表項是否存在     
        public static bool IsRegeditExit(string name)
        {
            String assemblyName = Assembly.GetExecutingAssembly().GetName().Name;
            bool _exit = false;
            string[] subkeyNames;
            RegistryKey hkml = Registry.CurrentUser;
            RegistryKey software = hkml.OpenSubKey("SOFTWARE", true);
            RegistryKey aimdir = software.OpenSubKey(assemblyName, true);
            subkeyNames = aimdir.GetSubKeyNames();
            foreach (string keyName in subkeyNames)
            {
                if (keyName == name)
                {
                    _exit = true;
                    return _exit;
                }
            }
            return _exit;
        }
    }
}
