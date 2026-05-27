using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BecasCore.Entities;
using BecasCore.Enums;

namespace BecasInfrastructure.Repositories
{
    public interface ISolicitudRepository : IRepository<Solicitud>
    {
        Task<IEnumerable<Solicitud>> GetSolicitudesByEstudianteAsync(Guid estudianteId);
        Task<IEnumerable<Solicitud>> GetSolicitudesByEstadoAsync(EstadoSolicitud estado);
        Task<IEnumerable<Solicitud>> GetSolicitudesByPrioridadAsync(PrioridadSolicitud prioridad);
        Task<Solicitud?> GetSolicitudWithDetailsAsync(Guid id);
        Task<int> GetCountByEstadoAsync(EstadoSolicitud estado);
    }
}