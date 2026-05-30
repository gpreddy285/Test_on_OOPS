using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_on_OOPS
{
    public abstract class shape
    {
        public abstract void calculatearea();

    }
    class circle : shape
    {
        double radious;
        public circle(double radious)
        {
            this.radious = radious;
        }
        public override void calculatearea()
        {
            double circlearea = Math.PI* radious * radious;
            Console.WriteLine("The area of a circle is :" + circlearea);
        }
    }
    class rectangle : shape
    {
        double length;
        double breadth;
        public rectangle(double length, double breadth)
        {
            this.length = length;
            this.breadth = breadth;
        }
        public override void calculatearea()
        {
            double rectanglearea = length * breadth;
            Console.WriteLine("The area of Rectangle is :" + rectanglearea);
        }

    }

}
