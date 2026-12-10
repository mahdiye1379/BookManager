using BookManager.Domain.Model.Books;

namespace BookManager.Application.Interface
{
    public interface IAuthorApiClient
    {
        public Task<List<Author?>> GetAuthors();
        public Task<(bool, string)> SaveAuthor(Author author);
        public Task<Author?> GetOne(Guid Id);
    }
}
