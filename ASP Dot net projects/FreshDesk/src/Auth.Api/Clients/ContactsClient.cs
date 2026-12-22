using System.Net.Http.Headers;
using Auth.Api.Services;
namespace Auth.Api.Clients;

public class ContactsClient(HttpClient httpClient, TokenService tokenService)
{
    private record CreatedContact(int Id);
    public async Task<int> CreateContactAsync(string name, string email, string? phone, string? company)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "api/contacts");
        {
            request.Content = JsonContent.Create(new { name, email, phone, company });
        };

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenService.CreateServiceToken());
        var response = await httpClient.SendAsync(request);
var created = await response.Content.ReadFromJsonAsync<CreatedContact>();
        return created!.Id;
    }
    }