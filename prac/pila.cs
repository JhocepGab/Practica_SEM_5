using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prac
{
    public class pila
    {
        public nodo primero = null; // Representa el TOPE de la pila

        // Método Push: Inserta siempre en la parte superior (LIFO)
        public void push(int id, string nom)
        {
            nodo nuevo = new nodo { Id = id, nombre = nom };
            nuevo.sig = primero;
            primero = nuevo;
        }

        // Método Pop: Retira y devuelve el contenedor de la parte superior
        public nodo pop()
        {
            if (primero != null)
            {
                nodo temp = primero;
                primero = primero.sig; // El tope ahora es el que estaba debajo
                return temp;
            }
            return null;
        }

        public void mostrar()
        {
            if (primero == null)
            {
                Console.WriteLine("El almacén está vacío.");
                return;
            }

            nodo temp = primero;
            Console.WriteLine("--- TOPE DE LA PILA ---");
            while (temp != null)
            {
                Console.WriteLine("Id: " + temp.Id + " | Contenedor: " + temp.nombre);
                temp = temp.sig;
            }
            Console.WriteLine("--- BASE DE LA PILA ---");
        }

        // LÓGICA PRINCIPAL: Retirar un contenedor moviendo los de arriba
        public void retirarEspecifico(int idbuscar)
        {
            pila pilaAuxiliar = new pila();
            bool encontrado = false;

            // 1. Desapilar hasta encontrar el objetivo
            while (primero != null)
            {
                if (primero.Id == idbuscar)
                {
                    nodo eliminado = pop();
                    Console.WriteLine("\n[EXITO] Contenedor retirado permanentemente: Id " + eliminado.Id + " - " + eliminado.nombre);
                    encontrado = true;
                    break;
                }
                else
                {
                    nodo movido = pop();
                    Console.WriteLine("Moviendo temporalmente: Id " + movido.Id);
                    pilaAuxiliar.push(movido.Id, movido.nombre);
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("\n[ERROR] El contenedor especificado no se encuentra en el almacén.");
            }

            // 2. Regresar los contenedores de la pila auxiliar a la pila original
            Console.WriteLine("\nReorganizando almacén...");
            while (pilaAuxiliar.primero != null)
            {
                nodo regresado = pilaAuxiliar.pop();
                push(regresado.Id, regresado.nombre);
            }
            Console.WriteLine("Almacén reorganizado.");
        }

        public void buscar(int idbuscar)
        {
            nodo temp = primero;
            while (temp != null)
            {
                if (temp.Id == idbuscar) // Corrección: Faltaba comparar el ID
                {
                    Console.WriteLine("Contenedor ENCONTRADO: Id " + temp.Id + " - " + temp.nombre);
                    return;
                }
                temp = temp.sig;
            }
            Console.WriteLine("Contenedor NO encontrado.");
        }
    }
}