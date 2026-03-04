// Cree un diccionario de tipo int, string y agregue 5 ciudades con su respectivo código. Luego muestre una ciudad usando su clave.

Dictionary<int, string> cities = new Dictionary<int, string>();
int code;
string name;

for  (int i = 0; i < 5; i++)
{
    Console.WriteLine("Ingrese el codigo de la ciudad: ");
    code = int.Parse(Console.ReadLine());
    if (cities.ContainsKey(code)) {
        Console.WriteLine("Codigo ya existe.");
        i--;
    } else
    {
        Console.WriteLine("Ingrese el nombre de la ciudad: ");
        name = Console.ReadLine();
        cities.Add(code, name);
    }
}

Console.WriteLine("Ingrese la clave para ver el nombre de la ciudad: ");
code  = int.Parse(Console.ReadLine());
if (cities.ContainsKey(code))
{
    Console.WriteLine($"{cities[code]}");
} else
{
    Console.WriteLine("Codigo no existe!");
}