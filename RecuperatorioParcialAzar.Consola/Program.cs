namespace RecuperatorioParcialAzar.Consola
{
    using System;
    using System.Collections.Generic;
    using ConsoleTables;

    class Program
    {
        static void Main()
        {
            int totalMediciones = 0;
            double sumaSemanal = 0;
            double[] promediosPorDia = new double[7];

            Console.WriteLine("=== REGISTRO DE TEMPERATURAS ===");

            for (int i = 1; i <= 7; i++)
            {
                string nombreDia = ObtenerNombreDia(i);
                Console.WriteLine($"Dia {i}: {nombreDia}");

                List<double> mediciones = new List<double>();
                int contador = 0;
                string continuar = "S";

                while (continuar.ToUpper() == "S")
                {
                    Console.Write("Ingrese la temperatura en grados Celsius: ");

                    if (!double.TryParse(Console.ReadLine(), out double celsius))
                    {
                        Console.WriteLine("Valor de temperatura no valido.");
                        continue;
                    }

                    if (celsius < -30 || celsius > 50)
                    {
                        Console.WriteLine("Valor fuera de rango (-30 a 50)");
                        continue;
                    }

                    if (celsius <= 15)
                    {
                        Console.WriteLine("<Temperatura: FRIA>");
                    }

                    if (celsius > 15 && celsius <= 25)
                    {
                        Console.WriteLine("<Temperatura: CALIDA>");
                    }

                    if (celsius > 25)
                    {
                        Console.WriteLine("<Temperatura: CALUROSA>");
                    }

                    contador++;
                    mediciones.Add(celsius);

                    double fahrenheit = ConvertirCelsiusAFahrenheit(celsius);
                    double kelvin = ConvertirCelsiusAKelvin(celsius);

                    Console.WriteLine($"Medicion: #{contador}");
                    Console.WriteLine($"Celsius: {celsius:F2}°C");
                    Console.WriteLine($"Fahrenheit: {fahrenheit:F2}°F");
                    Console.WriteLine($"Kelvin: {kelvin:F2}K");

                    Console.Write("¿Desea ingresar otra temperatura? (S/N): ");
                    continuar = Console.ReadLine();
                }

                if (mediciones.Count > 0)
                {
                    double max = double.MinValue;
                    double min = double.MaxValue;
                    double suma = 0;

                    for (int j = 0; j < mediciones.Count; j++)
                    {
                        double temperatura = mediciones[j];

                        if (temperatura > max)
                        {
                            max = temperatura;
                        }
                        if (temperatura < min)
                        {
                            min = temperatura;
                        }
                        suma += temperatura;
                    }

                    double promedioDiario = suma / mediciones.Count;
                    promediosPorDia[i - 1] = promedioDiario;

                    totalMediciones += mediciones.Count;
                    sumaSemanal += promedioDiario;

                    var tabla = new ConsoleTable("Resumen", "Valor");
                    tabla.AddRow("Cantidad de mediciones", mediciones.Count);
                    tabla.AddRow("Temperatura maxima", $"{max:F2}°C");
                    tabla.AddRow("Temperatura minima", $"{min:F2}°C");
                    tabla.AddRow("Promedio del dia", $"{promedioDiario:F2}°C");

                    Console.WriteLine("====================================");
                    Console.WriteLine("          RESUMEN DEL DIA");
                    tabla.Write(Format.MarkDown);
                    Console.WriteLine("====================================");
                }
                else
                {
                    promediosPorDia[i - 1] = double.NaN;
                }
            }

            Console.WriteLine("====================");
            Console.WriteLine("   RESUMEN SEMANAL");
            Console.WriteLine("====================");

            double promedioSemanal = sumaSemanal / 7;

            int diaMax = ObtenerPromedioMax(promediosPorDia);
            int diaMin = ObtenerPromedioMin(promediosPorDia);

            Console.WriteLine($"Total de mediciones: {totalMediciones}");
            Console.WriteLine($"Promedio semanal: {promedioSemanal:F2}°C");
            Console.WriteLine($"Dia con mayor promedio: {ObtenerNombreDia(diaMax + 1)} ({promediosPorDia[diaMax]:F2}°C)");
            Console.WriteLine($"Dia con menor promedio: {ObtenerNombreDia(diaMin + 1)} ({promediosPorDia[diaMin]:F2}°C)");
        }

        static string ObtenerNombreDia(int nombre)
        {
            switch (nombre)
            {
                case 1: return "Lunes";
                case 2: return "Martes";
                case 3: return "Miercoles";
                case 4: return "Jueves";
                case 5: return "Viernes";
                case 6: return "Sabado";
                case 7: return "Domingo";
                default: return "";
            }
        }

        static double ConvertirCelsiusAFahrenheit(double celsius)
        {
            return (celsius * 1.8) + 32;
        }
        static double ConvertirCelsiusAKelvin(double celsius)
        {
            return celsius + 273.15;
        }

        static int ObtenerPromedioMax(double[] promedios)
        {
            double max = double.MinValue;
            int indice = 0;

            for (int i = 0; i < promedios.Length; i++)
            {
                if (promedios[i] > max)
                {
                    max = promedios[i];
                    indice = i;
                }
            }
            return indice;
        }

        static int ObtenerPromedioMin(double[] promedios)
        {
            double min = double.MaxValue;
            int indice = 0;

            for (int i = 0; i < promedios.Length; i++)
            {
                if (promedios[i] < min)
                {
                    min = promedios[i];
                    indice = i;
                }
            }
            return indice;
        }
    }
}