using Microsoft.EntityFrameworkCore;
using VitaliAPI.Models;

public class AppDbContext : DbContext
{
    public DbSet<Paciente> Pacientes { get; set; }
    public DbSet<Medico> Medicos { get; set; }
    public DbSet<CitaMedica> Citas { get; set; }
    public DbSet<HistorialClinico> Historiales { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}