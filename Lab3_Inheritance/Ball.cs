using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3_Inheritance
{
    class Ball : Body
    {
        public double Radius { get; set; }

        public Ball(double radius)
        {
            Radius = radius;
        }

        public override double SurfaceArea()
        {
            return 4 * Math.PI * Radius * Radius;
        }

        public override double Volume()
        {
            return (4.0 / 3) * Math.PI * Math.Pow(Radius, 3);
        }
    }
}
