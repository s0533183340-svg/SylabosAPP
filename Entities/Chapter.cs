using System;

namespace Entities
{
    public class Chapter
    {
        public int ChapterId { get; set; }
        public virtual Book ParentBook { get; set; }
        public string Name { get; set; }
    }
}