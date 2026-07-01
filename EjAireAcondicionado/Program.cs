using EjAireAcondicionado;

Console.WriteLine("========================================");
Console.WriteLine("   INGRESO DE DATOS - NUEVO EQUIPO");
Console.WriteLine("========================================");

Console.Write(" Ingrese la Marca: ");
string marca = Console.ReadLine();

Console.Write(" Ingrese las Frigorías: ");
int frigorias = Convert.ToInt32(Console.ReadLine());

Console.Write(" ¿Es un equipo Split? (S/N): ");
bool split = Console.ReadLine().ToUpper() == "S";

Console.Write(" Ingrese el País de fabricación: ");
string pais = Console.ReadLine();

Console.Write(" ¿Es un equipo de Frío Solo? (S/N - 'N' significa Frío/Calor): ");
bool frioSolo = Console.ReadLine().ToUpper() == "S";

Console.WriteLine("========================================");
Console.WriteLine(" Procesando datos y creando objeto...");

AIRE aire = new AIRE(marca, frigorias, split, pais, frioSolo);

Console.WriteLine(" ¡Equipo inicializado con éxito!");
Console.WriteLine(" Presione cualquier tecla para abrir el Control Remoto...");
Console.ReadKey();

int opcion;

do
{
    Console.Clear();

    Console.WriteLine("========================================");
    Console.WriteLine("        CONTROL REMOTO");
    Console.WriteLine("========================================");
    Console.WriteLine("MODELO: " + aire.MODELO);

    if (aire.Encendido)
    {
        Console.WriteLine("Estado: On");
    }
    else
    {
        Console.WriteLine("Estado: Off");
    }
    Console.WriteLine("Temperatura: " + aire.Temperatura + "°C");

    Console.WriteLine();
    Console.WriteLine("1. POWER");
    Console.WriteLine("2. SUBIR (Máximo)");
    Console.WriteLine("3. SUBIR (Grados)");
    Console.WriteLine("4. BAJAR (Mínimo)");
    Console.WriteLine("5. BAJAR (Grados)");
    Console.WriteLine("0. Salir");
    Console.Write("Opción: ");

    opcion = Convert.ToInt32(Console.ReadLine());

    switch (opcion)
    {
        case 1:
            aire.POWER();
            break;

        case 2:
            aire.SUBIR();
            break;

        case 3:
            Console.Write("¿Cuántos grados desea subir?: ");
            int subir = Convert.ToInt32(Console.ReadLine());
            aire.SUBIR(subir);
            break;

        case 4:
            aire.BAJAR();
            break;

        case 5:
            Console.Write("¿Cuántos grados desea bajar?: ");
            int bajar = Convert.ToInt32(Console.ReadLine());
            aire.BAJAR(bajar);
            break;

        case 0:
            break;

        default:
            Console.WriteLine("Opción inválida.");
            Console.ReadKey();
            break;
    }

} while (opcion != 0);