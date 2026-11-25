using System;

namespace DAL
{
    public class Chapter
    {
        public int Id { get; set; }
        public virtual Book ParentBook { get; set; }
        public string Name { get; set; }
    }
}