using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigmant05.Question01
{
    internal class Rectangle : IRectangle
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public double Area
        {
            get{
                return Width * Height;
            }


            set { 
                Width= value;
                Height= value;
            }
        
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle with Width = {Width}, Height = {Height}, Area = {Area}");
        }
    }
}
