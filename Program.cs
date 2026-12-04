//Probe.Run();
Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.AddHero(yaroslav);
guild.AddHero(anastasia);
guild.AddHero(artem);
guild.AddHero(alexander);
guild.AddHero(sergey);
List<Hero> members = guild.GetMembers();
Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.MemberCount}");
if (members.Count > 0) {
    Console.WriteLine($"Первый: {members[0].Name}");
    Console.WriteLine($"Последний: {members[members.Count - 1].Name}");
}
Console.WriteLine();
foreach (Hero hero in members) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

Hero? found = guild.FindHeroByName(" аРтЁм ");
if (found != null) {
        Console.WriteLine($"Найден по запросу « аРтЁм »: {found.Name}");
    } else {
        Console.WriteLine("По запросу « аРтЁм » никого нет.");
}

Console.WriteLine($"Повтор Александра принят: {guild.AddHero(alexander)}");
Console.WriteLine($"Удалён отсутствующий: {guild.RemoveHero("Борис")}");
Console.WriteLine($"Участников после проверок: {guild.MemberCount}");
Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {guild.CountHealthy(120)}");

Hero? strongest = guild.FindStrongest();
if (strongest != null) {
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}




































// Console.WriteLine("=== Музыкальная коллекция ===");
// Console.WriteLine();

// Track album1 = new Track("Billie Eilish", "Hit Me Hard and Soft", 2024, 10);
// Track album2 = new Track("Twenty One Pilots", "Blurryface", 2015, 14);
// Track album3 = new Track("The Weeknd", "Hurry Up Tomorrow", 2025, 16);

// List<Track> playlist = new List<Track>();
// playlist.Add(album1);
// playlist.Add(album2);
// playlist.Add(album3);

// Console.WriteLine($"В списке альбомов: {playlist.Count}");
// if (playlist.Count > 0) {
//     Console.WriteLine($"Первый: {playlist[0].Album} ({playlist[0].Artist})");
//     Console.WriteLine($"Последний: {playlist[playlist.Count - 1].Album} ({playlist[playlist.Count - 1].Artist})");
// }

// Console.WriteLine();
// foreach (Track track in playlist) {
//     Console.WriteLine($"{track.Artist} - {track.Album} ({track.Year}), треков: {track.TracksCount}");
// }

// Console.WriteLine();
// Track album4 = new Track("The Weeknd", "After Hours", 2020, 14);
// playlist.Add(album4);
// Console.WriteLine($"После добавления: {playlist.Count}");

// int x = 0;
// foreach (Track track in playlist) {
//     if (track.Year >= 2020) {
//         x++;
//     }
// }
// Console.WriteLine($"Альбомов 2020 года и новее: {x}");

// Console.WriteLine();
// Console.WriteLine($"До изменения: {playlist[0].TracksCount}");
// playlist[0].AddTracks(2);
// Console.WriteLine($"После AddTracks(2): {playlist[0].TracksCount}");

