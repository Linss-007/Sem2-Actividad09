using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.Cuenta_de_ahorro
{
    class Cuenta
    {
        private string propietario;
        private int noCuenta;
        private double saldo;
        public Cuenta(string propIng, int cuentIng, double saldoIng)
        {
            Propietario = propIng;
            NoCuenta = cuentIng;
            Saldo = saldoIng;
        }
        public double Saldo
        {
            get { return saldo; }
            set
            {
                if (value >= 100 && value <= 50000)
                {
                    saldo = value;
                }
                else
                {
                    Console.WriteLine("Saldo no válido, intente de nuevo");
                }
            }
        }
        public int NoCuenta
        {
            get { return noCuenta; }
            set
            {
                if (value > 0)
                {
                    noCuenta = value;
                }
                else
                {
                    Console.WriteLine("Numero no válido, intente de nuevo");
                }
            }
        }
        public string Propietario
        {
            get { return propietario; }
            set { propietario = value; }
        }
        public void MostrarInfo()
        {
            Console.WriteLine("Datos de la cuenta");
            Console.WriteLine($"Propietario: {propietario}");
            Console.WriteLine($"Numero de cuenta: {noCuenta}");
            Console.WriteLine($"Saldo: {saldo}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int cuentIng;
            double saldoIng;
            int op;
            void PedirCuenta()
            {
                Console.WriteLine("Ingrese el numero de cuenta");
            MalCuent:
                if (!int.TryParse(Console.ReadLine(), out cuentIng))
                {
                    Console.WriteLine("La cuenta no es numerica, intente de nuevo");
                    goto MalCuent;
                }
            }
            void PedirSaldo()
            {
                Console.WriteLine("Ingrese el saldo de la cuenta");
            MalSal:
                if (!double.TryParse(Console.ReadLine(), out saldoIng))
                {
                    Console.WriteLine("El saldo ingresado no es numerico, intente de nuevo");
                    goto MalSal;
                }
            }
            Console.WriteLine("Ingrese el propietario de la cuenta");
            string propIng = Console.ReadLine();
            PedirCuenta();
            PedirSaldo();
        MalDato:
            Cuenta cuenta = new Cuenta(propIng, cuentIng, saldoIng);
            if(cuenta.NoCuenta != cuentIng)
            {
                PedirCuenta();
                goto MalDato;
            }
            else if(cuenta.Saldo != saldoIng)
            {
                PedirSaldo();
                goto MalDato;
            }
            else
            {
                Console.WriteLine("Cuenta registrada");
            }
            do
            {
                Console.WriteLine("Ingrese la transacción a realizar");
                Console.WriteLine("1. Retirar");
                Console.WriteLine("2. Depositar");
                Console.WriteLine("3. Mostrar info");
                Console.WriteLine("4. Salir");
                Console.WriteLine("Elija una opción");
            MalOp:
                if (!int.TryParse(Console.ReadLine(), out op))
                {
                    Console.WriteLine("La opción no es numerica, intente de nuevo");
                    goto MalOp;
                }

                switch(op)
                {
                    case 1:
                        Console.Clear();
                        Console.WriteLine("Ingrese la cantidad a retirar");
                    MalRe:
                        if (!double.TryParse(Console.ReadLine(), out double retiro) || retiro <= 0)
                        {
                            Console.WriteLine("La cantidad no es válida, intente de nuevo");
                            goto MalRe;
                        }
                        cuenta.Saldo -= retiro;
                        Console.WriteLine("Saldo retirado con exito!");
                        break;
                    case 2:
                        Console.Clear();
                        Console.WriteLine("Ingrese la cantidad a depositar");
                    MalDe:
                        if (!double.TryParse(Console.ReadLine(), out double deposito) || deposito <= 0)
                        {
                            Console.WriteLine("La cantidad no es válida, intente de nuevo");
                            goto MalDe;
                        }
                        cuenta.Saldo += deposito;
                        Console.WriteLine("Saldo depositado con exito!");
                        break;
                    case 3:
                        cuenta.MostrarInfo();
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
