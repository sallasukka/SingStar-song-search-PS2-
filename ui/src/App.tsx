import { useState, useEffect } from "react";
import type { Song } from "./Song";

export default function Home() {
  const [songs, setSongs] = useState<Song[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetch("https://singstar-songs.s3.eu-north-1.amazonaws.com/songs.json")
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

  if (loading) {
    return <p>Loading songs... just a sec</p>;
  }

  return (
    <div>
      <h1>SingStar Songs</h1>

      <ul>
        {songs.map((song, index) => (
          <div key={index}>
            <strong>{song.title}</strong> - {song.artist} ({song.game})
          </div>
        ))}
      </ul>
    </div>
  );
}