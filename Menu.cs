using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Intro261
{
    internal class Menu
    {
        public void Execute()
        {
            Show();
        }

        private void Show()
        {
            Console.WriteLine($"Hola");
            string name= GetName();
            Console.WriteLine($"Veo que te llamas {name}");

            int b = GetInteger("Introduce la base: ");
            int h = GetInteger("Introduce la altura: ");
            int area = GetRectangleArea(b, h);
            Console.WriteLine($"El área es {area}");

        }

        private int GetInteger(string message)
        {
            Console.WriteLine(message);
            return int.Parse(Console.ReadLine());
        }

        private string GetName()
        {
            Console.WriteLine("Introduce tu nombre: ");
            string name= Console.ReadLine();
            return name;
        }

        private int GetRectangleArea(int b, int h)
        {
            return b * h;
        }

    }
}
