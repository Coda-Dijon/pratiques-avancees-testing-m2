namespace Alerte;

public class ClientDuBouchonnois(HttpClient http)
{
    public async Task<List<PartieDeChasse>> Parties()
        => await http.GetFromJsonAsync<List<PartieDeChasse>>("/parties") ?? [];
}
