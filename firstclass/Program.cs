// See https://aka.ms/new-console-template for more information

using Telhai.CS.sharpCourse.Services.logging;

namespace Telhai.CS.sharpCourse.Services
{
    public class Program 
    { 
        static void Main(string[] args)
        {
            string userName = Environment.UserName;
            string mechineName = Environment.MachineName;
            string osVersion = Environment.OSVersion.ToString();

            Console.WriteLine($"Current User: {userName}");
            Console.WriteLine($"Current Mechine: {mechineName}");
            Console.WriteLine($"Current OsVersion: {osVersion}");
            Console.WriteLine("--------------------");
            
            for (int i = 0; i < 100; i++)
            {
                if(i%5 == 0)
                {
                    Logger.Log("running Main" + i, LogLevel.Debug);
                    continue;
                }
                Logger.Log("running main");
            }
        }
    }
}