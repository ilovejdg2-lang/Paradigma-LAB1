using System.Collections.Generic;

namespace LibraryService.Domain.Entities
{
    public class Library
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Location { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
