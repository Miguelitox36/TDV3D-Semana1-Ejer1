using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejer1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("MENÚ DE EJERCICIOS");
                Console.WriteLine("1. Calcular área y perímetro de un rectángulo");
                Console.WriteLine("2. Calcular área de un triángulo");
                Console.WriteLine("3. Verificar si un año es bisiesto");
                Console.WriteLine("4. Calculadora simple (una operación)");
                Console.WriteLine("5. Calculadora continua (múltiples operaciones)");
                Console.WriteLine("6. Salir");
                Console.Write("\nSeleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        CalcularRectangulo();
                        break;
                    case "2":
                        CalcularTriangulo();
                        break;
                    case "3":
                        VerificarAñoBisiesto();
                        break;
                    case "4":
                        CalculadoraSimple();
                        break;
                    case "5":
                        CalculadoraContinua();
                        break;
                    case "6":
                        continuar = false;
                        Console.WriteLine("\n¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida.");
                        break;
                }

                if (continuar && opcion != "6")
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        static void CalcularRectangulo()
        {
            Console.Clear();
            Console.WriteLine("CÁLCULO DE RECTÁNGULO\n");

            double baseRect = LeerNumeroPositivo("Ingrese la base del rectángulo: ");
            double altura = LeerNumeroPositivo("Ingrese la altura del rectángulo: ");

            double area = baseRect * altura;
            double perimetro = 2 * (baseRect + altura);

            Console.WriteLine($"\nRESULTADOS");
            Console.WriteLine($"Base: {baseRect}");
            Console.WriteLine($"Altura: {altura}");
            Console.WriteLine($"Área: {area}");
            Console.WriteLine($"Perímetro: {perimetro}");
        }

        static void CalcularTriangulo()
        {
            Console.Clear();
            Console.WriteLine("CÁLCULO DE TRIÁNGULO\n");

            double baseTriangulo = LeerNumeroPositivo("Ingrese la base del triángulo: ");
            double altura = LeerNumeroPositivo("Ingrese la altura del triángulo: ");

            double area = (baseTriangulo * altura) / 2;

            Console.WriteLine($"\nRESULTADOS");
            Console.WriteLine($"Base: {baseTriangulo}");
            Console.WriteLine($"Altura: {altura}");
            Console.WriteLine($"Área: {area}");
        }

        static void VerificarAñoBisiesto()
        {
            Console.Clear();
            Console.WriteLine("VERIFICADOR DE AÑO BISIESTO\n");

            Console.Write("Ingrese un año: ");
            int año;

            while (!int.TryParse(Console.ReadLine(), out año))
            {
                Console.Write("Por favor, ingrese un año válido: ");
            }

            bool esBisiesto = (año % 4 == 0 && año % 100 != 0) || (año % 400 == 0);

            Console.WriteLine($"\nRESULTADO");
            Console.WriteLine($"El año {año} {(esBisiesto ? "SÍ" : "NO")} es bisiesto.");

            if (esBisiesto)
            {
                Console.WriteLine("Este año tiene 366 días (febrero tiene 29 días).");
            }
            else
            {
                Console.WriteLine("Este año tiene 365 días (febrero tiene 28 días).");
            }
        }

        static void CalculadoraSimple()
        {
            Console.Clear();
            Console.WriteLine("CALCULADORA SIMPLE\n");

            double num1 = LeerNumero("Ingrese el primer número: ");
            double num2 = LeerNumero("Ingrese el segundo número: ");

            Console.WriteLine("\nOperaciones disponibles:");
            Console.WriteLine("+ : Suma");
            Console.WriteLine("- : Resta");
            Console.WriteLine("* : Multiplicación");
            Console.WriteLine("/ : División");
            Console.WriteLine("% : Módulo (resto)");
            Console.Write("\nIngrese el símbolo de la operación: ");

            string operacion = Console.ReadLine();

            double resultado = RealizarOperacion(num1, num2, operacion);

            if (!double.IsNaN(resultado))
            {
                Console.WriteLine($"\nRESULTADO");
                Console.WriteLine($"{num1} {operacion} {num2} = {resultado}");
            }
        }

        static void CalculadoraContinua()
        {
            Console.Clear();
            Console.WriteLine("CALCULADORA CONTINUA\n");

            double resultado = LeerNumero("Ingrese el primer número: ");
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine($"\nResultado actual: {resultado}");
                Console.WriteLine("\nOperaciones: +, -, *, /, %");
                Console.Write("Ingrese operación (o 'salir' para terminar): ");

                string operacion = Console.ReadLine().Trim();

                if (operacion.ToLower() == "salir")
                {
                    continuar = false;
                    Console.WriteLine($"\nRESULTADO FINAL");
                    Console.WriteLine($"Resultado: {resultado}");
                    continue;
                }

                if (operacion != "+" && operacion != "-" && operacion != "*" &&
                    operacion != "/" && operacion != "%")
                {
                    Console.WriteLine("Operación no válida. Intente nuevamente.");
                    continue;
                }

                double siguienteNumero = LeerNumero("Ingrese el siguiente número: ");
                double nuevoResultado = RealizarOperacion(resultado, siguienteNumero, operacion);

                if (!double.IsNaN(nuevoResultado))
                {
                    Console.WriteLine($"{resultado} {operacion} {siguienteNumero} = {nuevoResultado}");
                    resultado = nuevoResultado;
                }
                else
                {
                    Console.WriteLine("El resultado actual se mantiene.");
                }
            }
        }

        static double RealizarOperacion(double num1, double num2, string operacion)
        {
            switch (operacion)
            {
                case "+":
                    return num1 + num2;
                case "-":
                    return num1 - num2;
                case "*":
                    return num1 * num2;
                case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("\n¡Error! No se puede dividir entre cero.");
                        return double.NaN;
                    }
                    return num1 / num2;
                case "%":
                    if (num2 == 0)
                    {
                        Console.WriteLine("\n¡Error! No se puede calcular módulo con divisor cero.");
                        return double.NaN;
                    }
                    return num1 % num2;
                default:
                    Console.WriteLine("\n¡Operación no válida!");
                    return double.NaN;
            }
        }

        static double LeerNumero(string mensaje)
        {
            double numero;
            Console.Write(mensaje);

            while (!double.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Por favor, ingrese un número válido: ");
            }

            return numero;
        }

        static double LeerNumeroPositivo(string mensaje)
        {
            double numero;

            do
            {
                Console.Write(mensaje);
                while (!double.TryParse(Console.ReadLine(), out numero))
                {
                    Console.Write("Por favor, ingrese un número válido: ");
                }

                if (numero <= 0)
                {
                    Console.WriteLine("El número debe ser positivo.");
                }

            } while (numero <= 0);

            return numero;
        }
    }
}
