// Hero yaroslav = new Hero("Ярослав", 100);
// Hero anastasia = new Hero("Анастасия", 90);
// Hero artem = new Hero("Артём", 120);

// Console.WriteLine($"До вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");

// yaroslav.TakeDamage(25);
// anastasia.TakeDamage(30);

// Console.WriteLine($"После вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");

// yaroslav.TakeDamage(-20);
// Console.WriteLine($"После неверного урона: {yaroslav.Health}");

// artem.TakeDamage(200);
// Console.WriteLine($"После сильного урона, Артём: {artem.Health}");

// yaroslav.Heal(10);
// yaroslav.GainExperience(40);
// yaroslav.GainExperience(25);

// Console.WriteLine($"После лечения, Ярослав: {yaroslav.Health}");
// Console.WriteLine($"Опыт Ярослава: {yaroslav.Experience}");

// bool yaroslavAlive = yaroslav.IsAlive();
// Console.WriteLine($"Ярослав жив: {yaroslavAlive}");
// Console.WriteLine($"Артём жив: {artem.IsAlive()}");

// if (yaroslavAlive) {
//     Console.WriteLine("Ярослав может продолжать приключение.");
// } else {
//     Console.WriteLine("Ярослав больше не может сражаться.");
// }

// string info = yaroslav.GetInfo();
// Console.WriteLine("Строка получена. Сейчас выведем её:");
// Console.WriteLine(info);

// Console.WriteLine();
// Console.WriteLine(anastasia.GetInfo());
// Console.WriteLine();
// Console.WriteLine(artem.GetInfo());
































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
Console.WriteLine();

Console.WriteLine($"До изменения: у альбома {album1.Album} треков {album1.TracksCount}");
album1.AddTracks(2);
Console.WriteLine();
Console.WriteLine($"После добавления 2 треков: {album1.TracksCount}");
Console.WriteLine();
album1.AddTracks(-5);
Console.WriteLine($"После неверного вызова -5: {album1.TracksCount}");