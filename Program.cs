// Cree un diccionario donde la clave sea el código de producto (int) y el valor el nombre del producto. Agregue 3 productos e imprímalos.
Dictionary<int, string> products = new Dictionary<int, string>();
int code;
string name;

for  (int i = 0; i < 3; i++)
{
    Console.WriteLine("Ingrese codigo de producto: ");
    code = int.Parse(Console.ReadLine());
    if (products.ContainsKey(code))
    {
        Console.WriteLine("Codigo ya existe.");
        i--;
    } else
    {
        Console.WriteLine("Ingrese nombre de producto: ");
        name = Console.ReadLine();
        products.Add(code, name);
        Console.WriteLine("Producto guardado");
    }
}
int count = 1;
foreach (var item in products)
{
    Console.WriteLine($"Producto {count}: ID: {item.Key} ----- Nombre: {item.Value}");
    count ++;
}