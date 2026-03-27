import { useState, useEffect } from "react";
import type { Song } from "./Song";
import './index.css'


export default function Home() {
  const [songs, setSongs] = useState<Song[]>([]);
  const [loading, setLoading] = useState(true);


  useEffect(() => {
    fetch(`https://singstar-songs.s3.eu-north-1.amazonaws.com/songs.json?t=${Date.now()}`)
      .then(res => {
        if (!res.ok) {
          throw new Error("Failed to fetch JSON");
        }
        return res.json();
      })
      .then(data => {
        setSongs(data);
        setLoading(false);
      })
      .catch(err => {
        console.error("Fetch error:", err);
        setLoading(false);
      });
  }, []);

  const [selected, setSelected] = useState<string[]>([]);
  const toggleSong = (id: string) => {
    setSelected(prev =>
      prev.includes(id) ? prev.filter(i => i !== id) : [...prev, id]
    );
  };


  const [query, setQuery] = useState("");

  const filteredSongs = songs.filter(song =>
    `${song.title} ${song.artist} ${song.game}`
      .toLowerCase()
      .includes(query.toLowerCase())
  );


  if (loading) {
    return <p>Loading songs... just a sec</p>;
  }

  return (
    <div>
      <h1>SingStar Songs</h1>
      <div style={{ textAlign: "center" }}>
        <input
          type="text"
          placeholder="Search for artist, song or game..."
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          style={{
            padding: "10px",
            width: "100%",
            maxWidth: "400px",
            marginBottom: "20px",
          }}
        />
      </div>
      <ul style={{ listStyle: "none", padding: 0 }}>
        {filteredSongs.map((song) => {
          const id = `${song.title}-${song.artist}-${song.game}`;

          return (
            <div
              key={id}
              className={`song-card ${selected.includes(id) ? "selected" : ""}`}
              onClick={() => toggleSong(id)}
            >
              <strong>{song.title}</strong> - {song.artist} ({song.game})
            </div>
          );
        })}
      </ul>
    </div>
  );
}