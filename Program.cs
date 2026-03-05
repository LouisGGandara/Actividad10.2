// Cree un diccionario de productos. Antes de agregar un producto, verifique con ContainsKey si la clave ya existe.
Dictionary<int, string> products  = new Dictionary<int, string>();
int id;
string name;

for (int i = 0; i < 3; i++)
{
    Console.WriteLine("Ingrese código del producto: ");
    id = int.Parse(Console.ReadLine());
    if (products.ContainsKey(id))
    {
        Console.WriteLine("Código ya existe.");
        i--;
    } else
    {
        Console.WriteLine("Ingrese nombre del producto: ");
        name =  Console.ReadLine();
        products.Add(id, name);
    }
}