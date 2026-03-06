// Cree un sistema de notas donde el usuario pueda ingresar estudiantes, modificar notas y mostrarlas.

Dictionary<int, (string name, double grade)> grades = new Dictionary<int, (string name, double grade)>();
int option;
int id;
double grade;
string name;

do
{
    Console.WriteLine("Menu");
    Console.WriteLine("1. Agregar estudiante");
    Console.WriteLine("2. Agregar nota");
    Console.WriteLine("3. Ver notas");
    Console.WriteLine("0. Salir");
    option = int.Parse(Console.ReadLine());
    

    switch (option)
    {
        case 1:
            Console.WriteLine("Ingrese el nuevo ID del estudiante a agregar: ");
            id = int.Parse(Console.ReadLine());
            if (grades.ContainsKey(id))
            {
                Console.WriteLine("ID ya existe. Intente de nuevo: ");
                break;
            } else
            {
                Console.WriteLine("Ingrese el nombre del estudiante: ");
                name = Console.ReadLine();
                Console.WriteLine($"Ingrese la nota de {name}");
                grade = double.Parse(Console.ReadLine());
                grades.Add(id, (name, grade));
                Console.WriteLine("Estudiante y nota guardado");
                Console.ReadKey();
            }
                break;
        case 2:
            Console.WriteLine("Ingrese estudiante ID para modificar su nota: ");
            id = int.Parse (Console.ReadLine());
            if (grades.ContainsKey(id))
            {
                Console.WriteLine("Ingrese la nueva nota: ");
                double newGrade = double.Parse(Console.ReadLine());
                var studentData = grades[id];
                studentData.grade = newGrade;
                grades[id] = studentData;
                Console.WriteLine("Modificado");
            } else
            {
                Console.WriteLine("ID no existe- Intente de nuevo.");
            }
                break;
        case 3:
            if (grades.Count == 0)
            {
                Console.WriteLine("No hay notas.");
            } else
            {
                foreach (var item in grades)
                {
                    Console.WriteLine($"ID: {item.Key}, Nombre: {item.Value.name}, Nota: {item.Value.grade}");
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