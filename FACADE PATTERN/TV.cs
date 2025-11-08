using System;

namespace HW_Modul09
{
    public class TV
    {
        private bool isOn;
        private int currentChannel;

        public TV()
        {
            isOn = false;
            currentChannel = 1;
        }

        public void TurnOn()
        {
            isOn = true;
            Console.WriteLine("Телевизор включен");
        }

        public void TurnOff()
        {
            isOn = false;
            Console.WriteLine("Телевизор выключен");
        }

        public void SetChannel(int channel)
        {
            if (isOn)
            {
                currentChannel = channel;
                Console.WriteLine($"Канал переключен на {channel}");
            }
            else
            {
                Console.WriteLine("Включите телевизор сначала");
            }
        }

        public void SetAudioInput()
        {
            if (isOn)
            {
                Console.WriteLine("Переключено на аудиовход");
            }
        }
    }
}