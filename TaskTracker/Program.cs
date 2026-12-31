using TaskTracker.Repositories;
using TaskTracker.Services;
using TaskTracker.UI;
using TaskTracker.Utilities;

// Create the parts and connect them. Everything else lives in its own class.
var repository = new JsonTaskRepository("tasks.json");
var logger = new FileLogger("log.txt");
var service = new TaskService(repository, logger);

new ConsoleMenu(service).Run();
