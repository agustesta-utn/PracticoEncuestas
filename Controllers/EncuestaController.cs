using Microsoft.AspNetCore.Mvc;
using PracticoParcial2.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using PracticoParcial2.Data;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace PracticoParcial2.Controllers
{
    public class EncuestaController : Controller
    {
        public readonly appDBcontext _context;

        public EncuestaController(appDBcontext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var votos = _context.Votos.ToList();

            ViewBag.Martes = votos.Count(v => v.DiaSeleccionado == "Martes");
            ViewBag.Miercoles = votos.Count(v => v.DiaSeleccionado == "Miercoles");

            return View();
        }

        //GET
        public IActionResult Votar()
        {
            return View(new VotoViewModel());
        }

        //POST
        [HttpPost]
        public IActionResult Votar(VotoViewModel model)
        {
            if(!ModelState.IsValid)
                return View(model);

            //Validar que el legajo no haya votado antes
            bool yaVoto = _context.Votos.Include(v => v.Alumno).Any(v => v.Alumno.Legajo == model.Legajo);

            if (yaVoto)
            {
                ModelState.AddModelError("", "Este alumno yta voto.");
                return View(model);
            }

            //Buscar o Crear el alumno
            var alumno = _context.Alumnos.FirstOrDefault(a => a.Legajo == model.Legajo);

            if (alumno == null)
            {
                alumno = new Alumno
                {
                    Legajo = model.Legajo,
                    Nombre = model.Nombre
                };

                _context.Alumnos.Add(alumno);
                _context.SaveChanges();
            }

            var voto = new Voto
            {
                AlumnoID = alumno.ID,
                DiaSeleccionado = model.DiaSeleccionado
            };

            _context.Votos.Add(voto);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Detalle()
        {
            var lista = _context.Votos.Include(v => v.Alumno).OrderBy(v => v.Alumno.Nombre).ToList();

            return View(lista);
        }
    }
}
