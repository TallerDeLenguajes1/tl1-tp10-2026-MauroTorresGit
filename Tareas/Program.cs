using System.Text.Json;

string urlBase = "https://jsonplaceholder.typicode.com/todos/";

var client = new HttpClient();

var response = await client.GetAsync(urlBase);
var strResponse = await response.Content.ReadAsStringAsync();
List<Tarea> objResponse = JsonSerializer.Deserialize<List<Tarea>>(strResponse);

string contenido = "";

foreach(var item in objResponse)
{
    Console.WriteLine($"{item.userId} - {item.id} - {item.title} - {item.completed}");
    contenido += $"{item.userId} - {item.id} - {item.title} - {item.completed}\n";
}

string path = "C:/taller1/tl1-tp10-2026-MauroTorresGit/Tareas";

File.WriteAllText(path + "/tareas.json", contenido);
/*string reportecsv = "reporte_archivos.csv";
string contenido = "";
foreach (string item in archivos)
{
    FileInfo archivo = new FileInfo(item);
    long archivoKB = archivo.Length / 1024;
    DateTime fechaModificacion = File.GetLastWriteTime(item);
    Console.WriteLine($"{Path.GetFileName(item)} - {archivoKB} KB - {fechaModificacion}");
    contenido += Path.GetFileName(item) + ", " + archivoKB + ", " + fechaModificacion + "\n";
}

File.WriteAllText(path + "/" + reportecsv, contenido);

*/