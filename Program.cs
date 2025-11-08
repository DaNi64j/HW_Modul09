using System;

namespace HW_Modul09
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\nВЫБЕРИТЕ ПАТТЕРН ДЛЯ ТЕСТИРОВАНИЯ:");
                Console.WriteLine("1. Facade (Домашний кинотеатр)");
                Console.WriteLine("2. Composite (Файловая система)");
                Console.WriteLine("0. Выход");
                Console.Write("\nВаш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TestFacade();
                        break;
                    case "2":
                        TestComposite();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }

        static void TestFacade()
        {
            Console.WriteLine("\n=== ТЕСТ FACADE (ДОМАШНИЙ КИНОТЕАТР) ===");

            // Создание подсистем
            TV tv = new TV();
            AudioSystem audio = new AudioSystem();
            DVDPlayer dvd = new DVDPlayer();
            GameConsole gameConsole = new GameConsole();

            // Создание фасада
            HomeTheaterFacade homeTheater = new HomeTheaterFacade(tv, audio, dvd, gameConsole);

            // Сценарий 1: Просмотр фильма
            homeTheater.WatchMovie("Интерстеллар");
            Console.WriteLine("Нажмите Enter для продолжения...");
            Console.ReadLine();
            homeTheater.EndMovie();

            // Сценарий 2: Игра
            homeTheater.PlayGame("The Last of Us");
            Console.WriteLine("Нажмите Enter для продолжения...");
            Console.ReadLine();
            homeTheater.EndGame();

            // Сценарий 3: Прослушивание музыки
            homeTheater.ListenMusic();
            Console.WriteLine("Нажмите Enter для продолжения...");
            Console.ReadLine();

            // Регулировка громкости
            homeTheater.AdjustVolume(90);
            homeTheater.AdjustVolume(60);

            // Выключение всей системы
            homeTheater.ShutdownAll();

            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }

        static void TestComposite()
        {
            Console.WriteLine("\n=== ТЕСТ COMPOSITE (ФАЙЛОВАЯ СИСТЕМА) ===");

            // Создание файлов
            File file1 = new File("document.txt", 1024);
            File file2 = new File("photo.jpg", 2048000);
            File file3 = new File("music.mp3", 5120000);
            File file4 = new File("video.mp4", 102400000);
            File file5 = new File("readme.md", 512);

            // Создание папок
            Directory root = new Directory("Root");
            Directory documents = new Directory("Documents");
            Directory media = new Directory("Media");
            Directory photos = new Directory("Photos");
            Directory music = new Directory("Music");

            // Построение иерархии
            Console.WriteLine("\n--- Создание файловой структуры ---");
            root.Add(documents);
            root.Add(media);

            documents.Add(file1);
            documents.Add(file5);

            media.Add(photos);
            media.Add(music);

            photos.Add(file2);
            music.Add(file3);
            music.Add(file4);

            // Отображение структуры
            Console.WriteLine("\n--- Структура файловой системы ---");
            root.Display(0);

            // Расчет размеров
            Console.WriteLine("\n--- Размеры ---");
            Console.WriteLine($"Размер Root: {root.GetSize()} байт ({root.GetSize() / 1024.0 / 1024.0:F2} МБ)");
            Console.WriteLine($"Размер Documents: {documents.GetSize()} байт");
            Console.WriteLine($"Размер Media: {media.GetSize()} байт ({media.GetSize() / 1024.0 / 1024.0:F2} МБ)");

            // Проверка на дублирование
            Console.WriteLine("\n--- Тест добавления существующего элемента ---");
            documents.Add(file1);

            // Удаление файла
            Console.WriteLine("\n--- Удаление файла ---");
            documents.Remove(file5);

            // Попытка удалить несуществующий файл
            Console.WriteLine("\n--- Тест удаления несуществующего элемента ---");
            documents.Remove(file5);

            // Отображение обновленной структуры
            Console.WriteLine("\n--- Обновленная структура ---");
            root.Display(0);
            Console.WriteLine($"Размер Root: {root.GetSize()} байт ({root.GetSize() / 1024.0 / 1024.0:F2} МБ)");

            // Получение дочернего элемента
            Console.WriteLine("\n--- Получение дочернего элемента ---");
            FileSystemComponent child = root.GetChild(0);
            if (child != null)
            {
                Console.WriteLine($"Первый элемент в Root: {child.GetName()}");
            }

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }
    }
}