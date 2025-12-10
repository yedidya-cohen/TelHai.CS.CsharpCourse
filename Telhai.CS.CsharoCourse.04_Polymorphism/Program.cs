using System.Collections;

namespace Telhai.CS.CsharpCourse_04_Abstraction
{
    internal class Program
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
            Drawing d1 = new Square(1) { Length = 5};
            Drawing d2 = new Rectangle(2) { Height = 2, Width = 5 };
            Drawing d3 = new Rectangle(3) { Height=2.1,Width = 9.2} ;

            Console.WriteLine("=======testing classes====");
            Console.WriteLine(d1.Area());
            Console.WriteLine(d2.Area());
            List<Drawing> list = new List<Drawing>
            {
                d1 , d2 , d3
            };
            Console.WriteLine("=====testing List=====");
            foreach (var item in list)
            {
                Console.WriteLine(item.Area());
            }
            
            Dictionary<int, Drawing> dict = new Dictionary<int, Drawing>{
                {1,d1 },{2,d2 },{3,d3 }
            };
            Console.WriteLine("======testing Dictionary ======");
            foreach (var item in dict)
            {
                Console.WriteLine(item.Key + " " + item.Value.Area());
            }
            Console.WriteLine("=====testing Tostring====");
            foreach(var item in dict)
            {
                Console.WriteLine(item.Value);
            }

        }
    }
}
