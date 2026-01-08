using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_oop
{
    public class square2 : square1
    {
        //override method
        public override void Perimeter()
        {
            Console.WriteLine(square_side_length * 4);
        }

        public override void Area()
        {
            Console.WriteLine(square_side_length * square_side_length);
        }
    }
}
