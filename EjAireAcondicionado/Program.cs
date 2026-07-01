using System;

namespace SimuladorAire
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("INGRESO DE DATO -- NUEVO EQUIPO");
            Console.WriteLine("--------------------------------");

            Console.WriteLine("Ingrese la marca:");
            string marca = Console.ReadLine();

            Console.WriteLine("Ingrese los frigorias: ");
            int frigorias = int.Parse(Console.ReadLine());

            Console.Write("¿Es un equipo de Split? (S/N): ");
            bool split = Console.ReadLine().Trim().ToUpper() == "S";

            Console.WriteLine("Ingrese el País de fabricación:");
            string pais = Console.ReadLine();

            Console.Write("¿Es un equipo de Frio Solo? (S/N - 'N' significa Frio/Calor): ");
            bool frioSolo = Console.ReadLine().Trim().ToUpper() == "S";

            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Procesando datos y creando objeto...");

            AIRE miAire = new AIRE(marca, frigorias, split, pais, frioSolo);

            Console.WriteLine("¡Equipo inicializado con éxito!");
            Console.WriteLine("Presione cualquier tecla para abrir el control remoto...");
            Console.ReadKey();
            string opcion = "";
            while (opcion != "0")
            {
                Console.Clear();
                Console.WriteLine($"MODELO EQUIPO: {miAire.MODELO}");

                if (miAire.Encendido)
                {
                    Console.WriteLine($"PANTALLA DIGITAL: [ ON ] | Temp: {miAire.Temperatura}°C");
                }
                else
                {
                    Console.WriteLine("PANTALLA DIGITAL: [ ]");
                }
                Console.WriteLine("[1] Presionar Botón POWER");
                Console.WriteLine("[2] Presionar Botón TEMP + (Sube 1 grado)");
                Console.WriteLine("[3] Presionar Botón TEMP  (Baja 1 grado)");
                Console.WriteLine("[4] Presionar Botón TEMP MAX (Ir al máximo)");
                Console.WriteLine("[5] Presionar Botón TEMP MIN (Ir al mínimo)");
                Console.WriteLine("[0] Salir del simulador");
                Console.Write("Seleccione una opción del control: ");
                opcion = Console.ReadLine();
                switch (opcion)
                {
                    case "1":
                        miAire.POWER();
                        break;
                    case "2":
                        miAire.SUBIR(1);
                        break;
                    case "3":
                        miAire.BAJAR(1);
                        break;
                    case "4":
                        miAire.SUBIR();
                        break;
                    case "5":
                        miAire.BAJAR();
                        break;
                    case "0":
                        Console.WriteLine("Apagando el simulador. ¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}