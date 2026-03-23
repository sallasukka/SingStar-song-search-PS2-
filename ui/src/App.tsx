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

  const [selected, setSelected] = useState<number[]>([]);

  const toggleSong = (index: number) => {
    setSelected(prev =>
      prev.includes(index) ? prev.filter(i => i !== index) : [...prev, index]
    );
  };

  if (loading) {
    return <p>Loading songs... just a sec</p>;
  }

  return (
    <div>
      <h1>SingStar Songs</h1>

      <ul style={{ listStyle: "none", padding: 0 }}>
        {songs.map((song, index) => (
          <div key={index}
            className={`song-card ${selected.includes(index) ? "selected" : ""}`}
            onClick={() => toggleSong(index)}
          >
            <strong>{song.title}</strong> - {song.artist}({song.game})
          </div>
        ))
        }
      </ul >
    </div >
  );
}