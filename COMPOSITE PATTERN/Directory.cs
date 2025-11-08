using System;
using System.Collections.Generic;

namespace HW_Modul09
{
    public class Directory : FileSystemComponent
    {
        private List<FileSystemComponent> children;

        public Directory(string name) : base(name)
        {
            children = new List<FileSystemComponent>();
        }

        public override void Display(int indent)
        {
            Console.WriteLine(new string(' ', indent) + $"Папка: {name}");
            foreach (var component in children)
            {
                component.Display(indent + 2);
            }
        }

        public override long GetSize()
        {
            long totalSize = 0;
            foreach (var component in children)
            {
                totalSize += component.GetSize();
            }
            return totalSize;
        }

        public override void Add(FileSystemComponent component)
        {
            if (component == null)
            {
                Console.WriteLine("Ошибка: компонент не может быть null");
                return;
            }

            if (children.Contains(component))
            {
                Console.WriteLine($"Ошибка: {component.GetName()} уже существует в {name}");
                return;
            }

            children.Add(component);
            Console.WriteLine($"Добавлено: {component.GetName()} в {name}");
        }

        public override void Remove(FileSystemComponent component)
        {
            if (component == null)
            {
                Console.WriteLine("Ошибка: компонент не может быть null");
                return;
            }

            if (!children.Contains(component))
            {
                Console.WriteLine($"Ошибка: {component.GetName()} не найден в {name}");
                return;
            }

            children.Remove(component);
            Console.WriteLine($"Удалено: {component.GetName()} из {name}");
        }

        public override FileSystemComponent GetChild(int index)
        {
            if (index < 0 || index >= children.Count)
            {
                Console.WriteLine("Ошибка: неверный индекс");
                return null;
            }

            return children[index];
        }

        public int GetChildCount()
        {
            return children.Count;
        }
    }
}