using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3_Inheritance
{
    class Parallelepiped : Body
    {
        public double Length { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }

        public Parallelepiped(double length, double width, double height)
        {
            Length = length;
            Width = width;
            Height = height;
        }

        public override double SurfaceArea()
        {
            return 2 * (Length * Width + Length * Height + Width * Height);
        }

        public override double Volume()
        {
            return Length * Width * Height;
        }
    }
}
