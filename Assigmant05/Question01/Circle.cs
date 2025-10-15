using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigmant05.Question01
{
    internal class Circle : ICircle
    {
        public double Radius { get ; set; }
        public double Area
        {
            get
            {
                return Radius * Radius * Math.PI;
            }


            set
            {
                Radius = value;
            }

        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle with Radius = {Radius}, Area = {Area}");
        }
    }
}
