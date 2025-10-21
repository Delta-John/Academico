using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Aula()
        {
            ViewData["Nome"] = "João da Silva";
            ViewData["Turma"] = "3ºA Informática";
            ViewData["Disciplina"] = "Programação Web";
            ViewData["Data"] = DateTime.Now.ToString("dd/MM/yyyy");
            ViewData["Letreiro"] = "XAUUSD 4116.42";

            return View();
        }
    }
}
