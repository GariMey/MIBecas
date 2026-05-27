using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BecasDTOs.Common;
using BecasDTOs.Solicitud;

namespace BecasServices.Interfaces
{
    public interface ISolicitudService
    {
        Task<ResponseDto<SolicitudDto>> GetByIdAsync(Guid id);
        Task<ResponseDto<IEnumerable<SolicitudDto>>> GetAllAsync();
        Task<ResponseDto<IEnumerable<SolicitudDto>>> GetByEstudianteAsync(Guid estudianteId);
        Task<ResponseDto<IEnumerable<SolicitudDto>>> GetByEstadoAsync(string estado);
        Task<ResponseDto<SolicitudDto>> CreateAsync(CreateSolicitudDto createDto);
        Task<ResponseDto<SolicitudDto>> UpdateAsync(UpdateSolicitudDto updateDto);
        Task<ResponseDto<bool>> DeleteAsync(Guid id);
        Task<ResponseDto<SolicitudDto>> EnviarSolicitudAsync(Guid id);
        Task<ResponseDto<SolicitudDto>> ValidarSolicitudAsync(Guid id);
        Task<ResponseDto<Dictionary<string, int>>> GetEstadisticasAsync();
    }
}