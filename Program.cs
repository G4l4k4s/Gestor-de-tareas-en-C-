List<string> tareas = new List<string>();
string archivo = "tareas.txt";
if (File.Exists(archivo))
{
    tareas = File.ReadAllLines(archivo).ToList();
}
while (true)
{
    Console.WriteLine("1 - Agregar tarea");
    Console.WriteLine("2 - Ver tareas");
    Console.WriteLine("3 - salir");


    Console.Write("Seleccione una opción: ");
    string opcion = Console.ReadLine();

    if (opcion == "1")
    {
        Console.Write("ingrese la tarea: ");
        String tarea = Console.ReadLine();
        Console.WriteLine($"Tarea agregada: {tarea}");
        tareas.Add(tarea);
        File.WriteAllLines(archivo, tareas);
        Console.WriteLine("Tarea agregada correctamente.");
    }
    if (opcion == "2")
    {
        foreach ( string item in tareas)
        {
            Console.WriteLine($"Tarea: {item}");
        }
    }
    if (opcion == "3")
    {
        Console.WriteLine("Saliendo del programa...");
        break;
    }
}



