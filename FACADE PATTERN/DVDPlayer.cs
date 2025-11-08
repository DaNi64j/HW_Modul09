using System;

namespace HW_Modul09
{
    public class DVDPlayer
    {
        private bool isOn;
        private bool isPlaying;
        private string currentMovie;

        public DVDPlayer()
        {
            isOn = false;
            isPlaying = false;
            currentMovie = "";
        }

        public void TurnOn()
        {
            isOn = true;
            Console.WriteLine("DVD-проигрыватель включен");
        }

        public void TurnOff()
        {
            isOn = false;
            isPlaying = false;
            Console.WriteLine("DVD-проигрыватель выключен");
        }

        public void Play(string movie)
        {
            if (isOn)
            {
                currentMovie = movie;
                isPlaying = true;
                Console.WriteLine($"Воспроизведение фильма: {movie}");
            }
            else
            {
                Console.WriteLine("Включите DVD-проигрыватель сначала");
            }
        }

        public void Pause()
        {
            if (isOn && isPlaying)
            {
                isPlaying = false;
                Console.WriteLine("DVD на паузе");
            }
        }

        public void Stop()
        {
            if (isOn)
            {
                isPlaying = false;
                currentMovie = "";
                Console.WriteLine("DVD остановлен");
            }
        }
    }
}