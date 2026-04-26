using VitaliAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace VitaliAPI.Services
{
    public class MedicoService
    {
        private readonly AppDbContext _context;

        public MedicoService(AppDbContext context)
        {
            _context = context;
        }

        public List<Medico> GetAll()
        {
            return _context.Medicos.ToList();
        }

        public Medico? GetById(int id)
        {
            return _context.Medicos.Find(id);
        }

        public Medico Add(Medico medico)
        {
            _context.Medicos.Add(medico);
            _context.SaveChanges();
            return medico;
        }

        public void Update(int id, Medico nuevo)
        {
            var m = _context.Medicos.Find(id);
            if (m == null) return;

            if (!string.IsNullOrEmpty(nuevo.Nombre)) m.Nombre = nuevo.Nombre;
            if (!string.IsNullOrEmpty(nuevo.CedulaProfesional)) m.CedulaProfesional = nuevo.CedulaProfesional;
            if (!string.IsNullOrEmpty(nuevo.Especialidad)) m.Especialidad = nuevo.Especialidad;
            if (!string.IsNullOrEmpty(nuevo.Telefono)) m.Telefono = nuevo.Telefono;
            if (!string.IsNullOrEmpty(nuevo.Correo)) m.Correo = nuevo.Correo;
            if (!string.IsNullOrEmpty(nuevo.HorarioConsulta)) m.HorarioConsulta = nuevo.HorarioConsulta;
            if (!string.IsNullOrEmpty(nuevo.Estado)) m.Estado = nuevo.Estado;

            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var m = _context.Medicos.Find(id);
            if (m != null)
            {
                _context.Medicos.Remove(m);
                _context.SaveChanges();

            }

        }
    }
}