using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication24.Models;
using WebApplication24.Filters;
using System.ComponentModel.DataAnnotations;

namespace WebApplication24.Controllers
{
    public class HomeController : Controller
    {
        private readonly TaskRepository taskRepository;
        public HomeController(TaskRepository taskRepository)
        {
            this.taskRepository = taskRepository;
        }

        public IActionResult Index()
        {
            return View(taskRepository.GetAllTasks());
        }

        [TimestampFilter]
        [HttpPost]
        public IActionResult UpdateTask(Models.Task task)
        {
            if(task != null)
            {
                taskRepository.UpdateTask(task);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
