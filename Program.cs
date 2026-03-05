// Cree un diccionario con 5 estudiantes y recórralo usando foreach mostrando item.Key y item.Value.

Dictionary<int, string> students  = new Dictionary<int, string> { { 1, "Louis" }, { 2, "Pedro" }, {3, "Sebas"}, {4, "Santiago" }, {5, "Raul" } };
foreach (var student in students)
{
    Console.WriteLine($"{student.Key}: {student.Value}");
}