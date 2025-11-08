using System;

namespace HW_Modul09
{
    public class HomeTheaterFacade
    {
        private TV tv;
        private AudioSystem audio;
        private DVDPlayer dvd;
        private GameConsole gameConsole;

        public HomeTheaterFacade(TV tv, AudioSystem audio, DVDPlayer dvd, GameConsole gameConsole)
        {
            this.tv = tv;
            this.audio = audio;
            this.dvd = dvd;
            this.gameConsole = gameConsole;
        }

        public void WatchMovie(string movie)
        {
            Console.WriteLine("\n=== Подготовка к просмотру фильма ===");
            tv.TurnOn();
            audio.TurnOn();
            audio.SetVolume(70);
            dvd.TurnOn();
            dvd.Play(movie);
            Console.WriteLine("Приятного просмотра!\n");
        }

        public void EndMovie()
        {
            Console.WriteLine("\n=== Завершение просмотра ===");
            dvd.Stop();
            dvd.TurnOff();
            audio.TurnOff();
            tv.TurnOff();
            Console.WriteLine("Система выключена\n");
        }

        public void PlayGame(string game)
        {
            Console.WriteLine("\n=== Подготовка к игре ===");
            tv.TurnOn();
            audio.TurnOn();
            audio.SetVolume(60);
            gameConsole.TurnOn();
            gameConsole.StartGame(game);
            Console.WriteLine("Приятной игры!\n");
        }

        public void EndGame()
        {
            Console.WriteLine("\n=== Завершение игры ===");
            gameConsole.TurnOff();
            audio.TurnOff();
            tv.TurnOff();
            Console.WriteLine("Система выключена\n");
        }

        public void ListenMusic()
        {
            Console.WriteLine("\n=== Подготовка к прослушиванию музыки ===");
            tv.TurnOn();
            tv.SetAudioInput();
            audio.TurnOn();
            audio.SetVolume(80);
            Console.WriteLine("Приятного прослушивания!\n");
        }

        public void AdjustVolume(int level)
        {
            Console.WriteLine("\n=== Регулировка громкости ===");
            audio.SetVolume(level);
        }

        public void ShutdownAll()
        {
            Console.WriteLine("\n=== Выключение всей системы ===");
            dvd.TurnOff();
            gameConsole.TurnOff();
            audio.TurnOff();
            tv.TurnOff();
            Console.WriteLine("Все устройства выключены\n");
        }
    }
}