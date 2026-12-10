using BookManager.Contracts;

namespace BookManager.ApiClient.Interface
{
    public interface IAuthorApiClient
    {
        public Task<List<AuthorDTO?>> GetAuthors();
        public Task<(bool, string)> SaveAuthor(AuthorDTO AuthorDTO);
        public Task<AuthorDTO?> GetOne(Guid Id);
    }
}
