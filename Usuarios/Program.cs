using System.Text.Json;

string url = "https://jsonplaceholder.typicode.com/users";

var client = new HttpClient();
var response = await client.GetAsync(url);
var strResponse = await response.Content.ReadAsStringAsync();
List<Usuario> usuarios = JsonSerializer.Deserialize<List<Usuario>>(strResponse);

foreach(var item in usuarios.Take(5))
{
    Console.WriteLine($"{item.id} - Nombre: {item.name} - Email: {item.email} - Direccion: {item.address.city}");
}