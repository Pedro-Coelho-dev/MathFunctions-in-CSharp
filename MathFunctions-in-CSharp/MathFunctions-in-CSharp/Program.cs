using System;
using System.Globalization;

// Aprendendo as funções matemáticas em C#
// A = math.sqrt(x); variável A recebe a raiz quadrada de x
// B = math.pow(x, y); variável B recebe o valor de x elevado a y
// C = math.abs(x); variável C recebe o valor absoluto de x

namespace Course{
    class Program{
        static void Main(string[] args){

            double x = 4.0;
            double y = 6.0;
            double z = -2.0;
            double A, B, C;

            A = Math.Sqrt(x);
            B = Math.Sqrt(y);
            C = Math.Sqrt(25.0);

            Console.WriteLine("Raiz Quadrada de " + x + " = " + A );
            Console.WriteLine("Raiz Quadrada de " + y + " = " + B );
            Console.WriteLine("Raiz Quadrada de 25 = " + C);
            Console.WriteLine();

            A = Math.Pow(x, y);
            B = Math.Pow(x, 2.0);
            C = Math.Pow(5.0, 2.0);
            Console.WriteLine(x + " elevado a " + y + " = " + A);
            Console.WriteLine(x + " elevado a 2 = " + B);
            Console.WriteLine("5 elevado a 2 = " + C);
            Console.WriteLine();

            A = Math.Abs(z);
            B = Math.Abs(y);
            C = Math.Abs(x);
            Console.WriteLine("Valor Absoluto de " + z + " = " + A);
            Console.WriteLine("Valor Absoluto de " + y + " = " + B);
            Console.WriteLine("Valor Absoluto de " + x + " = " + C);
            Console.WriteLine();

        }
    }

}

