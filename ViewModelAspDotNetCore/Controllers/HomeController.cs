using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ViewModelAspDotNetCore.Models;

namespace ViewModelAspDotNetCore.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Student> students = new List<Student>
            {
                new Student { Id = 1, Name = "John Doe", Gender="Male",Standard=12 },
                new Student { Id = 2, Name = "Boktiar", Gender="Male",Standard=12 },
                new Student { Id = 3, Name = "jack", Gender="Male",Standard=12 },

            };

			List<Teacher> teacher = new List<Teacher>
			{
				new Teacher { Id = 1, Name = "John Doe", Qualificaion="Mcs",Salary=12000 },
				new Teacher { Id = 2, Name = "Boktiar", Qualificaion="MBA",Salary=12000 },
				new Teacher { Id = 3, Name = "jack", Qualificaion="BBA",Salary=12000 },

			};
            SchoolViewModel schoolViewModel = new SchoolViewModel
			{// Initialize the properties of the ViewModel
				myStudent = students,
                myTeacher = teacher
            };
			return View(schoolViewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
