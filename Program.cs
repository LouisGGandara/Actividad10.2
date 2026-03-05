// Cree un diccionario de productos y muestre todos los códigos y nombres almacenados.
Dictionary<int, string> products  = new Dictionary<int, string> { {1, "Computadora" }, {2, "Cargador" }, {3, "Mouse" } };

foreach (var item in products)
{
    Console.WriteLine($"{item.Key}: {item.Value}");
}
