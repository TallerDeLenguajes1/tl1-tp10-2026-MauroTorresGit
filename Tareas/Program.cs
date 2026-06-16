string urlBase = "https://jsonplaceholder.typicode.com/todos/";

PresentarTareas showTareas = new PresentarTareas();

ConsultasAPI cliente = new ConsultasAPI();
List<Tarea> tareas = await cliente.GetTareas(urlBase);
showTareas.MostrarTareas(tareas);
