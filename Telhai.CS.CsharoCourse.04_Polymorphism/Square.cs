using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telhai.CS.CsharpCourse_04_Abstraction
{
    public class Square:Drawing
    {
        public double Length {  get; set; }

        public Square(int id):base(id)
        {
            Length = 6;
        }
        public override double Area()
        {
            return Math.Pow(Length, 2);
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("i am Squre and my area is: ");
            sb.Append(this.Area());
            sb.Append(" my id is: ");
            sb.Append(Id);
            return sb.ToString();
        }

    }
}
