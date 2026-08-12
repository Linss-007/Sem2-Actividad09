using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10.Sistema_de_reservaciones
{
    class Reservacion
    {
        private string codigo;
        private string cliente;
        private int cantPersonas;
        private double costo;
        public Reservacion(string codigoIng, string clientIng, int cantPerIng, double costoIng)
        {
            Codigo = codigoIng;
            Cliente = clientIng;
            CantPersonas = cantPerIng;
            Costo = costoIng;
        }
        public double Costo
        {
            get { return costo; }
            set { costo = value; }
        }

        public int CantPersonas
        {
            get { return cantPersonas; }
            set { cantPersonas = value; }
        }

        public string Cliente
        {
            get { return cliente; }
            set { cliente = value; }
        }

        public string Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }
        public virtual void MostrarInfo()
        {
            Console.WriteLine("Mostrando datos de la reservación");
            Console.WriteLine("Codigo: " + codigo);
            Console.WriteLine("Cliente: " + cliente);
            Console.WriteLine("Cantidad de personas: " + cantPersonas);
            Console.WriteLine("Costo total: Q"+ costo);
        }
    }
    class ResEspecial : Reservacion
    {
        private string tipo;
        private int horas;
        public ResEspecial(string codigoIng, string clientIng, int cantPerIng, double costoIng, string tipoIng, int horasIng) : base(codigoIng,clientIng,cantPerIng,costoIng)
        {
            TipoEvento = tipoIng;
            HorasContratadas = horasIng;
        }
        public int HorasContratadas
        {
            get { return horas; }
            set { horas = value; }
        }

        public string TipoEvento
        {
            get { return tipo; }
            set { tipo = value; }
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }
}
