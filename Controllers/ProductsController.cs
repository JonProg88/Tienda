using Microsoft.AspNetCore.Mvc;
using Tienda.Services;

namespace Tienda.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductApi _product;

        public ProductsController(IProductApi product)
        {
            _product = product;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task <IActionResult> ObtenerTodos()
        {
            try
            {
                var lista = await _product.ListAsync();
                return Json(lista);
            }
            catch (Exception ex)
            {
                // Te mostrará el MENSAJE exacto en /Products/ObtenerTodos
                return StatusCode(500, new { error = ex.Message });
            }
            //var lista = _product.ListAsync();
            //return Json(lista);
        }
    }
}
