using System;

namespace LibraryApp
{
    internal class Chapter
    {
        public int Id { get; set; }
        public virtual Book ParentBook { get; set; }
        public string Name { get; set; }
    }
}