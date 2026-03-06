// Desarrolle un programa que permita registrar usuarios y validar si ya existen antes de agregarlos.

Dictionary<string, string> users = new Dictionary<string, string>();
string username;
string password;
string option;
do
{
    Console.WriteLine("Ingrese usuario a crear: ");
    username = Console.ReadLine();
    if (users.ContainsKey(username))
    {
        Console.WriteLine("Usuario ya existe. Intente de nuevo...");
        Console.ReadKey();
    } else
    {
        Console.WriteLine("Ingrese contraseña: ");
        password = Console.ReadLine();
        Console.ReadKey();
        users.Add(username, password);
        Console.WriteLine("Guardado");
    }
    Console.WriteLine("Si gusta salir, ingrese 0");
    Console.WriteLine("Si no, ingrese cualquier otro valor");
    option = Console.ReadLine();    
} while (option != "0");
            