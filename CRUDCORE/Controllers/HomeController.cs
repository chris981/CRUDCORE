using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using CRUDCORE.Models;
using CRUDCORE.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CRUDCORE.Controllers
{
    public class HomeController : Controller
    {
        private readonly DbcrudcoreContext _DBContext;

        public HomeController(DbcrudcoreContext context)
        {
            _DBContext = context;
        }

        public IActionResult Index()
        {
            List<Empleado> lista = _DBContext.Empleados.Include(e => e.oCargo).ToList();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Empleado_Detalle(int idEmpleado)
        {
            EmpleadoVM empleadoVM = new EmpleadoVM()
            {
                oEmpleado = new Empleado(),
                oListaCargos = _DBContext.Cargos.Select(cargo => new SelectListItem()
                {
                    Text = cargo.Descripcion,
                    Value = cargo.IdCargo.ToString()
                }).ToList()
            };
            if(idEmpleado != 0)
            {
                empleadoVM.oEmpleado = _DBContext.Empleados.Find(idEmpleado);
            }
            return View(empleadoVM); 
        }

        [HttpPost]
        public IActionResult Empleado_Detalle(EmpleadoVM oEmpleadoVM)
        {
            if(oEmpleadoVM.oEmpleado.IdEmpleado == 0)
            {
                _DBContext.Empleados.Add(oEmpleadoVM.oEmpleado);
                _DBContext.SaveChanges();
            }
            else
            {
                _DBContext.Empleados.Update(oEmpleadoVM.oEmpleado);
                _DBContext.SaveChanges();
            }

            return RedirectToAction("Index","Home");
        }
        [HttpGet]
        public IActionResult Eliminar(int idEmpleado)
        {
          Empleado oEmpleado =_DBContext.Empleados.Include(c=>c.oCargo).Where(e=>e.IdEmpleado ==idEmpleado).FirstOrDefault();
            return View(oEmpleado);
        }
        [HttpPost]
        public IActionResult Eliminar(Empleado oEmpleado)
        {
            Empleado empleadoDB = _DBContext.Empleados.Find(oEmpleado.IdEmpleado);

            if (empleadoDB == null)
                return RedirectToAction("Index", "Home");

            _DBContext.Empleados.Remove(empleadoDB);
            _DBContext.SaveChanges();

            return RedirectToAction("Index", "Home"); // <-- redirigir, no View
        }
    }
}