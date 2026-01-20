using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaAcademico.AccesoDatos;
using SistemaAcademico.Models;
using SistemaAcademico.Repositorio;
using SistemaAcademico.Repositorios;
using SistemaAcademico.Services;

namespace SistemaAcademico.Pages.Carreras
{
    public class DeleteCarreraModel : PageModel
    {
        [BindProperty]
        public Carrera CarreraCur { get; set; }
        private readonly ServicioCarrera ServicioCarreraS;

        public DeleteCarreraModel()
        {
            IAccesoDatos<Carrera> acceso = new AccesoDatos<Carrera>("Carreras");
            IRepositorio<Carrera> repo = new RepositorioCrudJson<Carrera>(acceso);
            ServicioCarreraS = new ServicioCarrera(repo);
        }
        public IActionResult OnGet(int id)
        {
            var carrera = ServicioCarreraS.BuscarPorId(id);

            if (carrera == null)
            {
                return RedirectToPage("/Carreras/Carrera");
            }

            CarreraCur = carrera;
            return Page();
        }

        public IActionResult OnPost()
        {
            ServicioCarreraS.EliminarPorId(CarreraCur.Id);

            return RedirectToPage("/Carreras/Carrera");
        }
    }
}