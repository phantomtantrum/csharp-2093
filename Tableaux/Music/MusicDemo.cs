namespace Tableaux.Music;

public class MusicDemo
{
    public static void Run()
    {
        var album = new Album("Lyfë Sessions", "Lil Tonka");

        Console.WriteLine(album.TryAddSong(new Song("Bell Ringer", 185)));    
        Console.WriteLine(album.TryAddSong(new Song("2093 Mode", 222)));      
        Console.WriteLine(album.TryAddSong(new Song("Tonka Flow", 159)));     
        Console.WriteLine(album.TryAddSong(new Song("Twizzy Night", 247)));   
        Console.WriteLine(album.TryAddSong(new Song("Bell Ringer", 200)));    

        Console.WriteLine(album);
        
        Console.WriteLine($"Найдовший: {album.FindLongest()}");      
        Console.WriteLine(album.FindByTitle("Tonka Flow"));          
        Console.WriteLine(album.FindByTitle("Unknown") == null);     

        var mixtape = new Album("Mega Tape", "Lil Tonka");
        for (int i = 1; i <= 25; i++)
        {
            mixtape.TryAddSong(new Song($"Track {i}", 120));
        }
        Console.WriteLine(mixtape.Songs.Count);   // 20
    }
}