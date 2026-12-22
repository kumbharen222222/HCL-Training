namespace Tickets.Api.Clients;
public record ContactDto(int Id, string Name, string Email);


public class ContactsClient(HttpClient http, IHttpContextAccessor ctx)
{
    
    public async Task<ContactDto?> GetContactAsync(int id)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"api/contacts/{id}");

        
        var auth = ctx.HttpContext?.Request.Headers.Authorization.ToString();
        if (!string.IsNullOrEmpty(auth))
            request.Headers.TryAddWithoutValidation("Authorization", auth);

        
        var response = await http.SendAsync(request);

        
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        
        response.EnsureSuccessStatusCode();
      
        return await response.Content.ReadFromJsonAsync<ContactDto>();
    }
}