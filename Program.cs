//  Cree un diccionario de notas y calcule el promedio general recorriéndolo con foreach.
double average = 0;
Dictionary<string, double> grades = new Dictionary<string, double> { {"Chris", 89.4 }, {"Gabriel", 92.7 }, {"Tom", 99 } };

foreach (var grade in grades)
{
    average += grade.Value;
}
average /= grades.Count;
Console.WriteLine(average);