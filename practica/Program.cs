using prac;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            pila ld = new pila();
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("=== GESTIÓN DE ALMACÉN ===");
                Console.WriteLine("1. Agregar contenedor (Push)");
                Console.WriteLine("2. Retirar contenedor específico");
                Console.WriteLine("3. Mostrar contenedores");
                Console.WriteLine("4. Buscar contenedor");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            Console.WriteLine("Ingrese el id del contenedor:");
                            int id = int.Parse(Console.ReadLine());
                            Console.WriteLine("Ingrese el nombre del contenedor:");
                            string nom = Console.ReadLine();
                            ld.push(id, nom); // Ahora usa push
                            break;

                        case 2:
                            Console.WriteLine("Ingrese el ID del contenedor a retirar:");
                            int idRetirar = int.Parse(Console.ReadLine());
                            ld.retirarEspecifico(idRetirar); // Llama a la lógica principal
                            Console.ReadKey();
                            break;

                        case 3:
                            ld.mostrar();
                            Console.ReadKey();
                            break;

                        case 4:
                            Console.WriteLine("Ingrese el ID del contenedor a buscar:");
                            int idbuscar = int.Parse(Console.ReadLine());
                            ld.buscar(idbuscar);
                            Console.ReadKey();
                            break;
                    }
                }
            } while (opcion != 5);
        }
    }
}