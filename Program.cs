// Cree un diccionario de tipo string, double donde almacene el nombre de un estudiante y su nota. Muestre la nota de uno en específico.
Dictionary<string, double> studentsGrades = new Dictionary<string, double> { {"Jose", 78 }, {"Tom", 96.5 }, {"Emily", 100 } };

Console.WriteLine($"La nota de Tom es: {studentsGrades["Tom"]}");