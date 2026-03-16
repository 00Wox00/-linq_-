Console.WriteLine("Введите название файла");
string filePath = Console.ReadLine();
if (!File.Exists(filePath))
{
    Console.WriteLine("ОШИБКА: Файл people.txt не найден!");
    return;
}
string[] lines = File.ReadAllLines(filePath);
if (lines.Length == 0)
{
    Console.WriteLine("Файл пустой!");
    return;
}
var people = new List<string[]>();
foreach (string line in lines)
{
    string[] data = line.Split(' ');

    if (data.Length >= 5)
    {
        if (int.TryParse(data[3], out int age) && int.TryParse(data[4], out int weight))
        {
            people.Add(data);
        }
        else
        {
            Console.WriteLine($"Пропущена строка с некорректными числами: {line}");
        }
    }
    else
    {
        Console.WriteLine($"Пропущена строка с недостаточными данными: {line}");
    }
}
if (people.Count == 0)
{
    Console.WriteLine("Нет корректных данных для обработки!");
    return;
}
var youngPeople = from person in people
                  where int.Parse(person[3]) < 40
                  select person;
int youngCount = youngPeople.Count();
int totalCount = people.Count;
Console.WriteLine($"Всего записей в файле: {totalCount}");
Console.WriteLine($"Люди младше 40 лет: {youngCount}");
if (youngCount > 0)
{
    Console.WriteLine("\nСписок:");
    int i = 1;
    foreach (var person in youngPeople)
    {
        Console.WriteLine($"{i++}. {person[0]} {person[1]} {person[2]}, возраст: {person[3]}, вес: {person[4]}");
    }
}
else
{
    Console.WriteLine("Людей младше 40 лет не найдено.");
}
Console.WriteLine("\n");