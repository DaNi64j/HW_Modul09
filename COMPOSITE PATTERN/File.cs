using System;

namespace HW_Modul09
{
    public class File : FileSystemComponent
    {
        private long size;

        public File(string name, long size) : base(name)
        {
            this.size = size;
        }

        public override void Display(int indent)
        {
            Console.WriteLine(new string(' ', indent) + $"Файл: {name} ({size} байт)");
        }

        public override long GetSize()
        {
            return size;
        }
    }
}