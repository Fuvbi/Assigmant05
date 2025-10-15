using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigmant05.Question01
{
    internal interface IRectangle:IShape
    {
        double Width { get; set; }
        double Height { get; set; }
    }
}
