using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telhai.CS.CsharpCourse._05_Wpflinq.Models
{
    public class Song
    {

        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Artist {  get; set; }
        public double Duration { get; set; }
        public override string ToString()
        {
            return Id.ToString()+ "    | " + Title + "| "+ Artist +"| "+Duration;
        }

    }
}
