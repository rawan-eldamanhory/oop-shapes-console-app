using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_oop
{
    //static class
    public static class myconstant
    {
        public const double PI = 3.14;
    }

    public class circle : Ishape
    {
        public double radius = 2;
        
        public void Perimeter()
        {
            Console.WriteLine(2 * myconstant.PI * radius);
        }

        public void Area()
        {
            Console.WriteLine(myconstant.PI * radius * radius);
        }

        //overload method
        public void Area(double R)
        {
            Console.WriteLine(myconstant.PI * R * R);
        }
    }
}
