using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3.Control_de_inventario
{
    class Inventario
    {
        private string codigo;
        private string descripcion;
        private double precio;
        private int existencias;
        public Inventario(string codigoIng, string descripIng, double precioIng, int existIng)
        {
            Codigo = codigoIng;
            Descripcion = descripIng;
            Precio = precioIng;
            Existencias = existIng;
        }
        public int Existencias
        {
            get { return existencias; }
            set
            {
                if (value > 0)
                {
                    existencias = value;
                }
            }
        }

        public double Precio
        {
            get { return precio; }
            set
            {
                if (value > 0)
                {
                    precio = value;
                }
            }
        }

        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }

        public string Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }
        public void MostrarInfo()
        {
            Console.WriteLine("Mostrando datos del producto");
            Console.WriteLine("Codigo: " + codigo);
            Console.WriteLine("Descripción: " + descripcion);
            Console.WriteLine("Precio: Q" + precio);
            Console.WriteLine("Existencias: " + existencias);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidad;
            double precio;
            int op;
            void PedirCant()
            {
                Console.WriteLine("Cantidad de existencias: ");
            MalCant:
                if (!int.TryParse(Console.ReadLine(), out cantidad))
                {
                    Console.WriteLine("Cantidad no numerica, intente de nuevo");
                    goto MalCant;
                }
            }
            void PedirPrecio()
            {
                Console.WriteLine("Precio: ");
            MalPrecio:
                if (!double.TryParse(Console.ReadLine(), out precio))
                {
                    Console.WriteLine("Precio no numerico, intente de nuevo");
                    goto MalPrecio;
                }
            }
            Console.WriteLine("Ingrese los datos del producto");
            Console.WriteLine("Codigo: ");
            string codigoIng = Console.ReadLine();
            Console.WriteLine("Descripción: ");
            string descripcion = Console.ReadLine();
            PedirCant();
            PedirPrecio();
        MalDato:
            Inventario inventario = new Inventario(codigoIng, descripcion, precio, cantidad);
            if(inventario.Existencias != cantidad)
            {
                Console.WriteLine("Cantidad no válida, intente de nuevo");
                PedirCant();
                goto MalDato;
            }
            else if(inventario.Precio != precio)
            {
                Console.WriteLine("Precio no válido, intente de nuevo");
                PedirPrecio();
                goto MalDato;
            }
            do
            {
                Console.WriteLine("Ingrese la operación a realizar");
                Console.WriteLine("1. Agregar unidades");
                Console.WriteLine("2. Retirar unidades");
                Console.WriteLine("3. Mostrar info");
                Console.WriteLine("4. Salir");
                Console.WriteLine("Elija una opción");
            MalOp:
                if (!int.TryParse(Console.ReadLine(), out op))
                {
                    Console.WriteLine("La opción no es numerica, intente de nuevo");
                    goto MalOp;
                }

                switch (op)
                {
                    case 1:
                        Console.Clear();
                        Console.WriteLine("Ingrese la cantidad a Agregar");
                    MalAgregar:
                        if (!int.TryParse(Console.ReadLine(), out int agregar) || agregar <= 0)
                        {
                            Console.WriteLine("La cantidad no es válida, intente de nuevo");
                            goto MalAgregar;
                        }
                        inventario.Existencias += agregar;
                        Console.WriteLine("Cantidad agregada con exito");
                        break;
                    case 2:
                        Console.Clear();
                        Console.WriteLine("Ingrese la cantidad a Retirar");
                    MalRe:
                        if (!int.TryParse(Console.ReadLine(), out int retirar) || retirar <= 0)
                        {
                            Console.WriteLine("La cantidad no es válida, intente de nuevo");
                            goto MalRe;
                        }
                        inventario.Existencias -= retirar;
                        Console.WriteLine("Cantidad retirada con exito");
                        break;
                    case 3:
                        Console.Clear();
                        inventario.MostrarInfo();
                        break;
                    case 4:
                        Console.WriteLine("Gracias por usar el programa, intente de nuevo");
                        break;
                    default:
                        Console.WriteLine("Opción no existente");
                        break;
                }
            } while (op != 4);
        }
    }
}
