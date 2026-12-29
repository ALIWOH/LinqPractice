using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using static Db;
Console.OutputEncoding = Encoding.UTF8;                  // кириллица в консоли
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; // дробные числа через точку: 21.2

// Console.WriteLine("=== Задача 1 ===");

// var result = Students
// .Where(s => s.City == "Душанбе")
// .Select(s => s.Name);

// foreach(var s in result)
// {
//     Console.WriteLine(s);
// }




// Console.WriteLine("=== Задача 2 ===");




// var result = Students
// .Where(s => s.Age > 22);


// foreach(var s in result)
// {
//     Console.WriteLine($"{s.Name} — {s.Age} лет");
// }



// Console.WriteLine("=== Задача 3 ===");



// var result = Courses
// .Where(c => c.Price > 1000)
// .Select(c => c.Title);

// foreach(var c in result)
// {
//     Console.WriteLine(c);
// }





// Console.WriteLine("=== Задача 4 ===");


// var result = Students
// .Where(s => s.Phone == null)
// .Select(s => s.Name);

// foreach(var s in result)
// {
//     Console.WriteLine(s);
// }




// Console.WriteLine("=== Задача 5 ===");

// var result = Groups
// .Where(g => g.IsOnline == true);

// foreach(var g in result)
// {
//     Console.WriteLine($"{g.Name} --- {g.StartDate}");
// }




// Console.WriteLine("=== Задача 6 ===");



// var result = Teachers
// .Select((t, i) => $"{i + 1}. {t.Name}");

// foreach (var t in result)
// {
//     Console.WriteLine(t);
// }




// Console.WriteLine("=== Задача 7 ===");

// var result = Students
// .Where(s => s.Name.StartsWith("С"));

// foreach (var s in result)
// {
//     Console.WriteLine(s.Name);
// }



// Console.WriteLine("=== Задача 8 ===");

// var result = Courses
// .Select(c => new
// {
//     Title = c.Title,
//     PerHour = (double)c.Pri  ce / c.Hours
// });

// foreach (var c in result)
// {
//     Console.WriteLine($"{c.Title}: {c.PerHour} сомони/час");
// }Console.WriteLine("=== Задача 8 ===");

// var result = Courses
// .Select(c => new
// {
//     Title = c.Title,
//     PerHour = (double)c.Price / c.Hours
// });

// foreach (var c in result)
// {
//     Console.WriteLine($"{c.Title}: {c.PerHour} сомони/час");
// }



// Console.WriteLine("=== Задача 9 ===");

// var result = Students
//     .OrderBy(s => s.Age)
//     .Take(5);

// foreach (var s in result)
// {
//     Console.WriteLine($"{s.Name} — {s.Age}");
// }





// Console.WriteLine("=== Задача 10 ===");

// var result = Courses
// .OrderByDescending(c => c.Price);

// foreach (var c in result)
// {
//     Console.WriteLine($"{c.Title} — {c.Price}");
// }





// Console.WriteLine("=== Задача 11 ===");

// var result = Students
// .Where(s => s.Age >= 22)
// .OrderBy(s => s.City)
// .ThenBy(s => s.Name);

// foreach (var s in result)
// {
//     Console.WriteLine($"{s.City} — {s.Name} — {s.Age}");
// }




// Console.WriteLine("=== Задача 12 ===");

// int page = 3;
// int size = 5;

// var result = Students
// .OrderBy(s => s.Id)
// .Skip((page - 1) * size)
// .Take(size);

// foreach (var s in result)
// {
//     Console.WriteLine($"{s.Id}. {s.Name}");
// }



// Console.WriteLine("=== Задача 13 ===");

// var result = Grades
// .Where(g => g.StudentId == 3)
// .OrderByDescending(g => g.Score);


// foreach (var g in result)
// {
//     Console.WriteLine($"{g.Topic}: {g.Score}");
// }



// Console.WriteLine("=== Задача 14 ===");

// var result = Teachers
// .OrderByDescending(t => t.Experience)
// .Select(t => $"{t.Name} ({t.Experience})");

// Console.WriteLine(string.Join(", ", result));




// Console.WriteLine("=== Задача 15 ===");

// var result = Students
// .First(s => s.City == "Бохтар");

// Console.WriteLine($"{result.Name}, {result.Age}");





// Console.WriteLine("=== Задача 16 ===");

// var result = Students
// .FirstOrDefault(s => s.Age > 40);

// Console.WriteLine(result?.Name ?? "Не найден");




// Console.WriteLine("=== Задача 17 ===");

// var result = Courses
// .Single(c => c.Id == 4);

// Console.WriteLine(result.Title);

// var student = Students
// .Single(s => s.City == "Истаравшан");

// Console.WriteLine(student.Name);






// Console.WriteLine("=== Задача 18 ===");

// try
// {
//     var result = Students
//     .Single(s => s.City == "Куляб");

//     Console.WriteLine(result.Name);
// }
// catch (InvalidOperationException ex)
// {
//     Console.WriteLine(ex.Message);
// }

// try
// {
//     var result = Students
//     .Single(s => s.City == "Пaнджикент");

//     Console.WriteLine(result.Name);
// }
// catch (InvalidOperationException ex)
// {
//     Console.WriteLine(ex.Message);
// }






// Console.WriteLine("=== Задача 19 ===");

// var result = Groups
// .OrderBy(g => g.StartDate)
// .Last();

// Console.WriteLine($"{result.Name} — {result.StartDate}");

// var student = Students
// .ElementAt(4);

// Console.WriteLine(student.Name);




// Console.WriteLine("=== Задача 20 ===");

// var result = Students
// .Any(s => s.Age < 17);

// Console.WriteLine(result);

// var student = Students
// .Any(s => s.City == "Истаравшан" && s.Phone == null);

// Console.WriteLine(student);





// Console.WriteLine("=== Задача 21 ===");

// var result = Courses
// .All(c => c.Price >= 900);

// Console.WriteLine(result);

// var course = Courses
// .All(c => c.Hours >= 40);

// Console.WriteLine(course);




// Console.WriteLine("=== Задача 22 ===");

// var result = Students
// .Select(s => s.City);

// Console.WriteLine(result.Contains("Куляб"));
// Console.WriteLine(result.Contains("Пaнджикент"));





// Console.WriteLine("=== Задача 23 ===");

// foreach (var g in Groups)
// {
//     var result = Students
//     .Any(s => s.GroupId == g.Id);

//     Console.WriteLine($"{g.Name}: {(result ? "есть студенты" : "пусто")}");
// }






// Console.WriteLine("=== Задача 24 ===");

// var result = Students
//     .Count(s => s.City == "Душанбе");

// Console.WriteLine(result);

// var count = Students
//     .Count(s => s.Age < 18);

// Console.WriteLine(count);






// Console.WriteLine("=== Задача 25 ===");

// var result = Courses
// .Sum(c => c.Price);

// Console.WriteLine(result);

// var hours = Courses
// .Sum(c => c.Hours);

// Console.WriteLine(hours);






public record Teacher(int Id, string Name, int Experience, string City);
public record Course(int Id, string Title, int Price, int Hours, int TeacherId);
public record StudyGroup(int Id, string Name, int CourseId, DateOnly StartDate, bool IsOnline);
public record Student(int Id, string Name, int Age, string City, string? Phone, int GroupId);
public record Grade(int Id, int StudentId, string Topic, int Score, DateOnly Date);


public static class Db
{
    public static List<Teacher> Teachers = new()
    {
        new(1, "Фаридун Каримов", 8,  "Душанбе"),
        new(2, "Нигора Саидова",  5,  "Худжанд"),
        new(3, "Рустам Назаров",  12, "Душанбе"),
        new(4, "Малика Юсупова",  3,  "Бохтар"),
    };

    public static List<Course> Courses = new()
    {
        new(1, "C# Основы",             1200, 64, 1),
        new(2, "ASP.NET Core",          1800, 80, 1),
        new(3, "SQL и PostgreSQL",      1000, 48, 3),
        new(4, "Frontend",              1100, 60, 2),
        new(5, "Python для начинающих", 900,  40, 4),
        new(6, "Docker и DevOps",       1500, 32, 3),
    };

    public static List<StudyGroup> Groups = new()
    {
        new(1, "CS-101",  1, new DateOnly(2026, 2, 1),  false),
        new(2, "CS-102",  1, new DateOnly(2026, 3, 15), true),
        new(3, "NET-201", 2, new DateOnly(2026, 4, 1),  false),
        new(4, "SQL-301", 3, new DateOnly(2026, 2, 10), false),
        new(5, "FE-401",  4, new DateOnly(2026, 3, 1),  true),
        new(6, "PY-501",  5, new DateOnly(2026, 5, 1),  true),
        new(7, "OPS-601", 6, new DateOnly(2026, 6, 1),  false),
        new(8, "FE-402",  4, new DateOnly(2026, 6, 15), false),
    };

    public static List<Student> Students = new()
    {
        new(1, "Али Рахимов", 19, "Душанбе", "+992901111111", 1),
        new(2, "Мадина Шарипова", 17, "Худжанд", null, 1),
        new(3, "Фарход Олимов", 22, "Душанбе", "+992902222222", 1),
        new(4, "Сара Назарова", 20, "Бохтар", "+992903333333", 2),
        new(5, "Карим Давлатов", 25, "Душанбе", null, 2),
        new(6, "Зарина Каримова", 18, "Куляб", "+992904444444", 3),
        new(7, "Бахтиёр Саидов", 23, "Душанбе", "+992905555555", 3),
        new(8, "Нилуфар Юсупова", 21, "Худжанд", "+992906666666", 3),
        new(9, "Шахзод Махмудов", 16, "Душанбе", null, 4),
        new(10, "Дилноза Холова", 24, "Бохтар", "+992907777777", 4),
        new(11, "Умед Шарипов", 27, "Душанбе", "+992908888888", 4),
        new(12, "Парвина Рустамова", 19, "Худжанд", null, 5),
        new(13, "Сухроб Ахмедов", 20, "Куляб", "+992909999999", 5),
        new(14, "Мехрона Азизова", 18, "Душанбе", "+992910000001", 5),
        new(15, "Джамшед Хакимов", 30, "Истаравшан", "+992910000002", 6),
        new(16, "Гулноза Мирзоева", 17, "Душанбе", null, 6),
        new(17, "Фирдавс Назаров", 22, "Бохтар", "+992910000003", 6),
        new(18, "Ситора Каримова", 21, "Душанбе", "+992910000004", 8),
        new(19, "Исмоил Расулов", 26, "Худжанд", null, 8),
        new(20, "Тахмина Шодиева", 19, "Душанбе", "+992910000005", 2),
    };

    public static List<Grade> Grades = new()
    {
        new(1, 1, "Тест 1", 85, new DateOnly(2026, 2, 20)),
        new(2, 1, "Тест 2", 90, new DateOnly(2026, 3, 10)),
        new(3, 1, "Проект", 78, new DateOnly(2026, 4, 5)),
        new(4, 2, "Тест 1", 72, new DateOnly(2026, 2, 20)),
        new(5, 2, "Тест 2", 65, new DateOnly(2026, 3, 10)),
        new(6, 3, "Тест 1", 55, new DateOnly(2026, 2, 20)),
        new(7, 3, "Тест 2", 70, new DateOnly(2026, 3, 10)),
        new(8, 3, "Проект", 88, new DateOnly(2026, 4, 5)),
        new(9, 4, "Тест 1", 92, new DateOnly(2026, 4, 1)),
        new(10, 4, "Проект", 95, new DateOnly(2026, 5, 10)),
        new(11, 5, "Тест 1", 48, new DateOnly(2026, 4, 1)),
        new(12, 5, "Тест 2", 58, new DateOnly(2026, 4, 20)),
        new(13, 6, "Тест 1", 81, new DateOnly(2026, 4, 25)),
        new(14, 6, "Тест 2", 77, new DateOnly(2026, 5, 15)),
        new(15, 6, "Проект", 84, new DateOnly(2026, 6, 1)),
        new(16, 7, "Тест 1", 100, new DateOnly(2026, 4, 25)),
        new(17, 7, "Тест 2", 94, new DateOnly(2026, 5, 15)),
        new(18, 8, "Тест 1", 67, new DateOnly(2026, 4, 25)),
        new(19, 8, "Проект", 73, new DateOnly(2026, 6, 1)),
        new(20, 9, "Тест 1", 59, new DateOnly(2026, 3, 1)),
        new(21, 9, "Тест 2", 62, new DateOnly(2026, 3, 20)),
        new(22, 10, "Тест 1", 88, new DateOnly(2026, 3, 1)),
        new(23, 10, "Тест 2", 91, new DateOnly(2026, 3, 20)),
        new(24, 10, "Проект", 86, new DateOnly(2026, 4, 15)),
        new(25, 11, "Тест 1", 75, new DateOnly(2026, 3, 1)),
        new(26, 12, "Тест 1", 80, new DateOnly(2026, 3, 25)),
        new(27, 12, "Тест 2", 69, new DateOnly(2026, 4, 10)),
        new(28, 13, "Тест 1", 52, new DateOnly(2026, 3, 25)),
        new(29, 13, "Тест 2", 61, new DateOnly(2026, 4, 10)),
        new(30, 14, "Тест 1", 97, new DateOnly(2026, 3, 25)),
        new(31, 14, "Проект", 93, new DateOnly(2026, 5, 1)),
        new(32, 15, "Тест 1", 70, new DateOnly(2026, 5, 20)),
        new(33, 15, "Тест 2", 74, new DateOnly(2026, 6, 5)),
        new(34, 16, "Тест 1", 45, new DateOnly(2026, 5, 20)),
        new(35, 17, "Тест 1", 83, new DateOnly(2026, 5, 20)),
        new(36, 17, "Тест 2", 79, new DateOnly(2026, 6, 5)),
        new(37, 17, "Проект", 90, new DateOnly(2026, 6, 25)),
        new(38, 18, "Тест 1", 66, new DateOnly(2026, 6, 30)),
    };
}
