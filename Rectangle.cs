using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A2_OOP
{
    internal struct Rectangle
    {
        private double width;
        private double height;

        public double Width
        {
            get { return width; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Width value cannot be negative!, It will be set to 0 as a default value");
                }
                else
                {
                    width = value;
                };
            }
        } 
        public double Height
        {
            get { return height; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Height value cannot be negative!, It will be set to 0 as a default value");
                }
                else
                {
                    height = value;
                };
            }
        }

        public double Area
        {
            get
            {
                return width * height;
            }
        }

        public string DisplayInfo()
        {
            return $"Width: {width}, Height: {height}, Area: {Area}";
        }
    }
}
