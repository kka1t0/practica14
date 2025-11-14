using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica14
{
    abstract class Shape
    {
        public abstract string Draw();
    }

    class Circle : Shape
    {
        public override string Draw()
        {
            return "Рисую круг";
        }
    }

    class Triangle : Shape
    {
        public override string Draw()
        {
            return "Рисую треугольник";
        }
    }
}
