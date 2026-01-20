using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaAcademico.Models;
using SistemaAcademico.Data;

namespace SistemaAcademico.Pages.Alumnos
{
    public class AlumnoModel : PageModel
    {
        public List<Alumno> ListaAlumnosMostrar = new List<Alumno>();
        public void OnGet()
        {
            ListaAlumnosMostrar = DatosCompartidos.ListaAlumnos;
        }
    }
}
