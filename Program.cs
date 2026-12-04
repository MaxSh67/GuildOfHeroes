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

Console.WriteLine($">>> {guild.Name}: участников {guild.MemberCount} <<<");
Console.WriteLine();

QuestBoard board = new QuestBoard(guild);

board.AddQuest(new Quest(101, "Вернуть поплавок", 100, 30));
board.TryAssign(101, "Сергей");
board.TryComplete(101);

board.AddQuest(new Quest(102, "Проверить нижнюю площадку", 100, 10));
board.AddQuest(new Quest(103, "Снять мерки для насоса больницы", 100, 20));
board.AddQuest(new Quest(104, "Обследовать ответвление", 100, 15));

Console.WriteLine($"Сергей на №102: {board.TryAssign(102, "Сергей")}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Отмена №102: {board.TryCancel(102)}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Завершение №103: {board.TryComplete(103)}");
Console.WriteLine($"Ярослав на №104: {board.TryAssign(104, "Ярослав")}");
Console.WriteLine($"Удалить Сергея: {board.TryRemoveMember("Сергей")}");

Console.WriteLine();
List<Quest> quests = board.GetQuests();
foreach (Quest quest in quests) {
    Console.WriteLine(quest.GetInfo());
}

Console.WriteLine($"Открыто: {board.CountByStatus(QuestStatus.Open)}, назначено: {board.CountByStatus(QuestStatus.Assigned)}, выполнено: {board.CountByStatus(QuestStatus.Completed)}, отменено: {board.CountByStatus(QuestStatus.Cancelled)}");

Quest? yaroslavQuest = board.FindActiveQuest("Ярослав");
if (yaroslavQuest != null) {
    Console.WriteLine($"Ярослав сейчас: №{yaroslavQuest.Id} «{yaroslavQuest.Title}»");
}
Quest? sergeyQuest = board.FindActiveQuest("Сергей");
if (sergeyQuest == null) {
    Console.WriteLine("Сергей сейчас: свободен");
}

Console.WriteLine();
Console.WriteLine(sergey.GetInfo());


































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

