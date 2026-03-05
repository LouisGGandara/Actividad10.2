// Cree un diccionario de notas. Solicite un nombre por teclado y verifique si existe antes de mostrar la nota.

Dictionary<string, double> grades = new Dictionary<string, double> { {"James", 78 }, {"Lucy", 87 }, {"Grayson", 98.2} };
string name;
Console.WriteLine("Ingrese el nombre del estudiante para ver la nota: ");
name  = Console.ReadLine();
if (grades.ContainsKey(name))
{
    Console.WriteLine($"La nota de {name} es de: {grades[name]}");
} else
{
    Console.WriteLine("No existe!");
}