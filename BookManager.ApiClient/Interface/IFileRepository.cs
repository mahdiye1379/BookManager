namespace BookManager.ApiClient.Interface
{
    public interface IFileRepository
    {
        public Task<string> Upload(MultipartFormDataContent? fileContent); 
    }
}
