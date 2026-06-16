public class PresentarTareas
{
    public  void MostrarTareas(List<Tarea> Tareas)
    {
        foreach (var tarea in Tareas)
        {
            Console.WriteLine(tarea.mostrarTarea());
        }
    }
}
