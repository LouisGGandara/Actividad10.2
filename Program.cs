//Cree un diccionario que almacene ID (int) y nombre (string) de 3 estudiantes. Luego muestre el nombre de uno específico usando su ID.
using System.Timers;

Dictionary<int, string> students = new Dictionary<int, string>();
int id;
string name;
for  (int i = 0; i < 3; i++)
{
    Console.WriteLine("Ingrese ID del estudiante: ");
    id = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese nombre del estudiante: ");
    name = Console.ReadLine();
    if (students.ContainsKey(id))
    {
        Console.WriteLine("ID ya existe...");
        i--;
    } else
    {
        students.Add(id, name);
    }
}

Console.WriteLine("Ingrese un ID para ver el nombre del estudiante: ");
id = int.Parse(Console.ReadLine());
if (students.ContainsKey(id))
{
    Console.WriteLine($"El estudiante es: {students[id]}");
} else
{
    Console.WriteLine("Estudiante no existe!");
}
