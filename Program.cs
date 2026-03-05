// Cree un diccionario de empleados y muestre un mensaje con el siguiente formato: ID: ___ Nombre: ___
Dictionary<int, string> employees =  new Dictionary<int, string> { {1, "Mike Johnson" }, {2, "Carlos Gutierrez" }, {3, "Abdul Jahari" } };

foreach (var item in employees)
{
    Console.WriteLine($"ID: {item.Key} Nombre: {item.Value}");
}