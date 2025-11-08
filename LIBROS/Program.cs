using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIBROS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conti;
            Libreria l = new Libreria();

            do
            {
                Console.Clear();
                Console.WriteLine(" ------------------------------------------------");
                Console.WriteLine("|                   REGISTRO DE LIBROS           |");
                Console.WriteLine(" -------------------------------------------------");
                Console.WriteLine("[1] Registrar");
                Console.WriteLine("[2] Mostrar");
                Console.WriteLine("[3] Modificar");
                Console.WriteLine("[4] Eliminar");
                Console.WriteLine("[0] Salir\n");

                int opc;

                while (true)
                {
                    Console.Write("Ingrese una opción: ");
                    if (int.TryParse(Console.ReadLine(), out opc) && opc >= 0 && opc <= 4)
                        break;
                    else Console.WriteLine("Ingrese una opción válida!\n");
                }

                switch (opc)
                {
                    case 0: return;
                    case 1: l.registrar(); break;
                    case 2: l.mostrar(); break;
                    case 3: l.modificar(); break;
                    case 4: l.eliminar(); break;
                }

                while (true)
                {
                    Console.Write("\n¿Desea continuar?\n[S]Sí\n[N]No\n");
                    conti = Console.ReadLine().ToUpper();
                    if (conti == "S" || conti == "N") break;
                    else Console.WriteLine("Ingrese únicamente 'S' o 'N'\n");
                }

            } while (conti == "S");




        }
    }
}
