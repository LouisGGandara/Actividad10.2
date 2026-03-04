// Cree un diccionario que almacene usuario y contraseña. Imprima la contraseña de un usuario específico.

Dictionary<string, string> usernamePassword = new Dictionary<string, string>();
string username;
string password;
string option;
do
{
    Console.WriteLine("Ingrese el usuario a agregar: ");
    username = Console.ReadLine();
    if (usernamePassword.ContainsKey(username))
    {
        Console.WriteLine("Usuario ya existe!");
    } else
    {
        Console.WriteLine("Ingrese contraseña: ");
        password = Console.ReadLine();
        usernamePassword.Add(username, password);
        Console.WriteLine("Usuario guardado!");
    }
    Console.WriteLine("Si desea salir, ingrese 0, si no ingresa cualquier otro valor.");
    option = Console.ReadLine();

} while (option != "0");

Console.WriteLine("Ingrese el usuario para ver su contraseña: ");
username =  Console.ReadLine();
if (usernamePassword.ContainsKey(username))
{
    Console.WriteLine($"La contraseña de {username} es: {usernamePassword[username]}");
} else
{
    Console.WriteLine("Usuario no existe!");
}