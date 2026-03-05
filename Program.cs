// Cree un diccionario de ciudades y muestre solo las claves en una línea y luego solo los valores.
Dictionary<int, string> cities =  new Dictionary<int, string> { {1, "London" }, {2, "New York" }, {3, "Dubai" } };

foreach (var item in cities)
{
    Console.Write($"{item.Key} ");
}
Console.WriteLine("\n");
foreach (var item in cities)
{
    Console.Write($"{item.Value} ");
}