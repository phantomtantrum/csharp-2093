namespace Tableaux.Music;

public class Album
{
    public string Title { get; }
    public string Artist { get; }
    
    private List<Song> _songs = new();
    public IReadOnlyList<Song> Songs => _songs;

    public const int MaxTracks = 20;

    public Album(string title, string artist)
    {
        Title = title;
        Artist = artist;
    }

    public bool TryAddSong(Song song)
    {
        if (_songs.Count == 20)
        {
            return false;
        }

        for (int i = 0; i < _songs.Count; i++)
        {
            if (_songs[i].Title == song.Title)
            {
                return false;
            }
        }
        _songs.Add(song);
        return true;
    }

    public override string ToString()
    {
        string result = $"{Title} - {Artist}\n";

        for (int i = 0; i < _songs.Count; i++)
        {
            result += $"{i + 1}. {_songs[i]}\n";
        }
        return result;
    }

    public int TotalDuration
    {
        get
        {
            int result = 0;
            for (int i = 0; i < _songs.Count; i++)
            {
                result += _songs[i].DurationSeconds;
            }
            return result;
        }
    }

    public Song? FindLongest()
    {
        if (_songs.Count == 0)
        {
            return null;
        }
        Song longestSong = _songs[0];

        for (int x = 1; x < _songs.Count; x++)
        {
            if (longestSong.DurationSeconds < _songs[x].DurationSeconds)
            {
                longestSong = _songs[x];
            }
        }
        return longestSong;
    }
    
    public Song? FindByTitle(string title)
    {
        return _songs.FirstOrDefault(s => s.Title == title);
    }
}