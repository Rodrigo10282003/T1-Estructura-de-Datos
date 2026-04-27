using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class PilaAlmacenamiento
    {
        private Caja cimaPila = null; 
        private Caja listaPesadas = null; 
        private Caja listaLivianas = null; 

        public void RegistrarLlegada(string cod, string desc, double peso)
        {
            Caja nuevaCaja = new Caja(cod, desc, peso);
            nuevaCaja.Siguiente = cimaPila;
            cimaPila = nuevaCaja;

            Console.WriteLine("Caja apilada correctamente ");
        }


        public void RealizarInventario()
        {
            while (cimaPila != null)
            {
                Caja cajaExtraida = cimaPila;
                cimaPila = cimaPila.Siguiente;
                cajaExtraida.Siguiente = null;

                if (cajaExtraida.Peso > 50)
                    InsertarAlFinal(ref listaPesadas, cajaExtraida);
                else
                    InsertarAlFinal(ref listaLivianas, cajaExtraida);
            }
            Console.WriteLine("Inventario completado. Pila vacía.");
        }

        private void InsertarAlFinal(ref Caja lista, Caja nueva)
        {
            if (lista == null)
            {
                lista = nueva;
            }
            else
            {
                Caja aux = lista;
                while (aux.Siguiente != null) aux = aux.Siguiente;
                aux.Siguiente = nueva;
            }
        }

        public void MostrarInventario()
        {
            Console.WriteLine("LISTA DE CAJAS PESADAS (>50kg)");
            MostrarLista(listaPesadas);
            Console.WriteLine("LISTA DE CAJAS LIVIANAS (<=50kg)");
            MostrarLista(listaLivianas);
        }

        private void MostrarLista(Caja lista)
        {
            if (lista == null) { Console.WriteLine("Vacía."); return; }
            Caja aux = lista;
            while (aux != null)
            {
                Console.WriteLine(aux.ToString());
                aux = aux.Siguiente;
            }
        }

        public void BuscarPorCodigo(string codigo)
        {
            Console.WriteLine("Buscando código: {codigo}...");
            if (BuscarEnLista(listaPesadas, codigo) || BuscarEnLista(listaLivianas, codigo))
                return;

            Console.WriteLine("Resultado: Caja no encontrada en el inventario.");
        }

        private bool BuscarEnLista(Caja lista, string cod)
        {
            Caja aux = lista;
            while (aux != null)
            {
                if (aux.Codigo == cod)
                {
                    Console.WriteLine("Encontrada: " + aux.ToString());
                    return true;
                }
                aux = aux.Siguiente;
            }
            return false;
        }

        public void DesapilarDelInventario(int tipoLista)
        {
            if (tipoLista == 1)
                EliminarUltimoNodo(ref listaPesadas, "Pesadas");
            else
                EliminarUltimoNodo(ref listaLivianas, "Livianas");
        }

        private void EliminarUltimoNodo(ref Caja lista, string nombreLista)
        {
            if (lista == null)
            {
                Console.WriteLine($"La lista de {nombreLista} ya está vacía.");
                return;
            }

            if (lista.Siguiente == null)
            {
                Console.WriteLine($"Retirando única caja: {lista.Codigo}");
                lista = null;
                return;
            }

            Caja actual = lista;
            while (actual.Siguiente.Siguiente != null)
            {
                actual = actual.Siguiente;
            }

            Console.WriteLine($"Retirando última caja de la lista {nombreLista}: {actual.Siguiente.Codigo}");
            actual.Siguiente = null;
        }

        internal void DesapilarDelInventario()
        {
            throw new NotImplementedException();
        }
    }
}
