// Cree un diccionario de estudiantes. Agregue 3 registros y luego elimine uno usando Remove.
Dictionary<int, string> students = new Dictionary<int, string>();
int id;
string name;

for  (int i = 0; i < 3; i++)
{
    Console.WriteLine("Ingrese carné: ");
    id = int.Parse(Console.ReadLine());
    if (students.ContainsKey(id))
    {
        Console.WriteLine("Carné ya existe...");
        i--;
    } else
    {
        Console.WriteLine("Ingrese nombre del estudiante: ");
        name = Console.ReadLine();
        students.Add(id, name);
    }
}
Console.WriteLine("Ingrese carné del estudiante para removerlo");
id = int.Parse(Console.ReadLine());
students.Remove(id);
foreach (var item in students)
{
    
}