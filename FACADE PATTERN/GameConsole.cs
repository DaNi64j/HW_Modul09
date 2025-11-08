using System;

namespace HW_Modul09
{
    public class GameConsole
    {
        private bool isOn;
        private string currentGame;

        public GameConsole()
        {
            isOn = false;
            currentGame = "";
        }

        public void TurnOn()
        {
            isOn = true;
            Console.WriteLine("Игровая консоль включена");
        }

        public void TurnOff()
        {
            isOn = false;
            currentGame = "";
            Console.WriteLine("Игровая консоль выключена");
        }

        public void StartGame(string game)
        {
            if (isOn)
            {
                currentGame = game;
                Console.WriteLine($"Запуск игры: {game}");
            }
            else
            {
                Console.WriteLine("Включите консоль сначала");
            }
        }
    }
}