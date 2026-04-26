using VitaliAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace VitaliAPI.Services
{
    public class PacienteService
    {
        private readonly AppDbContext _context;

        public PacienteService(AppDbContext context)
        {
            _context = context;
        }

        public List<Paciente> GetAll()
        {
            return _context.Pacientes.ToList();
        }

        public Paciente? GetByCedula(string cedula)
        {
            return _context.Pacientes
                .FirstOrDefault(p => p.Cedula == cedula);
        }

        public Paciente Add(Paciente paciente)
        {
            _context.Pacientes.Add(paciente);
            _context.SaveChanges();
            return paciente;
        }

        public void Update(int id, Paciente nuevo)
        {
            var paciente = _context.Pacientes.Find(id);

            if (paciente == null) return;

            if (!string.IsNullOrEmpty(nuevo.Nombre)) paciente.Nombre = nuevo.Nombre;
            if (!string.IsNullOrEmpty(nuevo.Cedula)) paciente.Cedula = nuevo.Cedula;
            if (!string.IsNullOrEmpty(nuevo.Genero)) paciente.Genero = nuevo.Genero;
            if (!string.IsNullOrEmpty(nuevo.Direccion)) paciente.Direccion = nuevo.Direccion;
            if (!string.IsNullOrEmpty(nuevo.Telefono)) paciente.Telefono = nuevo.Telefono;
            if (!string.IsNullOrEmpty(nuevo.Correo)) paciente.Correo = nuevo.Correo;
            if (!string.IsNullOrEmpty(nuevo.EstadoClinico)) paciente.EstadoClinico = nuevo.EstadoClinico;

            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var paciente = _context.Pacientes.Find(id);

            if (paciente != null)
            {
                _context.Pacientes.Remove(paciente);
                _context.SaveChanges();
            }
        }

       
    }
}