// Cree un sistema básico de inventario con menú que permita agregar, eliminar y mostrar productos.

Dictionary<int, string> products = new Dictionary<int, string>();
int option;
int code;
string name;

do
{
    Console.WriteLine("Menu");
    Console.WriteLine("1. Agregar producto");
    Console.WriteLine("2. Eliminar producto");
    Console.WriteLine("3. Ver productos");
    Console.WriteLine("0. Salir");
    option = int.Parse(Console.ReadLine());
    

    switch (option)
    {
        case 1:
            Console.WriteLine("Ingrese el nuevo código del producto a agregar: ");
            code = int.Parse(Console.ReadLine());
            if (products.ContainsKey(code))
            {
                Console.WriteLine("Código ya existe. Intente de nuevo: ");
                break;
            } else
            {
                Console.WriteLine("Ingrese el nombre del producto: ");
                name = Console.ReadLine();
                products.Add(code, name);
                Console.WriteLine("Producto guardado");
                Console.ReadKey();
            }
                break;
        case 2:
            Console.WriteLine("Ingrese el código del producto a eliminar: ");
            code = int.Parse(Console.ReadLine());
            if (products.ContainsKey(code))
            {
                products.Remove(code);
                Console.WriteLine("Producto eliminado");
                Console.ReadKey(false);
            } else
            {
                Console.WriteLine("Código no existe. Intente de nuevo.");
                Console.ReadKey();
            }
                break;
        case 3:
            if (products.Count == 0)
            {
                Console.WriteLine("No hay productos");
            } else
            {
                foreach (var item in products)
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