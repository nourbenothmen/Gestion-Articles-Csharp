using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GestionArticles.Models;
using GestionArticles.Models.Repositories;

namespace GestionArticles.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategorieRepository categorieRepository;

        public CategoryController(ICategorieRepository categorieRepository)
        {
            this.categorieRepository = categorieRepository;
        }

        // GET: CategoryController
        public ActionResult Index()
        {
            var categories = categorieRepository.GetAll();   // 🔹 like your employees example
            return View(categories);
        }

        // GET: CategoryController/Details/5
        public ActionResult Details(int id)
        {
            var category = categorieRepository.GetById(id); // 🔹 similar to employeeRepository.FindByID
            if (category == null)
                return NotFound();

            return View(category);
        }

        // GET: CategoryController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CategoryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Category category)
        {
            // Log: début de la méthode
            Console.WriteLine($"[LOG] POST Create called. CategoryName: {category?.CategoryName}");
            if (ModelState.IsValid)
            {
                categorieRepository.Add(category);
                Console.WriteLine($"[LOG] Category added: {category.CategoryName}");
                return RedirectToAction(nameof(Index));
            }
            Console.WriteLine("[LOG] ModelState is not valid.");
            return View(category);
        }

        // GET: CategoryController/Edit/5
        public ActionResult Edit(int id)
        {
            var category = categorieRepository.GetById(id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        // POST: CategoryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Edit(int id, Category newCategory)
        {
            if (ModelState.IsValid)
            {
                newCategory.CategoryId = id;

                categorieRepository.Update(newCategory);
                return RedirectToAction(nameof(Index));
            }

            return View(newCategory);
        }


        // GET: CategoryController/Delete/5
        public ActionResult Delete(int id)
        {
            var category = categorieRepository.GetById(id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        // POST: CategoryController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            categorieRepository.Delete(id);   // 🔹 Delete
            return RedirectToAction(nameof(Index));
        }
    }
}

