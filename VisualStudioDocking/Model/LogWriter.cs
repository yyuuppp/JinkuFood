using BespokeFusion;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;
using VisualStudioDocking.View;

namespace VisualStudioDocking.Model
{
    public class LogWriter
    {
        private string m_exePath = string.Empty;


        public static void ShowErrMsg(Exception ex)
        {
            MaterialMessageBox.ShowError("[" + LogWriter.GetExceptionFunction(ex) + "]" + ex.Message);             
            LogWriter.WriteExceptionLog(ex);
        }
        public static void ShowDBErrMsg(Exception ex)
        {
            MaterialMessageBox.ShowError("[" + LogWriter.GetExceptionFunction(ex) + "]SQLDB連線失敗!");   
            LogWriter.WriteExceptionLog(ex);
        }


        public void Log(string logMessage, TextWriter txtWriter)
        {
            try
            {
                txtWriter.Write("\r\nLog Entry : ");
                txtWriter.WriteLine("{0} {1}", DateTime.Now.ToLongTimeString(),
                    DateTime.Now.ToLongDateString());
                txtWriter.WriteLine("  :");
                txtWriter.WriteLine("  :{0}", logMessage);
                txtWriter.WriteLine("-------------------------------");
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
        }
        public static String GetExceptionFile(Exception ex)
        {
            try
            {
                StackTrace trace = new System.Diagnostics.StackTrace(ex, true);
                StackFrame[] frames = trace.GetFrames();

                return ex.GetType().ToString() + ":" + frames[trace.FrameCount - 1].GetFileName();
            }
            catch (Exception e)
            {
                LogWriter.ShowErrMsg(e);
                throw e;
            }
        }
        public static String GetExceptionFunction(Exception ex)
        {
            try
            {
                StackTrace trace = new System.Diagnostics.StackTrace(ex, true);
                StackFrame[] frames = trace.GetFrames();
                return frames[trace.FrameCount - 1].GetMethod().Name;
            }
            catch (Exception e)
            {
                LogWriter.ShowErrMsg(e);
                throw e;
            }

        }
        public static void WriteExceptionLog(Exception ex)
        {
            try
            {
                WriteErrorLog("[error]" + ex.ToString());
                StackTrace trace = new System.Diagnostics.StackTrace(ex, true);
                StackFrame[] frames = trace.GetFrames();

                //int lineno = frames[trace.FrameCount - 1].GetFileLineNumber();
                //WriteErrorLog("[error](" + LogWriter.GetExceptionFile(ex) + ")" + " ("  + frames[trace.FrameCount-1].GetMethod().Name + ")" + ex.Message.Replace("\n", "") + " at line : " + lineno.ToString());

                for (int i = 0; i < frames.Length; i++)
                {
                    int lineno = frames[i].GetFileLineNumber();
                    WriteErrorLog("[error](frames_" + i + ")(" + LogWriter.GetExceptionFile(ex) + ")" + " (" + frames[i].GetMethod().Name + ")" + ex.Message.Replace("\n", "") + " at line : " + lineno.ToString());
                }
            }
            catch (Exception e)
            {
                //LogWriter.ShowErrMsg(e);
                throw e;
            }
        }


        public static String GetBaseDirectory()
        {   //為了可以使用clickonce 只好修改為絕對路徑 

            string name = Process.GetCurrentProcess().ProcessName;
            if (!Directory.Exists("D:\\"))
                return "C:\\倉儲管理系統\\Data\\" + name + "\\";
            else
                return "D:\\倉儲管理系統\\Data\\" + name + "\\";

        }
        public static void WriteErrorLog(String strText)
        {
            try
            {
                string logFilePath = GetBaseDirectory() + "Logs\\Error\\";  //AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\";
                                                                            //Tools.ShowMsgBox(strText + " pth:" + logFilePath, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                Directory.CreateDirectory(logFilePath);
                //string logFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\";
                //DirectoryInfo logDirInfo = new DirectoryInfo(logFilePath);
                //if (!logDirInfo.Exists) logDirInfo.Create();
                //logFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\Error\\";
                logFilePath = logFilePath + "Err-" + System.DateTime.Today.ToString("yyyy-MM-dd") + "." + "txt";

                write(logFilePath, strText);
            }
            catch (Exception e)
            {
                LogWriter.ShowErrMsg(e);
                throw e;
            }
        }

        public static void WriteDBTrxLog(string strText)
        {
            try
            {
                string logFilePath = GetBaseDirectory() + "Logs\\";
                DirectoryInfo logDirInfo = new DirectoryInfo(logFilePath);
                if (!logDirInfo.Exists) logDirInfo.Create();
                logFilePath = GetBaseDirectory() + "Logs\\DBTrx\\";
                Directory.CreateDirectory(logFilePath);
                logFilePath = logFilePath + "DB-" + System.DateTime.Today.ToString("yyyy-MM-dd") + "." + "txt";
                strText = strText;
                write(logFilePath, strText);
            }
            catch (Exception e)
            {
                LogWriter.ShowErrMsg(e);
                throw e;
            }
        }
       
        public static void WriteTraceLog(string strText)
        {
            try
            {

                string logFilePath = GetBaseDirectory() + "Logs\\";
                DirectoryInfo logDirInfo = new DirectoryInfo(logFilePath);
                if (!logDirInfo.Exists) logDirInfo.Create();
                logFilePath = GetBaseDirectory() + "Logs\\Trace\\";
                Directory.CreateDirectory(logFilePath);
                logFilePath = logFilePath + "Log-" + System.DateTime.Today.ToString("yyyy-MM-dd") + "." + "txt";
                strText = "[trace]" + strText;
                write(logFilePath, strText);
            }
            catch (Exception e)
            {
                LogWriter.ShowErrMsg(e);
                throw e;
            }
        }
        private static void write(String filename, String strTxt)
        {
            //0表示建立Semaphore時，擁有可用訊號量數值
            //1表示Semaphore中，最多容納訊號量數值

            Thread thread1 = new Thread(() =>
            {
                //執行緒首先WaitOne等待一個可用的訊號量
                MyStaticValues.semaphore.WaitOne();

                try
                {
                    StreamWriter log;
                    FileStream fileStream = null;
                    DirectoryInfo logDirInfo = null;
                    FileInfo logFileInfo;

                    //string logFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\";
                    //logFilePath = logFilePath + "Log-" + System.DateTime.Today.ToString("yyyy-MM-dd") + "." + "txt";
                    logFileInfo = new FileInfo(filename);
                    logDirInfo = new DirectoryInfo(logFileInfo.DirectoryName);
                    if (!logDirInfo.Exists) logDirInfo.Create();
                    if (!logFileInfo.Exists)
                    {
                        fileStream = logFileInfo.Create();
                    }
                    else
                    {
                        fileStream = new FileStream(filename, FileMode.Append);
                    }
                    log = new StreamWriter(fileStream);
                    log.WriteLine(System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + strTxt);
                    log.Close();
                }
                catch (Exception e)
                {
                    LogWriter.ShowErrMsg(e);
                    MyStaticValues.semaphore.Release();
                    throw e;
                }
                MyStaticValues.semaphore.Release();
            });
            thread1.Start();

        }


        public static void ClearFolder(string FolderName)
        {
            DirectoryInfo dir = new DirectoryInfo(FolderName);

            foreach (FileInfo fi in dir.GetFiles())
            {
                //fi.IsReadOnly = false;
                if (fi.CreationTime < DateTime.Now.AddMonths(-3))
                    fi.Delete();

            }

            foreach (DirectoryInfo di in dir.GetDirectories())
            {
                ClearFolder(di.FullName);
                //di.Delete();
            }
        }
    }
}
