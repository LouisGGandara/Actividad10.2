// Desarrolle un programa con menú que permita agregar y mostrar estudiantes usando un Dictionary.

Dictionary<int, string> students = new Dictionary<int, string>();
int option;

do
{
    Console.WriteLine("Menu");
    Console.WriteLine("1. Agregar estudiante");
    Console.WriteLine("2. Ver estudiantes");
    Console.WriteLine("0. Salir");
    option = int.Parse(Console.ReadLine());
    int id;
    string name;

    switch (option)
    {
        case 1:
            Console.WriteLine("Ingrese el nuevo ID del estudiante a agregar: ");
            id = int.Parse(Console.ReadLine());
            if (students.ContainsKey(id))
            {
                Console.WriteLine("ID ya existe. Intente de nuevo: ");
                break;
            } else
            {
                Console.WriteLine("Ingrese el nombre del estudiante: ");
                name = Console.ReadLine();
                students.Add(id, name);
                Console.WriteLine("Estudiante guardado");
                Console.ReadKey();
            }
                break;
        case 2:
            if (students.Count == 0)
            {
                Console.WriteLine("No hay estudiantes");
            } else
            {
                foreach (var item in students)
                {
                    Console.WriteLine($"ID: {item.Key}, Nombre: {item.Value}");
                }
            }
                break;
        case 0:
            break;
        default:
            Console.WriteLine("Opción inválida.");
            Console.ReadKey(false);
            break;
    }


} while (option != 0);