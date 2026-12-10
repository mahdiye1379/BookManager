using BookManager.ApiClient.Interface;
using BookManager.Contracts;
using System.Net;
using System.Net.Http.Json;

namespace BookManager.ApiClient.ApiClients
{
    public class AuthorApiClient : IAuthorApiClient
    {
        HttpClient Client = new HttpClient();

        public AuthorApiClient()
        {
            Client.BaseAddress = new Uri(Config.ApiBaseUrl);
        }

        public async Task<(bool, string)> SaveAuthor(AuthorDTO AuthorDTO)
        {
            HttpResponseMessage result = await Client.PostAsJsonAsync($"Authors/Save",AuthorDTO);
            string Message = await result.Content.ReadAsStringAsync();

            if (result.StatusCode == HttpStatusCode.OK)
            {
                return (true, Message);
            }
            else
            {
                return (false, Message);
            }
        }

        public async Task<List<AuthorDTO>?> GetAuthors()
        {
            HttpResponseMessage result = await Client.GetAsync("Authors/Get");
            List<AuthorDTO>? AuthorDTOs = await result.Content.ReadFromJsonAsync<List<AuthorDTO>>();
            return AuthorDTOs;
        }

        public async Task<AuthorDTO?> GetOne(Guid Id)
        {
            HttpResponseMessage result = await Client.GetAsync($"Authors/GetOne/{Id}");
            AuthorDTO? AuthorDTO = await result.Content.ReadFromJsonAsync<AuthorDTO>();

            if (result.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            return AuthorDTO;
        }

    }
}
