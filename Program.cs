// Hero yaroslav = new Hero("Ярослав", 100);
// Hero anastasia = new Hero("Анастасия", 90);
// Hero artem = new Hero("Артём", 120);
// yaroslav.Health = 75;

// Console.WriteLine(">>> Герой 1 <<<");
// Console.WriteLine($"Имя: {yaroslav.Name}");
// Console.WriteLine($"Здоровье: {yaroslav.Health}");
// Console.WriteLine($"Уровень: {yaroslav.Level}");
// Console.WriteLine($"Опыт: {yaroslav.Experience}");

// Console.WriteLine();

// Console.WriteLine(">>> Герой 2 <<<");
// Console.WriteLine($"Имя: {anastasia.Name}");
// Console.WriteLine($"Здоровье: {anastasia.Health}");
// Console.WriteLine($"Уровень: {anastasia.Level}");
// Console.WriteLine($"Опыт: {anastasia.Experience}");

// Console.WriteLine();

// Console.WriteLine(">>> Герой 3 <<<");
// Console.WriteLine($"Имя: {artem.Name}");
// Console.WriteLine($"Здоровье: {artem.Health}");
// Console.WriteLine($"Уровень: {artem.Level}");
// Console.WriteLine($"Опыт: {artem.Experience}");


Console.WriteLine("=== Музыкальная коллекция ===");
Console.WriteLine();

Track album1 = new Track("Billie Eilish", "Hit Me Hard and Soft", 2024, 10);
Track album2 = new Track("Twenty One Pilots", "Blurryface", 2015, 14);
Track album3 = new Track("The Weeknd", "Hurry Up Tomorrow", 2025, 16);

Console.WriteLine($"{album1.Artist} — {album1.Album} ({album1.Year}), треков: {album1.TracksCount}");
Console.WriteLine();
Console.WriteLine($"{album2.Artist} — {album2.Album} ({album2.Year}), треков: {album2.TracksCount}");
Console.WriteLine();
Console.WriteLine($"{album3.Artist} — {album3.Album} ({album3.Year}), треков: {album3.TracksCount}");