using SistemaAcademico.Models;
namespace SistemaAcademico.Data
{
    public static class DatosCompartidos
    {
        public static List<Alumno> ListaAlumnos = new List<Alumno>();
        public static List<Carrera> ListaCarreras = new List<Carrera>();

        private static int UltimoAlumnoID = 0;
        private static int UltimoCarreraID = 0;
        public static int ObtenerNuevoAlumnoId()
        {
            UltimoAlumnoID++;
            return UltimoAlumnoID;
        }
        public static int ObtenerNuevaCarreraId()
        {
            UltimoCarreraID++;
            return UltimoCarreraID;
        }
    }
}
