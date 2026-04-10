using Microsoft.AspNetCore.Mvc.Rendering;

namespace CRUDCORE.Models.ViewModels
{
    public class EmpleadoVM
    {

        public Empleado oEmpleado { get; set; }

        public List<SelectListItem> oListaCargos { get; set; } 
    }
}
