using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using Repository;


namespace ClassesMetodos.Controllers
{
    public class ProductController : Controller
    {
        private ProductRepository _ProductRepository;
        private CategoryRepository _categoryRepository;

        public ProductController()
        {
            _ProductRepository = new ProductRepository();
            _categoryRepository = new CategoryRepository();
        }


        [HttpGet]
        public IActionResult Index(string search)
        {
            List<Product> Products = [];
            var products = string.IsNullOrEmpty(search) ? _ProductRepository.GetAll() : _ProductRepository.GetByName(search);

            return View(Products);
        }

        [HttpGet]

        public IActionResult Create()
        {
            LoadViewData();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product Product)
        {
            if (ModelState.IsValid)
            {
                _ProductRepository.Create(Product);
                return RedirectToAction("Index");
            }


            LoadViewData();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (id <= 0) return BadRequest();

            var Product = _ProductRepository.GetById(id);

            if (Product is null) return NotFound();

            return View(Product);
        }

        [HttpPost]
        public IActionResult ConfirmDelete(int id)
        {
            if (id <= 0) return BadRequest();

            var Product = _ProductRepository.GetById(id);
            if (Product is null) return NotFound();

            _ProductRepository.Delete(Product);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            if (id <= 0) return BadRequest();

            var Product = _ProductRepository.GetById(id);

            if (Product is null) return NotFound();

            return View(Product);
        }

        [HttpPost]
        public IActionResult Update(int id, Product Product)
        {
            if (id <= 0) return BadRequest();

            if (Product is null) return NotFound();

            if (id != Product.Id) return BadRequest();

            _ProductRepository.Update(Product);

            return RedirectToAction(nameof(Index));
        }


        private void LoadViewData()
        {
            var categories = _categoryRepository.GetAll();
            ViewData["CategoryId"] = new SelectList(categories, "Id", "Name");
        }

    }
}
