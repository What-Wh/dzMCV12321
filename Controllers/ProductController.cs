using dzMVCitro.Models;
using dzMVCitro.Repositories.Products;
using dzMVCitro.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace dzMVCitro.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly IWebHostEnvironment _environment;

        public ProductController(IWebHostEnvironment environment, IProductRepository productRepository)
        {
            _productRepository = productRepository;
            _environment = environment;
        }

        private string? SaveImage(IFormFile image)
        {
            try
            {
                var types = image.ContentType.Split('/');

                if (types.Length != 2 || types[0] != "image")
                {
                    return null;
                }

                string imageName = $"{Guid.NewGuid().ToString()}.{types[1]}";
                string rootPath = _environment.WebRootPath;
                string imagePath = Path.Combine(rootPath, "images", imageName);

                using (var fileStream = System.IO.File.Create(imagePath))
                {
                    using (var imageStream = image.OpenReadStream())
                    {
                        imageStream.CopyTo(fileStream);
                    }
                }

                return imageName;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public IActionResult Index()
        {
            IEnumerable<Product> products = _productRepository.Products; 

            return View(products);
        }

        //GET
        public IActionResult Create()
        {
            var viewModel = new CreateProductVM
            {
                Catagories = _productRepository.GetAllCatagories()
            };

            return View(viewModel);
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateProductVM viewModel)
        {
            var model = new Product
            {
                Name = viewModel.Name!,
                Description = viewModel.Description,
                CatagoryId = viewModel.CatagoryId,
                Amount = viewModel.Amount,
                Price = viewModel.Price
            };

            if (viewModel.Image != null)
            {   
                model.Image = SaveImage(viewModel.Image);
            }

            _productRepository.Create(model);

            return RedirectToAction("Index");
        }

        //GET
        public IActionResult Update(int id)
        {
            var model = _productRepository.GetById(id);

            if (model == null)
            {
                return RedirectToAction("Index");
            }

            var viewModel = new UpdateProductVM
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                Amount = model.Amount,
                Price = model.Price,
                CatagoryId = model.CatagoryId,
                Image = model.Image,
            };

            return View(viewModel);
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(UpdateProductVM viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var res = _productRepository.IsExists(viewModel.Name!);
            
            if (!res)
            {
                ModelState.AddModelError("Name", $"Продукт \"{viewModel.Name}\" вже існує");
                return View(viewModel);
            }

            var model = new Product
            {
                Id = viewModel.Id,
                Name = viewModel.Name!,
                Price = viewModel.Price,
                Description = viewModel.Description,
                Amount = viewModel.Amount,
                CatagoryId = viewModel.CatagoryId,
                Image = viewModel.Image,
            };

            _productRepository.Update(model);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var product = _productRepository.GetById(id);

            if (product != null)
            {
                if (product.Image != null)
                {
                    var rootPath = _environment.WebRootPath;
                    string imagePath = Path.Combine(rootPath, "images", product.Image);

                    product.Image = null;
                    System.IO.File.Delete(imagePath);
                }

                _productRepository.Delete(product);
            }

            return RedirectToAction("Index");
        }
    }
}
