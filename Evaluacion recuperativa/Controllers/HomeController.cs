using Evaluacion_recuperativa.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Evaluacion_recuperativa.Controllers
{
    public class HomeController : Controller
    {
        private Helper helper = new Helper();
        public IActionResult Index()
        {
            return View();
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

        [HttpGet]
        public IActionResult Guardar()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Guardar(string rut, string nombre, string telefono, string email, string ciudad, string observaciones, string tipoEntrada)
        {
            int precio = 0;
            if (tipoEntrada == "G") precio = 25000;
            else if (tipoEntrada == "V") precio = 55000;
            else if (tipoEntrada == "P") precio = 90000;

            string datos = $"{rut}|{nombre}|{telefono}|{email}|{ciudad}|{observaciones}|{tipoEntrada}|${precio}";

            helper.GuardarDatos(datos);

            ViewBag.Message = "Datos guardados correctamente.";

            return View("Index");
        }

        [HttpGet]
        public ActionResult MostrarDatos()
        {
            List<string> listaReservas = helper.Leer();

            return View(listaReservas);
        }
    }
}