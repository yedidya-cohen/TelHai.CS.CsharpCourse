using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telhai.CS.sharpCourse.Services.logging
{
    public enum LogLevel
    {
        Debug = 0,
        Info = 1, 
        Warning = 2,
        Exception =3
    }

    public class Logger : ILogger
    {
        //field
        private static Logger instatnce;
        private string LogFilePath = "";

        private Logger() { }
        private Logger(string logFilePath)
        {
            this.LogFilePath = logFilePath;
        }
        public static Logger Instatnce
        {
            get
            {
                //first call to Instance
                if (Logger.instatnce == null)
                    Logger.instatnce = new Logger();
                return instatnce;
            }
        }
        public static Logger GetInstance(string path = "")
        {

            if (Logger.instatnce == null)
            {
                if (string.IsNullOrEmpty(path))
                {
                    Logger.instatnce = new Logger();
                }
                else
                {
                    Logger.instatnce = new Logger(path);
                }
            }
            return instatnce;
        }


        public static void Log(string msg)
        {
            string formatted = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            Console.WriteLine(msg + " " + formatted);
        }


        public static void Log(string msg, LogLevel level)
        {
            string formatted = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string logTxt = $"{msg} : {level} : {formatted}";
            Console.WriteLine(logTxt);  
        }
    }
}
