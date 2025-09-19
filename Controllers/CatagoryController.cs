using dzMVCitro.Models;
using dzMVCitro.Repositories.Catagories;
using dzMVCitro.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace dzMVCitro.Controllers
{
    public class CatagoryController : Controller
    {
        private readonly ICatagoryRepository _categoryRepository;

        public CatagoryController(ICatagoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public IActionResult Index()
        {
            IEnumerable<Catagory> categories = _categoryRepository.Catagories;
            return View(categories);
        }

        // GET
        public IActionResult Create()
        {
            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken] // Захист від CSRF атак
        public IActionResult Create(CreateCatagoryVM viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var res = _categoryRepository.IsExists(viewModel.Name!);
            if (res)
            {
                ModelState.AddModelError("Name", $"Категорія \"{viewModel.Name}\" вже існує");
                return View(viewModel);
            }

            var model = new Catagory
            {
                Name = viewModel.Name!
            };

            _categoryRepository.Create(model);
            return RedirectToAction("Index");
        }

        // GET
        public IActionResult Update(int id)
        {
            var model = _categoryRepository.GetById(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }

            var viewModel = new UpdateCatagoryVM
            {
                Id = model.Id,
                Name = model.Name
            };

            return View(viewModel);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken] // Захист від CSRF атак
        public IActionResult Update(UpdateCatagoryVM viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var res = _categoryRepository.IsExists(viewModel.Name!);
            if (res)
            {
                ModelState.AddModelError("Name", $"Категорія \"{viewModel.Name}\" вже існує");
                return View(viewModel);
            }

            var model = new Catagory
            {
                Id = viewModel.Id,
                Name = viewModel.Name!
            };

            _categoryRepository.Update(model);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var category = _categoryRepository.GetById(id);

            if (category != null)
            {
                _categoryRepository.Delete(category);
            }

            return RedirectToAction("Index");
        }
    }
}
