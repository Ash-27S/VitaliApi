using VitaliAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace VitaliAPI.Services
{
    public class HistorialClinicoService
    {
        private readonly AppDbContext _context;

        public HistorialClinicoService(AppDbContext context)
        {
            _context = context;
        }

        public List<HistorialClinico> GetAll()
        {
            return _context.Historiales.ToList();
        }

        public HistorialClinico? GetById(int id)
        {
            return _context.Historiales.Find(id);
        }

        public HistorialClinico Add(HistorialClinico historial)
        {
            _context.Historiales.Add(historial);
            _context.SaveChanges();
            return historial;
        }

        public void Update(int id, HistorialClinico nuevo)
        {
            var h = _context.Historiales.Find(id);
            if (h == null) return;

            if (!string.IsNullOrEmpty(nuevo.Diagnostico)) h.Diagnostico = nuevo.Diagnostico;
            if (!string.IsNullOrEmpty(nuevo.Tratamiento)) h.Tratamiento = nuevo.Tratamiento;

            _context.SaveChanges();
        }
    }
}