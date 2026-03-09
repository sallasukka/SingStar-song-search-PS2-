using System;
using System.Net.Http;
using System.Threading.Tasks;
using HtmlAgilityPack;
using System.Text.Json;

class Program
{

    static string GetGameNameFromUrl(string url)
    {
        string lastPart = url.Split('/').Last();   // SingStar_Pop to SingStar Pop
        return lastPart.Replace("_", " ");
    }

    static async Task Main()
    {
        //httpclient to get html
        using HttpClient client = new HttpClient();

        //create agent
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");

        //a list of singstar pages from wikipedia
        var urls = new List<string>
{
    "https://en.wikipedia.org/wiki/SingStar_Pop_Hits",
    "https://en.wikipedia.org/wiki/SingStar_Rocks!",
    "https://en.wikipedia.org/wiki/SingStar_'80s",
    "https://en.wikipedia.org/wiki/SingStar_Legends ",
    "https://en.wikipedia.org/wiki/SingStar_Rock_Ballads",
    "https://en.wikipedia.org/wiki/SingStar_Party"
};

        //singstar ABBA and Suomipop needs to be hardcoded

        var allSongs = new List<Song>();

        foreach (var url in urls)
        {
            //1) get html
            string html = await client.GetStringAsync(url);

            //2) download html
            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            //3) find all tables from html
            var tables = doc.DocumentNode.SelectNodes("//table[contains(@class, 'wikitable')]");

            if (tables == null)
            {
                Console.WriteLine("couldn't find wikitables.");
                continue;
            }

            //4) find game name
            string gameName = GetGameNameFromUrl(url);

            //5) table #0 is usually song table
            var table = tables[0];

            //6) parse rows
            var rows = table.SelectNodes(".//tr");

            //find cells
            foreach (var row in rows)
            {
                var cells = row.SelectNodes(".//td");
                if (cells == null) continue; //skip title row
                Console.WriteLine("row found, the amount of cells: " + cells.Count);

                //add songs to the list
                var song = new Song
                {
                    Artist = cells[0].InnerText.Trim(),
                    Title = cells[1].InnerText.Trim(),
                    Game = gameName,
                };
                allSongs.Add(song);
            }
        }
        //make json of all songs
        string json = JsonSerializer.Serialize(allSongs, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText("songs.json", json);
    }
}