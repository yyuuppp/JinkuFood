using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking.Model
{
    public class Tools
    {

       
        public static bool IsPortOpen(string host, int port, TimeSpan timeout) //timeout 五秒 等太久 
        {
            try
            {
                using (var client = new TcpClient())
                {
                    var result = client.BeginConnect(host, port, null, null);
                    var success = result.AsyncWaitHandle.WaitOne(timeout);
                    if (client != null)
                        client.EndConnect(result);
                    return success;
                }
            }
            catch
            {
                return false;
            }
        }

        public static IEnumerable<string> Split(string str, int chunkSize)
        {

            if (String.IsNullOrEmpty(str)) throw new ArgumentException();
            if (chunkSize < 1) throw new ArgumentException();

            for (int i = 0; i < str.Length; i += chunkSize)
            {
                if (chunkSize + i > str.Length)
                    chunkSize = str.Length - i;

                yield return str.Substring(i, chunkSize);
            }

        }

        public static readonly Encoding Utf8Encoder = Encoding.GetEncoding(
            "UTF-8",
            new EncoderReplacementFallback(string.Empty),
            new DecoderExceptionFallback()
);
    }
}
