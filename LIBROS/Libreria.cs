using System;
using System.Collections.Generic;


namespace LIBROS
{
    internal class Libreria
    {
        string[] nombres = new string[0];
        double[] precios = new double[0];
        int pos = 0;

        string limpiarEspacios(string texto)
        {
            if (texto == null) return "";

            while (texto.Length > 0 && texto[0] == ' ')
                texto = texto.Substring(1);

            while (texto.Length > 0 && texto[texto.Length - 1] == ' ')
                texto = texto.Substring(0, texto.Length - 1);

            return texto;
        }

        public void registrar()
        {
            string nombre;
            double precio;

            Console.WriteLine("\n--------------REGISTRO DE LIBROS--------------");


            while (true)
            {
                Console.Write("Ingrese el nombre del libro: ");
                nombre = Console.ReadLine();
                nombre = limpiarEspacios(nombre);

                if (nombre == "" || nombre == " ")
                {
                    Console.WriteLine("El nombre no puede estar vacío.\n");
                    continue;
                }

                bool duplicado = false;
                for (int i = 0; i < nombres.Length; i++)
                {
                    if (nombres[i].ToLower() == nombre.ToLower())
                        duplicado = true;
                }

                if (duplicado)
                    Console.WriteLine("El libro ya está registrado.\n");
                else
                    break;
            }


            while (true)
            {
                Console.Write("Ingrese el precio del libro: ");
                if (double.TryParse(Console.ReadLine(), out precio))
                {
                    if (precio <= 0)
                        Console.WriteLine("El precio debe ser positivo.\n");
                    else if (precio > 1000)
                        Console.WriteLine("El precio máximo permitido es 1000.\n");
                    else break;
                }
                else Console.WriteLine("Debe ingresar un valor numérico.\n");
            }


            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);
            nombres[pos] = nombre;
            precios[pos] = precio;
            pos++;

            Console.WriteLine("\nLibro registrado correctamente.");
        }

        public void mostrar()
        {
            Console.WriteLine("\n--------------LISTADO DE LIBROS--------------\n");
            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                return;
            }

            Console.WriteLine("N°\tNOMBRE\t\tPRECIO\n");
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine(i + "\t" + nombres[i] + "\t\tS/. " + precios[i]);
            }
        }


        public void modificar()
        {
            if (nombres.Length == 0)
            {
                Console.WriteLine("\nNo hay libros registrados.");
                return;
            }

            Console.Write("\nIngrese el nombre del libro a modificar: ");
            string buscar = Console.ReadLine();
            buscar = limpiarEspacios(buscar);

            int indice = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == buscar.ToLower())
                    indice = i;
            }

            if (indice == -1)
            {
                Console.WriteLine("\nEl libro no existe.");
                return;
            }

            string nuevoNombre;
            double nuevoPrecio;

            while (true)
            {
                Console.Write("Ingrese el nuevo nombre del libro: ");
                nuevoNombre = Console.ReadLine();
                nuevoNombre = limpiarEspacios(nuevoNombre);

                if (nuevoNombre == "" || nuevoNombre == " ")
                {
                    Console.WriteLine("El nombre no puede estar vacío.\n");
                    continue;
                }

                bool duplicado = false;
                for (int i = 0; i < nombres.Length; i++)
                {
                    if (i != indice && nombres[i].ToLower() == nuevoNombre.ToLower())
                        duplicado = true;
                }

                if (duplicado)
                    Console.WriteLine("Ese nombre ya existe, ingrese otro.\n");
                else break;
            }

            while (true)
            {
                Console.Write("Ingrese el nuevo precio: ");
                if (double.TryParse(Console.ReadLine(), out nuevoPrecio))
                {
                    if (nuevoPrecio <= 0)
                        Console.WriteLine("Debe ser positivo.\n");
                    else if (nuevoPrecio > 1000)
                        Console.WriteLine("El precio máximo es 1000.\n");
                    else break;
                }
                else Console.WriteLine("Debe ingresar un número válido.\n");
            }

            nombres[indice] = nuevoNombre;
            precios[indice] = nuevoPrecio;

            Console.WriteLine("\nDatos modificados correctamente.");
        }

        public void eliminar()
        {
            if (nombres.Length == 0)
            {
                Console.WriteLine("\nNo hay libros registrados.");
                return;
            }

            Console.Write("\nIngrese el nombre del libro a eliminar: ");
            string eliminar = Console.ReadLine();
            eliminar = limpiarEspacios(eliminar);

            int indice = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == eliminar.ToLower())
                    indice = i;
            }

            if (indice == -1)
            {
                Console.WriteLine("\nEl libro no existe.");
                return;
            }

            for (int j = indice; j < nombres.Length - 1; j++)
            {
                nombres[j] = nombres[j + 1];
                precios[j] = precios[j + 1];
            }

            Array.Resize(ref nombres, nombres.Length - 1);
            Array.Resize(ref precios, precios.Length - 1);
            pos--;

            Console.WriteLine("\nLibro eliminado correctamente.");



        }
    }
}
