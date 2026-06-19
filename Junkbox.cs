using System;

namespace Biology Island {
    class Program {
        static void Main() {
            Console.WriteLine("Hello! Welcome to the C# Junkbox.");
            Console.WriteLine("This digital junkbox do not play music or prodce sound. What C# Junkbox does is that it displays the lyrics of songs in a timely manner. What I mean by 'timely manner' is that lyrics will accurately match to what the artist is saying");    
            Console.WriteLine("Before you find the music that you want to 'read' to, here is how to find the song.")
            Console.WriteLine("When answering the next 3 questions. Please spell out the name of artist, album, and song like how it is like in Spotify. Here is an example: Michael Jackson, _____, Chicago")
            Console.WriteLine("So what song do you want to 'read' today? Please tell me the artist's name first.")

            string artistName = Console.ReadLine()
            
            string albumName = Console.ReadLine()

            string songName = Console.ReadLine()


        }
    }
}