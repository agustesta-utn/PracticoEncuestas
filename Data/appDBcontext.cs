using Microsoft.EntityFrameworkCore;
using PracticoParcial2.Models;

namespace PracticoParcial2.Data
{
    public class appDBcontext : DbContext
    {
        public appDBcontext(DbContextOptions<appDBcontext> options) : base(options)
        {
        }

        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Voto> Votos { get; set; }
    }
}
