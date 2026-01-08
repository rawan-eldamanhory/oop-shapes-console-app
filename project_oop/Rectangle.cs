using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_oop
{
    //inheritance
    public class Rectangle : Ishape
    {

        //encapsluation
        private double height;
        private double width;

        public void setHeight(double H)
        {
            this.height = H;
        }
        public double getHeight()
        {
            return this.height;
        }
        public void setWidth(double W)
        {
            this.width = W;
        }
        public double getWidth()
        {
            return this.width;
        }

        //default constructor
        public Rectangle()
        {
            this.setHeight(1);
            this.setWidth(1);
        }

        //parameted constructor
        public Rectangle(double x , double y)
        {
            this.setHeight(x);
            this.setWidth(y);
        }

        public void Perimeter()
        {
            Console.WriteLine((this.getHeight() + this.getWidth()) * 2);
        }

        public void Area()
        {
            Console.WriteLine(this.getHeight() * this.getWidth());
        }

    }
}
