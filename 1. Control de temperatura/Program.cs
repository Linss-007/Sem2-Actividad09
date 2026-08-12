using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.Control_de_temperatura
{
    class Habitacion
    {
        private string nombre;
        private int temperatura;
        public Habitacion(string nombreIng, int TempIng)
        {
            Nombre = nombreIng;
            Temperatura = TempIng;
        }
        public int Temperatura
        {
            get { return temperatura; }
            set
            {
                if (value >= 10 && value <= 35)
                {
                    temperatura = value;
                }
                else
                {
                    Console.WriteLine("Temperatura no válida, intente de nuevo");
                }
            }
        }
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public void MostrarInfo()
        {
            Console.WriteLine("Mostrando datos de la habitación.");
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Temperatura: {temperatura}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el nombre de la habitación");
            string nombreIng = Console.ReadLine();
        MalTemp:
            Console.WriteLine("Ingrese la temperatura de la habitación");
            if (!int.TryParse(Console.ReadLine(), out int tempIng))
            {
                Console.WriteLine("La temperatura no es numerica, intente de nuevo");
                goto MalTemp;
            }
            Habitacion habitacion = new Habitacion(nombreIng, tempIng);
            if(habitacion.Temperatura != tempIng)
            {
                goto MalTemp;
            }
            else
            {
                habitacion.MostrarInfo();
            }
            Console.WriteLine("¿Desea cambiar la temperatura?(s/n)");
        MalOp:
            string op = Console.ReadLine();
            if(op == "s" || op == "S")
            {
                goto MalTemp;
            }
            else if(op == "n" ||  op == "N")
            {
                Console.WriteLine("Gracias por usar el programa, saliendo...");
            }
            else
            {
                Console.WriteLine("Confirmación no válida, intente de nuevo");
                goto MalOp;
            }
        }
    }
}
