using System;

namespace HW_Modul09
{
    public class AudioSystem
    {
        private bool isOn;
        private int volume;

        public AudioSystem()
        {
            isOn = false;
            volume = 50;
        }

        public void TurnOn()
        {
            isOn = true;
            Console.WriteLine("Аудиосистема включена");
        }

        public void TurnOff()
        {
            isOn = false;
            Console.WriteLine("Аудиосистема выключена");
        }

        public void SetVolume(int level)
        {
            if (isOn)
            {
                volume = level;
                Console.WriteLine($"Громкость установлена на {volume}");
            }
            else
            {
                Console.WriteLine("Включите аудиосистему сначала");
            }
        }

        public int GetVolume()
        {
            return volume;
        }
    }
}