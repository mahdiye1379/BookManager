using System;
using System.Collections.Generic;
using System.Text;

namespace BookManager.Contracts
{
    public class BookDTO
    {
        public Guid ID { get; set; }
        public string Title { get; set; }
        public string RegDate { get; set; }
        public int TotalPage { get; set; }
        public int CurrentReadingPage { get; set; }
        public string Cover { get; set; }
        public string Summery { get; set; }
        public string FilePath { get; set; }
        public DateTime LastUpdate { get; set; }
        public AuthorDTO Author { get; set; }
        public CategoryDTO Category { get; set; }
    }
}
