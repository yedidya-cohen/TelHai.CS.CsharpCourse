using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telhai.CS.CsharpCourse_04_Abstraction

{
    public class Drawing
    {
        internal int Id { get; }

        public Drawing(int id) {
            Id = id;
        }

        public virtual double Area()
        {
            return 0;
        }
        public override String ToString()
        {
            return " ";
        }
    }
}
