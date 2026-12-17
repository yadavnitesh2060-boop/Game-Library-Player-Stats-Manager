


using System;
using System.IO;

namespace Game_Library___Player_Stats_Manager.Services
{
    public class LoggerService
    {
        private readonly string logFilePath = "Logs/logs.txt";

        public void WriteLog(string message)
        {
            try
            {
                Directory.CreateDirectory("Logs");

                string logMessage =
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    + " - " + message;

                File.AppendAllText(
                    logFilePath,
                    logMessage + Environment.NewLine
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("Logging Error: " + ex.Message);
            }
        }

        public void LogError(string errorMessage)
        {
            WriteLog("ERROR: " + errorMessage);
        }
    }
}
