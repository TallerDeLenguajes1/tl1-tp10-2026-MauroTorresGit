using System.Text.Json;

public class ConsultasAPI
{
    public async Task<List<Tarea>> GetTareas(string urlBase)
    {
        var client = new HttpClient();
        var response = await client.GetAsync(urlBase);
        var strResponse = await response.Content.ReadAsStringAsync();
        List<Tarea> tareas = JsonSerializer.Deserialize<List<Tarea>>(strResponse);
        return tareas;
    }
}
