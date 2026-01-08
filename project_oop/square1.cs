using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_oop
{
    //abstraction
    public abstract class square1 : Ishape 
    {
        public double square_side_length = 2;
        //abstract method 
        public abstract void Perimeter();
        public abstract void Area();
    }
}
