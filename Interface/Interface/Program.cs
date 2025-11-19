using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{

    interface shapes
    {
        void draw();
        int surface();

    }

    interface side
    {
        void volume();
    }

    class Square : shapes, side
    {
        public int height = 10;
        public int breadth = 10;
        public void draw()
        {
            Console.WriteLine("The Area of Square is:{0}",height);
           
        }

        public int surface()
        {
            
            return height * breadth;
        }

        public void volume()
        {
            Console.WriteLine("Square shape doesn't have volume.");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Square s = new Square();
            s.draw();
            Console.WriteLine(s.surface());
            s.volume();
            Console.ReadKey();
        }
    }
}
