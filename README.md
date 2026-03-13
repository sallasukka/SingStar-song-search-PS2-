**SingStar PS2 song scraper and search**

User can search PlayStation 2 SingStar tracklists.

How the project works: 
- The script scrapes SingStar tracklists from SingStar PS2 game pages on Wikipedia
- Creates each game's tracklist into a .json file

In the UI:
- user can list all tracklists from the games
- user can search for songs to sing

Technologies used / Backend:
- .NET + C#
- HtmlAgilityPack
- System.Text.Json
- AWS S3

Technologies used / Frontend:
- React
- Vite


To be developed:
- UI
- Search function

How to run:
dotnet add package HtmlAgilityPack
dotnet run
/
npm run
