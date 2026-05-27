using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using BecasCore.Entities;
using BecasDTOs.Common;
using BecasDTOs.Estudiante;
using BecasInfrastructure.Repositories;
using BecasServices.Interfaces;

namespace BecasServices.Implementations
{
    public class EstudianteService : IEstudianteService
    {
        private readonly IRepository<Estudiante> _estudianteRepository;
        private readonly IMapper _mapper;

        public EstudianteService(IRepository<Estudiante> estudianteRepository, IMapper mapper)
        {
            _estudianteRepository = estudianteRepository;
            _mapper = mapper;
        }

        public async Task<ResponseDto<EstudianteDto>> GetByIdAsync(Guid id)
        {
            try
            {
                var estudiante = await _estudianteRepository.GetByIdAsync(id);
                if (estudiante == null)
                    return ResponseDto<EstudianteDto>.Fail("Estudiante no encontrado");

                var dto = _mapper.Map<EstudianteDto>(estudiante);
                return ResponseDto<EstudianteDto>.Ok(dto);
            }
            catch (Exception ex)
            {
                return ResponseDto<EstudianteDto>.Fail($"Error: {ex.Message}");
            }
        }

        public async Task<ResponseDto<EstudianteDto>> GetByCedulaAsync(string cedula)
        {
            try
            {
                var estudiantes = await _estudianteRepository.FindAsync(e => e.Cedula == cedula);
                var estudiante = estudiantes.FirstOrDefault();

                if (estudiante == null)
                    return ResponseDto<EstudianteDto>.Fail("Estudiante no encontrado");

                var dto = _mapper.Map<EstudianteDto>(estudiante);
                return ResponseDto<EstudianteDto>.Ok(dto);
            }
            catch (Exception ex)
            {
                return ResponseDto<EstudianteDto>.Fail($"Error: {ex.Message}");
            }
        }

        public async Task<ResponseDto<IEnumerable<EstudianteDto>>> GetAllAsync()
        {
            try
            {
                var estudiantes = await _estudianteRepository.GetAllAsync();
                var dtos = _mapper.Map<IEnumerable<EstudianteDto>>(estudiantes);
                return ResponseDto<IEnumerable<EstudianteDto>>.Ok(dtos);
            }
            catch (Exception ex)
            {
                return ResponseDto<IEnumerable<EstudianteDto>>.Fail($"Error: {ex.Message}");
            }
        }

        public async Task<ResponseDto<EstudianteDto>> CreateAsync(CreateEstudianteDto createDto)
        {
            try
            {
                // Verificar si ya existe
                var existe = await _estudianteRepository.ExistsAsync(e => e.Cedula == createDto.Cedula || e.Email == createDto.Email);
                if (existe)
                    return ResponseDto<EstudianteDto>.Fail("Ya existe un estudiante con esa cédula o email");

                var estudiante = _mapper.Map<Estudiante>(createDto);
                estudiante.Id = Guid.NewGuid();
                estudiante.FechaCreacion = DateTime.UtcNow;

                var created = await _estudianteRepository.AddAsync(estudiante);
                var dto = _mapper.Map<EstudianteDto>(created);

                return ResponseDto<EstudianteDto>.Ok(dto, "Estudiante creado correctamente");
            }
            catch (Exception ex)
            {
                return ResponseDto<EstudianteDto>.Fail($"Error al crear: {ex.Message}");
            }
        }

        public async Task<ResponseDto<EstudianteDto>> UpdateAsync(UpdateEstudianteDto updateDto)
        {
            try
            {
                var estudiante = await _estudianteRepository.GetByIdAsync(updateDto.Id);
                if (estudiante == null)
                    return ResponseDto<EstudianteDto>.Fail("Estudiante no encontrado");

                _mapper.Map(updateDto, estudiante);
                await _estudianteRepository.UpdateAsync(estudiante);

                var dto = _mapper.Map<EstudianteDto>(estudiante);
                return ResponseDto<EstudianteDto>.Ok(dto, "Estudiante actualizado correctamente");
            }
            catch (Exception ex)
            {
                return ResponseDto<EstudianteDto>.Fail($"Error al actualizar: {ex.Message}");
            }
        }

        public async Task<ResponseDto<bool>> DeleteAsync(Guid id)
        {
            try
            {
                var estudiante = await _estudianteRepository.GetByIdAsync(id);
                if (estudiante == null)
                    return ResponseDto<bool>.Fail("Estudiante no encontrado");

                await _estudianteRepository.DeleteAsync(estudiante);
                return ResponseDto<bool>.Ok(true, "Estudiante eliminado correctamente");
            }
            catch (Exception ex)
            {
                return ResponseDto<bool>.Fail($"Error al eliminar: {ex.Message}");
            }
        }
    }
}