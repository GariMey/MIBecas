using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BecasDTOs.Common;
using BecasDTOs.Estudiante;

namespace BecasServices.Interfaces
{
    public interface IEstudianteService
    {
        Task<ResponseDto<EstudianteDto>> GetByIdAsync(Guid id);
        Task<ResponseDto<EstudianteDto>> GetByCedulaAsync(string cedula);
        Task<ResponseDto<IEnumerable<EstudianteDto>>> GetAllAsync();
        Task<ResponseDto<EstudianteDto>> CreateAsync(CreateEstudianteDto createDto);
        Task<ResponseDto<EstudianteDto>> UpdateAsync(UpdateEstudianteDto updateDto);
        Task<ResponseDto<bool>> DeleteAsync(Guid id);
    }
}