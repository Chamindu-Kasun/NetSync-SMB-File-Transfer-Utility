using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileTransferApp
{
    internal class LogErrors
    {
        public static void LogError(string message)
        {
            //Log error in error log file
            string logFilePath = "error_log.txt";
            if (!File.Exists(logFilePath))
            {
                File.Create(logFilePath).Close();
            }

            using (StreamWriter writer = new StreamWriter(logFilePath, true))
            {
                writer.WriteLine($"{DateTime.Now}: {message}");
            }
        }
    }
}
