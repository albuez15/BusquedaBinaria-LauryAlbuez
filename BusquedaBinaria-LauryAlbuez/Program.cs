using System;

class Program
{
    static void Main()
    {
        int[] numeros = { 1, 2, 3, 4, 5 };
        int inf, sup, mitad = 0, dato, i;
        char band = 'F';

        dato = 2;

        // Algoritmo de búsqueda binaria
        inf = 0;
        sup = 4;
        i = 0;

        while ((inf <= sup) && (i < 5))
        {
            mitad = (inf + sup) / 2;

            if (numeros[mitad] == dato)
            {
                band = 'V';
                break;
            }

            if (numeros[mitad] > dato)
            {
                sup = mitad - 1;
            }

            if (numeros[mitad] < dato)
            {
                inf = mitad + 1;
            }

            i++;
        }

        if (band == 'V')
        {
            Console.WriteLine("El numero se encontro en la posicion: " + mitad);
        }
        else
        {
            Console.WriteLine("El numero NO se encontro");
        }

        Console.ReadKey();
    }
}
