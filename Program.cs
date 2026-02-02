using System;
using System.Runtime.InteropServices;

namespace FunWithMusic
{
    internal class Program
    {
        enum Genre
        {
            Pop,        //1
            Rock,       //2
            Electronic, //3
            Indie,      //4
            Rap,        //5
            Jazz,       //6
            Classical,  //7
            Other       //8
        }

        struct Music
        {
            private string Title;
            private string Artist;
            private string Album;
            private int Length; //sec
            private Genre Genre;

            //ctor
            public Music(string title, string artist, string album, int length, Genre genre)
            {
                Title = title;
                Artist = artist;
                Album = album;
                Length = length;
                Genre = genre;
            }

            //sets
            public void setTitle(string s)
            {
                Title = s; 
            }

            public void setArtist(string s)
            {
                Artist = s; 
            }

            public void setAlbum(string s)
            {
                Album = s;
            }

            public void setLength(int i)
            {
                Length = i; 
            }

            public void setGenre(Genre g)
            {
                Genre = g;
            }

            //display
            public void Display()
            {
                Console.WriteLine("------------");
                Console.WriteLine($"Title: {Title}\nArtist: {Artist}\nAlbum: {Album}\nLength: {Length} sec\nGenre: {Genre}");
            }
        }

        static void Main(string[] args)
        {            
            Console.WriteLine("Enter song title: ");
            string tempTitle = Console.ReadLine();
            Console.WriteLine("Enter song artist: ");
            string tempArtist = Console.ReadLine();
            Console.WriteLine("Enter song album: ");
            string tempAlbum = Console.ReadLine();
            Console.WriteLine("Enter song length in seconds: ");
            int tempLength = int.Parse(Console.ReadLine());
            Console.WriteLine("P = Pop\nR = Rap\nK = Rock\nE = Electronic\nI = Indie\nJ = Jazz\nC = Classical\nO = Other");
            Genre tempGenre = Genre.Other;
            char g = char.Parse(Console.ReadLine());
            g = char.ToUpper(g);
            switch(g)
            {
                case 'P':
                    tempGenre = Genre.Pop;
                    break;
                case 'K':
                    tempGenre = Genre.Rock;
                    break;
                case 'E':
                    tempGenre = Genre.Electronic;
                    break;
                case 'I':
                    tempGenre = Genre.Indie;
                    break;
                case 'R':
                    tempGenre = Genre.Rap;
                    break;
                case 'J':
                    tempGenre = Genre.Jazz;
                    break;
                case 'C':
                    tempGenre = Genre.Classical;
                    break;
            }

            Music music = new Music(tempTitle, tempArtist, tempAlbum, tempLength, tempGenre);
            music.Display();

            Music newMusic = music;
            Console.WriteLine("------------");
            Console.WriteLine("Next song on album:");
            Console.WriteLine("Enter title: ");
            newMusic.setTitle(Console.ReadLine());
            Console.WriteLine("Enter length: ");
            newMusic.setLength(int.Parse(Console.ReadLine()));

            newMusic.Display();
        }
    }
}
