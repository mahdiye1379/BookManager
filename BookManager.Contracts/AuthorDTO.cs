using System;
using System.Collections.Generic;
using System.Text;

namespace BookManager.Contracts
{
    public class AuthorDTO
    {
        public Guid ID { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string Bio { get; set; } = string.Empty;

        public string? Image { get; set; }
    }
}
