using System;

namespace HW_Modul09
{
    public abstract class FileSystemComponent
    {
        protected string name;

        public FileSystemComponent(string name)
        {
            this.name = name;
        }

        public abstract void Display(int indent);
        public abstract long GetSize();

        public virtual void Add(FileSystemComponent component)
        {
            throw new NotImplementedException("Невозможно добавить компонент");
        }

        public virtual void Remove(FileSystemComponent component)
        {
            throw new NotImplementedException("Невозможно удалить компонент");
        }

        public virtual FileSystemComponent GetChild(int index)
        {
            throw new NotImplementedException("Нет дочерних элементов");
        }

        public string GetName()
        {
            return name;
        }
    }
}