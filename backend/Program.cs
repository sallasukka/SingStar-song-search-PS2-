using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using SingStar_PS2_songs_search.Services;


class Program
{
    static async Task Main()
    {
        var games = new Dictionary<string, string>
{
    { "SingStar Party", "SingStar_Party" },
    { "SingStar '80s", "SingStar_'80s" },
    { "SingStar Legends", "SingStar_Legends" },
    { "SingStar Pop Hits", "SingStar_Pop_Hits" },
    { "SingStar Rock Ballads", "SingStar_Rock_Ballads" },
    { "SingStar Rocks!", "SingStar_Rocks!" },
    { "SingStar Anthems", "SingStar_Anthems" }

};
        //var songs = await WikipediaScraper.ScrapeSingleGameAsync(url, "SingStar Legends");

        var allSongs = new List<Song>();

        foreach (var kv in games)
        {
            string gameName = kv.Key;
            string gameId = kv.Value;

            Console.WriteLine($"Scraping: {gameName}");

            var songs = await WikipediaScraper.ScrapeSingleGameAsync(gameId, gameName);
            allSongs.AddRange(songs);
        }

        Console.WriteLine();
        Console.WriteLine($"Total songs: {allSongs.Count}");
        Console.WriteLine("-------------");

        // tulostetaan kaikki biisit
        foreach (var song in allSongs)
        {
            Console.WriteLine($"{song.game}: {song.artist} - {song.title}");
        }

        // Lisää manuaaliset biisit
        allSongs.AddRange(ManualSongs.Get());

        Console.WriteLine($"Total songs: {allSongs.Count}");

        //make json of all songs
        string json = JsonSerializer.Serialize(allSongs, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText("songs.json", json);
        Console.WriteLine("songs.json created!");
    }
}