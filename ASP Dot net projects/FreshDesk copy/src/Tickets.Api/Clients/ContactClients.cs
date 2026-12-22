namespace Tickets.Api.Clients;

public record ContactDto(int Id, string Name, string Email);

public class ContactsClient(HttpClient httpClient)
{
    public async Task<ContactDto?> GetContactByIdAsync(int Id)
    {
        var response = await httpClient.GetAsync($"contacts/{Id}");
        if (response.IsSuccessStatusCode)
        {
            var contact = await response.Content.ReadFromJsonAsync<ContactDto>();
            return contact;
        }
        return null;
    }}