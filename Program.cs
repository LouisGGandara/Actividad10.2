// Cree un diccionario de inventario. Permita al usuario eliminar un producto ingresando su código.

Dictionary<int, string> inventory = new Dictionary<int, string> { {1, "Pulparindo" }, {2, "Hidravida" }, {3, "Pasta dental"} };
int code;
Console.WriteLine("Ingrese código del producto para eliminarlo");
code = int.Parse(Console.ReadLine());
if (inventory.ContainsKey(code))
{
    inventory.Remove(code);
}
