using VitaliAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace VitaliAPI.Services
{
    public class CitaMedicaService
    {
        private readonly AppDbContext _context;

        public CitaMedicaService(AppDbContext context)
        {
            _context = context;
        }

        public List<CitaMedica> GetAll()
        {
            return _context.Citas.ToList();
        }

        public CitaMedica? GetById(int id)
        {
            return _context.Citas.Find(id);
        }

        public CitaMedica Add(CitaMedica cita)
        {
            _context.Citas.Add(cita);
            _context.SaveChanges();
            return cita;
        }

        public void Update(int id, CitaMedica nuevo)
        {
            var c = _context.Citas.Find(id);
            if (c == null) return;

            if (nuevo.IdPaciente != 0) c.IdPaciente = nuevo.IdPaciente;
            if (nuevo.IdMedico != 0) c.IdMedico = nuevo.IdMedico;
            if (nuevo.Fecha != default) c.Fecha = nuevo.Fecha;
            if (!string.IsNullOrEmpty(nuevo.Hora)) c.Hora = nuevo.Hora;
            if (!string.IsNullOrEmpty(nuevo.Especialidad)) c.Especialidad = nuevo.Especialidad;
            if (!string.IsNullOrEmpty(nuevo.Estado)) c.Estado = nuevo.Estado;

            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var c = _context.Citas.Find(id);
            if (c != null)
            {
                _context.Citas.Remove(c);
                _context.SaveChanges();
            }
        }
    }
}