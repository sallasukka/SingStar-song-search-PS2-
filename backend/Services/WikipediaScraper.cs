using HtmlAgilityPack;

namespace SingStar_PS2_songs_search.Services
{
    public static class WikipediaScraper
    {
        public static async Task<List<Song>> ScrapeSingleGameAsync(string gameId, string gameName)
        {
            var songs = new List<Song>();

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
            string url = "https://en.wikipedia.org/wiki/List_of_songs_in_SingStar_games_(PlayStation_2)";
            string html = await client.GetStringAsync(url);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);



            // Etsi oikea ankkuri
            var span = doc.DocumentNode.SelectSingleNode($"//*[@id=\"{gameId}\"]");
            if (span == null)
            {
                Console.WriteLine($"Anchor not found: {gameId}");
                return songs;
            }

            // Otsikko on yleensä spanin parent (h2)
            var header = span.ParentNode;

            // Etsi seuraava wikitable
            var table = header.SelectSingleNode("following-sibling::table[contains(@class,'wikitable')]");
            if (table == null)
            {
                Console.WriteLine($"No table found for {gameName}");
                return songs;
            }

            var rows = table.SelectNodes(".//tr");
            if (rows == null)
                return songs;

            foreach (var row in rows)
            {
                var cells = row.SelectNodes(".//td");
                if (cells == null || cells.Count < 2)
                    continue;

                string artist = HtmlEntity.DeEntitize(cells[0].InnerText).Trim();
                string title = HtmlEntity.DeEntitize(cells[1].InnerText).Trim();

                if (string.IsNullOrWhiteSpace(artist) || string.IsNullOrWhiteSpace(title))
                    continue;

                songs.Add(new Song
                {
                    artist = artist,
                    title = title,
                    game = gameName
                });
            }

            return songs;
        }
    }
}
