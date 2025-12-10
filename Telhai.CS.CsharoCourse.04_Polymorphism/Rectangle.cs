using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telhai.CS.CsharpCourse_04_Abstraction
{
    public class Rectangle:Drawing
    {
        
        public double Height { get; set; }
        public double Width { get; set; }   
        public Rectangle(int id):base(id) {
            Height = 5.3;
            Width = 3.4;
        }
        
        public override double Area()
        {
            return Height * Width;
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("i am Rectangel and my area is ");
            sb.Append(this.Area());
            sb.Append(" my id is: ");
            sb.Append(Id);
            return sb.ToString();   
        }
    }
}
