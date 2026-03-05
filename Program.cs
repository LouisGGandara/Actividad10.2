// Cree un diccionario de empleados. Modifique el nombre de uno usando la sintaxis diccionario[id] = nuevoNombre.
Dictionary<int, string> employees = new Dictionary<int, string> { {1, "Jose" }, { 2, "Terry"}, {3, "Logan"} };
int id;
string name;
Console.WriteLine("Ingrese el ID del empleado a modificar: ");
id = int.Parse(Console.ReadLine());
if (employees.ContainsKey(id))
{
    Console.WriteLine("Ingrese el nuevo nombre: ");
    name = Console.ReadLine();
    employees[id] = name;
}