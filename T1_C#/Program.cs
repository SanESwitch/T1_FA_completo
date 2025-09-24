using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T1_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                string carrera; double
                costoCiclo = 0, montoFinal = 0; int creditos; double promedio; string
                colegio, pago;

                Console.Write("Ingrese la carrera: ");
                carrera = Console.ReadLine().ToUpper();

                if (carrera == "MEDICINA") costoCiclo = 22500;
                else if (carrera == "ENFERMERIA") costoCiclo = 15300;
                else if (carrera == "PSICOLOGIA") costoCiclo = 12000;
                else if (carrera == "NUTRICION") costoCiclo = 10000;
                else if (carrera == "ELECTRONICA") costoCiclo = 17000;
                else if (carrera == "SISTEMAS") costoCiclo = 17500;
                else if (carrera == "INDUSTRIAL") costoCiclo = 17500;
                else if (carrera == "MECATRONICA") costoCiclo = 20300;
                else if (carrera == "ADMINISTRACION") costoCiclo = 13500;
                else if (carrera == "CONTABILIDAD") costoCiclo = 14000;
                else if (carrera == "MARKETING") costoCiclo = 16700;
                else if (carrera == "INICIAL") costoCiclo = 10000;
                else if (carrera == "PRIMARIA") costoCiclo = 12000;
                else if (carrera == "SECUNDARIA") costoCiclo = 12000;
                else
                {
                    Console.WriteLine("Carrera no encontrada.");
                    return;
                }

                Console.Write("Ingrese la cantidad de créditos: ");
                creditos = int.Parse(Console.ReadLine());

                if (creditos >= 1 && creditos <= 12)
                    costoCiclo = costoCiclo * 0.75;
                else if (creditos >= 13 && creditos <= 22)
                    costoCiclo = costoCiclo * 1.0;
                else if (creditos >= 23 && creditos <= 26)
                    costoCiclo = costoCiclo * 1.15;
                else
                {
                    Console.WriteLine("Cantidad de créditos inválida.");
                    return;
                }

                Console.Write("Ingrese su promedio general: ");
                promedio = double.Parse(Console.ReadLine());

                if (promedio >= 16)
                    costoCiclo = costoCiclo * 0.90;

                Console.Write("¿Proviene de colegio nacional? (SI/NO): ");
                colegio = Console.ReadLine().ToUpper();

                if (colegio == "SI")
                    costoCiclo = costoCiclo * 0.85;


                Console.Write("¿Desea pagar al CONTADO o en CUOTAS (escribir)? ");
                pago = Console.ReadLine().ToUpper();

                if (pago == "CONTADO")
                {
                    montoFinal = costoCiclo * 0.95;
                    Console.WriteLine("Monto total a pagar al contado: " + montoFinal);
                }
                else if (pago == "CUOTAS")
                {
                    montoFinal = costoCiclo * 1.05;
                    Console.WriteLine("Monto total a pagar fraccionado: " + montoFinal);
                    Console.WriteLine("Cada cuota de 5 meses: " + (montoFinal / 5));
                }
                else
                {
                    Console.WriteLine("Opción de pago no válida.");
                    return;
                }

                Console.WriteLine("Monto final calculado: " + montoFinal);
            }
        }
    }
}
