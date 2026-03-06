// Cree un diccionario donde la clave sea el carné (int) y el valor sea una tupla con Nombre, Edad y Carrera. Permita agregar 3 estudiantes y luego muestre toda la información usando foreach.

Dictionary<int, (string name, int age, string major)> students = new Dictionary<int, (string name, int age, string major)>();
int id;
string name;
int age;
string major;

for  (int i = 0; i < 3; i++)
{
    Console.WriteLine($"Ingrese carné de estudiante {i+1}: ");
    id = int.Parse( Console.ReadLine() );
    if (students.ContainsKey(id))
    {
        Console.WriteLine("Carné ya existe. Intente de nuevo...");
        i--;
    } else
    {
        Console.WriteLine("Ingrese nombre del estudiante: ");
        name = Console.ReadLine();
        Console.WriteLine("Ingrese edad del estudiante: ");
        age = int.Parse( Console.ReadLine() );
        Console.WriteLine("Ingrese carrera: ");
        major = Console.ReadLine();
        students.Add(id, (name, age, major));
    }
}
foreach (var item in students)
{
    Console.WriteLine($"Carné: {item.Key}, Nombre: {item.Value.}, Carrera: {item.Value.major}");
}