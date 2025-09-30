using Microsoft.AspNetCore.Mvc;
using MVC_Core_CollectionCRUD_Repo.Models;

namespace MVC_Core_CollectionCRUD_Repo.Controllers
{
    public class EmployController : Controller
    {
        private readonly IEmployRepository _repository;

        public EmployController(IEmployRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var employs = _repository.GetAll();
            return View(employs);
        }

        public IActionResult Details(int id)
        {
            var employ = _repository.GetById(id);
            if (employ == null) return NotFound();
            return View(employ);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Employ employ)
        {
            if (ModelState.IsValid)
            {
                _repository.Add(employ);
                return RedirectToAction("Index");
            }
            return View(employ);
        }

        public IActionResult Edit(int id)
        {
            var employ = _repository.GetById(id);
            if (employ == null) return NotFound();
            return View(employ);
        }

        [HttpPost]
        public IActionResult Edit(Employ employ)
        {
            if (ModelState.IsValid)
            {
                _repository.Update(employ);
                return RedirectToAction("Index");
            }
            return View(employ);
        }
   
        public IActionResult Delete(int id)
        {
            var employ = _repository.GetById(id);
            if (employ == null) return NotFound();
            return View(employ);
        }
         

        [HttpPost, ActionName("DeleteConfirmed")]
        public IActionResult DeleteConfirmed(int id)
        {
            _repository.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
