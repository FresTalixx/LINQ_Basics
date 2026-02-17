using LINQ;

var persons = new List<Person>();

// Навички
// C#
// C++
// HTML
// Python
// SQL

//add 10 people with skills

persons.Add(new Person
{
    Id = 1,
    FirstName = "Somebody",
    LastName = "Doe1",
    Age = 24,
    Skills = new List<Skill>
    {
        new Skill { Id = 1, Name = "C#", Level = 40 },
        new Skill { Id = 2, Name = "SQL", Level = 80 }
    }
});

persons.Add(new Person
{
    Id = 2,
    FirstName = "Somebody",
    LastName = "Doe2",
    Age = 25,
    Skills = new List<Skill>
    {
        new Skill { Id = 3, Name = "C++", Level = 40 },
        new Skill { Id = 4, Name = "HTML", Level = 35 }
    }
});

persons.Add(new Person
{
    Id = 3,
    FirstName = "Somebody",
    LastName = "Doe3",
    Age = 21,
    Skills = new List<Skill>
    {
        new Skill { Id = 5, Name = "Python", Level = 50 },
        new Skill { Id = 2, Name = "SQL", Level = 90 }
    }
});

persons.Add(new Person
{
    Id = 4,
    FirstName = "Somebody",
    LastName = "Doe4",
    Age = 28,
    Skills = new List<Skill>
    {
        new Skill { Id = 1, Name = "C#", Level = 60 },
        new Skill { Id = 4, Name = "HTML", Level = 45 }
    }
});

persons.Add(new Person
{
    Id = 5,
    FirstName = "Somebody",
    LastName = "Doe5",
    Age = 22,
    Skills = new List<Skill>
    {
        new Skill { Id = 3, Name = "C++", Level = 70 },
        new Skill { Id = 5, Name = "Python", Level = 80 }
    }
});

persons.Add(new Person
{
    Id = 6,
    FirstName = "Somebody",
    LastName = "Doe6",
    Age = 27,
    Skills = new List<Skill>
    {
        new Skill { Id = 2, Name = "SQL", Level = 60 },
        new Skill { Id = 4, Name = "HTML", Level = 50 }
    }
});

persons.Add(new Person
{
    Id = 7,
    FirstName = "Somebody",
    LastName = "Doe7",
    Age = 29,
    Skills = new List<Skill>
    {
        new Skill { Id = 1, Name = "C#", Level = 80 },
        new Skill { Id = 5, Name = "Python", Level = 70 }
    }
});

persons.Add(new Person
{
    Id = 8,
    FirstName = "Somebody",
    LastName = "Doe8",
    Age = 21,
    Skills = new List<Skill>
    {
        new Skill { Id = 3, Name = "C++", Level = 60 },
        new Skill { Id = 2, Name = "SQL", Level = 75 },
        new Skill { Id = 5, Name = "Python", Level = 65 }
    }
});

persons.Add(new Person
{
    Id = 9,
    FirstName = "Somebody",
    LastName = "Doe9",
    Age = 26,
    Skills = new List<Skill>
    {
        new Skill { Id = 4, Name = "HTML", Level = 55 },
        new Skill { Id = 5, Name = "Python", Level = 65 }
    }
});

persons.Add(new Person
{
    Id = 10,
    FirstName = "Somebody",
    LastName = "Doe10",
    Age = 33,
    Skills = new List<Skill>
    {
        new Skill { Id = 1, Name = "C#", Level = 90 },
        new Skill { Id = 3, Name = "C++", Level = 85 },
        new Skill { Id = 5, Name = "Python", Level = 65 }
    }
});

Console.WriteLine("\nTask1");
//1. Виведіть імена та прізвища всіх людей, старших за 25 років.
var personsFiltered = persons
    .Where(x => x.Age > 25)
    .Select(x => {
        Console.WriteLine(x.FirstName + " " + x.LastName);
        return x;
    })
    .ToList();


Console.WriteLine("\nTask2");
//2. Для кожної людини виведіть: Прізвище Ім’я — кількість навичок — найвищий рівень серед усіх навичок
var personsFiltered2 = persons
    .Select(x => {
        Console.Write(x.FirstName + " " + x.LastName + " --- ");
        Console.Write("Amount of skills: " + x.Skills.Count() + " --- ");
        Console.WriteLine("Highest skill level: " + x.Skills.Max(x => x.Level));
        return x;
    })
    .ToList();


Console.WriteLine("\nTask3");
//3.Виведіть список людей які володіють навичкою C# та мають рівень володіння не менше 50
var personsFiltered3 = persons
    .Where(x => x.Skills.Contains(x.Skills.FirstOrDefault(x => x.Name == "C#" && x.Level >= 50)))
    .Select(x => {
        Console.WriteLine(x);
        return x;
    })
    .ToList();


// 4. Виведіть список людей які не володіють навичкою SQL
Console.WriteLine("\nTask4");
var personsFiltered4 = persons
    .Where(x => !x.Skills.Contains(x.Skills.FirstOrDefault(x => x.Name == "SQL")))
    .Select(x => {
        Console.WriteLine(x);
        return x;
    })
    .ToList();


//5.Виведіть список навичок та для кожної навички: скільки людей нею володіють
Console.WriteLine("\nTask5");
var personsFiltered5 = persons
    .SelectMany(p => p.Skills)
    .GroupBy(s => s.Name)
    .Select(g => new
    {
        Skill = g.Key,
        Count = g.Count()
    });

foreach (var item in personsFiltered5)
{
    Console.WriteLine($"{item.Skill}: {item.Count}");
}


//6. Порахуй, скільки людей молодше 30 років.
Console.WriteLine("\nTask6");
var personsFiltered6 = persons
    .Count(x => x.Age < 30);

Console.WriteLine("People younger than 30: " + personsFiltered6);


//7. Виведи всіх людей, у яких кількість навичок більше 2.
Console.WriteLine("\nTask7");
var personsFiltered7 = persons
    .Where(x => x.Skills.Count > 2);

foreach (var item in personsFiltered7)
{
    Console.WriteLine(item);
}


//8. Порахуй середній рівень навички "C#" серед тих, у кого вона є (якщо нікого — 0)
Console.WriteLine("\nTask8");
var personsFiltered8 = persons
    .SelectMany(x => x.Skills)
    .GroupBy(x => x.Name)
    .Select(g => new
    {
        Skill = g.Key,
        Average = g.Average(x => x.Level)
    })
    .Where(x => x.Skill == "C#");

if (personsFiltered8.Any())
{
    foreach (var item in personsFiltered8)
    {
        Console.WriteLine("Average value: " + item.Average);
    }
}
else
{
    Console.WriteLine("Average value: 0");
}


//* 9. Виведи повне ім’я (Ім’я Прізвище) та рік народження всіх людей (у строку), у яких є навичка "C#"
Console.WriteLine("\nTask9");
var personsFiltered9 = persons
    .Where(x => x.Skills.Contains(x.Skills.FirstOrDefault(x => x.Name == "C#")))
    .Select(x =>
    {
        Console.WriteLine($"{x.FirstName} {x.LastName}\tYear of birth: {DateTime.Now.Year - x.Age}");
        return x;
    })
    .ToList();


//10. Знайди людину з найбільшою кількістю навичок (якщо кілька — виведи всіх)
Console.WriteLine("\nTask10");
var maxSkills = persons.Max(x => x.Skills.Count());
var personsFiltered10 = persons
    .Select(x => new
    {
        Person = x.FirstName + " " + x.LastName,
        Count = x.Skills.Count()
    })
    .Where(x => x.Count == maxSkills);


foreach (var item in personsFiltered10)
{
    Console.WriteLine($"{item.Person}: {item.Count}");
}


//Знайдіть усі унікальні назви навичок (Skill.Name) по всій базі та для кожної
//вкажіть: скільки людей нею володіють, максимальний рівень володіння цією навичкою
Console.WriteLine("\nTask11");
var personsFiltered11 = persons
    .SelectMany(x => x.Skills)
    .GroupBy(x => x.Name)
    .Select(g => new
    {
        Skill = g.Key,
        AmountOfPeople = g.Count(),
        MaxLevel = g.Max(x => x.Level)
    });


foreach (var item in personsFiltered11)
{
    Console.WriteLine($"{item.Skill}: Amount of people: {item.AmountOfPeople} " +
        $"Max Level: {item.MaxLevel}");
}


