using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Intro261
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Menu menu = new Menu();
            menu.Execute();

        











            return;



            int[][] array = new int[3][];
            array[0]= new int[1];
            array[1]= new int[2];
            array[2]= new int[3];

            array[0][0]= 0; 
            array[1][0]= 1; 
            array[1][1]= 2; 
            array[2][0]= 3; 
            array[2][1]= 4; 
            array[2][2]= 5; 

            for(int i=0; i<array.Length; i++)
            {
                for(int j=0; j<array[i].Length; j++)
                {
                    Console.Write(array[i][j] + " ");
                }
                Console.WriteLine();
            }

            
            return;
            int n;
            int[] values;

            Console.WriteLine("Introduce la cantidad de elementos");
            n=int.Parse(Console.ReadLine());
            Console.WriteLine("Introduce cada elemento al arreglo");
            values=new int[n];

            for (int i = 0; i < values.Length; i++)
            {
                Console.WriteLine($"Introduce el valor en la posición {i}");
                values[i] = int.Parse(Console.ReadLine());
            }

            for(int i=0;i<values.Length; i++)
            {
                Console.WriteLine($"El valor en la posición {i} es {values[i]}");
            }

            float result = 0;
            for(int i=0; i<values.Length; i++)
            {
                result += values[i];
            }
            Console.WriteLine($"La suma de todos los elementos es: {result}");
            Console.WriteLine($"El promedio de todos los elementos es: {result/values.Length}");

            /*
            int a;
            int n;

            a = 10;
            n = 1;

            while (a >= n)
            {
                Console.WriteLine(a);
                a--;
            }
            string operation;
            float a;
            float b;

            while (true)
            {
                Console.WriteLine("Introduce el primer número: ");
                a = int.Parse(Console.ReadLine());
                Console.WriteLine("Introduce el segundo número: ");
                b = int.Parse(Console.ReadLine());
                Console.WriteLine("Introduce el símbolo de la operación a realizar: ");
                operation = Console.ReadLine();
                switch (operation)
                {
                    case "+":
                        Console.WriteLine($"{a} + {b} = {a + b}");
                        break;
                    case "-":
                        Console.WriteLine($"{a} - {b} = {a - b}");
                        break;
                    default:
                        Console.WriteLine("Operación no válida");
                        break;
                }
            }
            
            */
            /*
            string operation;
            float a;
            float b;

            Console.WriteLine("Introduce el primer número: ");
            a=int.Parse(Console.ReadLine());
            Console.WriteLine("Introduce el segundo número: ");
            b=int.Parse(Console.ReadLine());
            Console.WriteLine("Introduce el símbolo de la operación a realizar: ");
            operation = Console.ReadLine();
            if (operation == "+")
            {
                Console.WriteLine($"{a} + {b} = {a + b}");
            }
            else if (operation == "-")
            {
                Console.WriteLine($"{a} - {b} = {a - b}");
            }
            else if (operation == "*")
            {
                Console.WriteLine($"{a} * {b} = {a * b}");
            }
            else if (operation == "/")
            {
                Console.WriteLine($"{a} / {b} = {a / b}");
            }
            else if (operation == "%")
            {
                Console.WriteLine($"{a} % {b} = {a % b}");
            }
            else
            {
                Console.WriteLine("Operación no válida");
            }
            */

            /*
            string name;
            int age;

            Console.WriteLine("Introduce tu nombre:");
            name = Console.ReadLine();
            Console.WriteLine($"Hola {name}");
            Console.WriteLine($"Introduce tu edad:");
            age = int.Parse(Console.ReadLine());
            Console.WriteLine($"Tienes {age} años");

            if (age < 0)
            {
                Console.WriteLine("Aún no has nacido");
            }
            else if (age < 18)
            {
                Console.WriteLine("Aún no puedes tomar alcohol");
            }
            else
            {
                Console.WriteLine("Puedes emborracharte lo que quieras");
            }*/
            /*
            float b;
            float h;

            Console.WriteLine("Introduce la base");
            b= float.Parse(Console.ReadLine());
            Console.WriteLine("Introduce la altura");
            h= float.Parse(Console.ReadLine());
            Console.WriteLine($"El área del rectángulo es {b * h}");
            */


        }
    }
}
