namespace Tableaux.Music;

public class Song
{
    public string Title { get; }
    public int DurationSeconds { get; }
    
    public Song(string title, int durationSeconds)
    {
        if (string.IsNullOrEmpty(title))
        {
            throw new ArgumentNullException(nameof(title));
        }

        if (durationSeconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(durationSeconds));
        }
        Title = title;
        DurationSeconds = durationSeconds;
    }

    public string FormattedDuration
    {
        get
        {
            int min = DurationSeconds / 60;
            int sec = DurationSeconds % 60;
            
            return $"{min}:{sec:D2}";
        }
    }

    public override string ToString()
    {
        return $"{Title} - {FormattedDuration}";
    }
}