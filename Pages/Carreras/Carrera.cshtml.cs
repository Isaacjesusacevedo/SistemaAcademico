using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaAcademico.AccesoDatos;
using SistemaAcademico.Models;
using SistemaAcademico.Repositorio;
using SistemaAcademico.Repositorios;
using SistemaAcademico.Services;
using System.Text.Json;

namespace SistemaAcademico.Pages.Carreras
{
    public class CarreraModel : PageModel
    {
        public List<Carrera> ListaMostrarCarrera;
        private readonly ServicioCarrera ServicioCarreraS;
        public CarreraModel()
        {
            IAccesoDatos<Carrera> acceso = new AccesoDatos<Carrera>("Carreras");
            IRepositorio<Carrera> repo = new RepositorioCrudJson<Carrera>(acceso);
            ServicioCarreraS = new ServicioCarrera(repo);
        }
        public void OnGet()
        {
            ListaMostrarCarrera = ServicioCarreraS.ObtenerTodos();
        }

        private List<T> DeserializeJson<T>(string json)
        {
            var options = new JsonSerializerOptions
            {
                AllowTrailingCommas = true
            };
            return JsonSerializer.Deserialize<List<T>>(json, options);
        }
    }
}