using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class caja
    {
        static void Main(string[] args)
        {
            PilaAlmacenamiento almacen = new PilaAlmacenamiento();
            bool continuar = true;

            while (continuar)
            {
                Console.Clear(); 
                Console.WriteLine("======= MENÚ DE GESTIÓN DE ALMACÉN =======");
                Console.WriteLine("1.Apilar Caja");
                Console.WriteLine("2.Mostrar Inventario (Pesadas/Livianas)");
                Console.WriteLine("3.Buscar caja por código");
                Console.WriteLine("4.Desapilar Caja");
                Console.WriteLine("5.Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Ingrese Código: ");
                        string cod = Console.ReadLine();
                        Console.Write("Ingrese Descripción: ");
                        string desc = Console.ReadLine();
                        Console.Write("Ingrese Peso (kg): ");
                        double peso = double.Parse(Console.ReadLine());

                        almacen.RegistrarLlegada(cod, desc, peso);
                        break;


                    case "2":
                        almacen.MostrarInventario();
                        break;

                    case "3":
                        Console.Write("Ingrese el código a buscar: ");
                        string busqueda = Console.ReadLine();
                        almacen.BuscarPorCodigo(busqueda);
                        break;

                    case "4":
                        Console.WriteLine("\n¿De qué inventario desea retirar la última caja?");
                        Console.WriteLine("1. Lista Pesadas (>50kg)");
                        Console.WriteLine("2. Lista Livianas (<=50kg)");
                        Console.Write("Seleccione: ");
                        int subOpcion = int.Parse(Console.ReadLine());

                        almacen.DesapilarDelInventario();
                        break;

                    case "5":
                        continuar = false;
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }

                if (opcion != "6")
                {
                    Console.WriteLine("Presione cualquier boton para volver al menú...");
                    Console.ReadKey();
                }
            }
        }
    }
}
