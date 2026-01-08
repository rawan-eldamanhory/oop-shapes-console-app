using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_oop
{
    class Program
    { 
        static void Main(string[] args)
        {
            square2 S1 = new square2();
            S1.Perimeter();                  //2*4=8
            S1.Area();                       //2*2=4

            //polymorphism
            square1 S2 = new square2();
            S2.Area();                       //2*2=4

            Rectangle R1 = new Rectangle();
            R1.Perimeter();                  //(1+1)*2=4
            R1.Area();                       //1*1=1

            Rectangle R2 = new Rectangle(2,3);
            R2.Perimeter();                  //(2+3)*2=10
            R2.Area();                       //2*3=6

            circle C1 = new circle();
            C1.Perimeter();                  //2*3.14*2=12.56
            C1.Area();                       //3.14*2*2=12.56
            C1.Area(3);                      //3.14*3*3=28.26
        }
    }
}
