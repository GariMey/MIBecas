using Microsoft.EntityFrameworkCore;
using BecasCore.Entities;
using BecasCore.Enums;
using BecasInfrastructure.Data;

namespace BecasInfrastructure.Repositories
{
    public class SolicitudRepository : Repository<Solicitud>, ISolicitudRepository
    {
        public SolicitudRepository(SistemaBecasContext context) : base(context)
        {
        }

        // ✅ ESTE ES EL MÉTODO QUE FALTA - Agrégalo
        public override async Task<IEnumerable<Solicitud>> GetAllAsync()
        {
            return await _dbSet
                .Include(s => s.Estudiante)
                .Include(s => s.DatosAcademicos)
                .Include(s => s.DatosSocioeconomicos)
                .Include(s => s.DatosComplementarios)
                .OrderByDescending(s => s.FechaCreacion)
                .ToListAsync();
        }

        public async Task<IEnumerable<Solicitud>> GetSolicitudesByEstudianteAsync(Guid estudianteId)
        {
            return await _dbSet
                .Include(s => s.Estudiante)
                .Include(s => s.DatosAcademicos)
                .Include(s => s.DatosSocioeconomicos)
                .Where(s => s.EstudianteId == estudianteId)
                .OrderByDescending(s => s.FechaCreacion)
                .ToListAsync();
        }

        public async Task<IEnumerable<Solicitud>> GetSolicitudesByEstadoAsync(EstadoSolicitud estado)
        {
            return await _dbSet
                .Where(s => s.Estado == estado.ToString())
                .Include(s => s.Estudiante)
                .Include(s => s.DatosAcademicos)
                .Include(s => s.DatosSocioeconomicos)
                .OrderByDescending(s => s.FechaUltimaActualizacion)
                .ToListAsync();
        }

        public async Task<IEnumerable<Solicitud>> GetSolicitudesByPrioridadAsync(PrioridadSolicitud prioridad)
        {
            return await _dbSet
                .Where(s => s.Prioridad == (byte)prioridad)
                .Include(s => s.Estudiante)
                .Include(s => s.DatosAcademicos)
                .Include(s => s.DatosSocioeconomicos)
                .ToListAsync();
        }

        public async Task<Solicitud?> GetSolicitudWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .Include(s => s.Estudiante)
                .Include(s => s.DatosAcademicos)
                .Include(s => s.DatosSocioeconomicos)
                .Include(s => s.DatosComplementarios)
                .Include(s => s.Documentos)
                .Include(s => s.Expediente)
                .Include(s => s.HistorialEstados)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<int> GetCountByEstadoAsync(EstadoSolicitud estado)
        {
            return await _dbSet.CountAsync(s => s.Estado == estado.ToString());
        }
    }
}