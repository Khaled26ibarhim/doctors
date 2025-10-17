using Doctorsapp.Data;
using Microsoft.AspNetCore.Mvc;
using Doctorsapp.Models;
namespace Doctorsapp.Controllers
{
    public class DoctorController : Controller
    {

        private readonly ApplicationDbContext _dbContext;

        public DoctorController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
      
        [HttpGet]
        public IActionResult Index()
        {
            var doctors = _dbcontext.Doctor.Tolist();
            return View(doctors);
        }
    }
}
