using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using BecasCore.Entities;
using BecasCore.Enums;
using BecasDTOs.Common;
using BecasDTOs.Solicitud;
using BecasInfrastructure.Repositories;
using BecasServices.Interfaces;

namespace BecasServices.Implementations
{
    public class SolicitudService : ISolicitudService
    {
        private readonly ISolicitudRepository _solicitudRepository;
        private readonly IRepository<Estudiante> _estudianteRepository;
        private readonly IRepository<DatosAcademico> _datosAcademicosRepository;
        private readonly IRepository<DatosSocioeconomico> _datosSocioeconomicosRepository;
        private readonly IRepository<DatosComplementario> _datosComplementariosRepository;
        private readonly IRepository<HistorialEstado> _historialRepository;
        private readonly IMapper _mapper;

        public SolicitudService(
            ISolicitudRepository solicitudRepository,
            IRepository<Estudiante> estudianteRepository,
            IRepository<DatosAcademico> datosAcademicosRepository,
            IRepository<DatosSocioeconomico> datosSocioeconomicosRepository,
            IRepository<DatosComplementario> datosComplementariosRepository,
            IRepository<HistorialEstado> historialRepository,
            IMapper mapper)
        {
            _solicitudRepository = solicitudRepository;
            _estudianteRepository = estudianteRepository;
            _datosAcademicosRepository = datosAcademicosRepository;
            _datosSocioeconomicosRepository = datosSocioeconomicosRepository;
            _datosComplementariosRepository = datosComplementariosRepository;
            _historialRepository = historialRepository;
            _mapper = mapper;
        }

        public async Task<ResponseDto<SolicitudDto>> GetByIdAsync(Guid id)
        {
            try
            {
                var solicitud = await _solicitudRepository.GetSolicitudWithDetailsAsync(id);
                if (solicitud == null)
                    return ResponseDto<SolicitudDto>.Fail("Solicitud no encontrada");

                var dto = _mapper.Map<SolicitudDto>(solicitud);
                return ResponseDto<SolicitudDto>.Ok(dto);
            }
            catch (Exception ex)
            {
                return ResponseDto<SolicitudDto>.Fail($"Error: {ex.Message}");
            }
        }

        public async Task<ResponseDto<IEnumerable<SolicitudDto>>> GetAllAsync()
        {
            try
            {
                var solicitudes = await _solicitudRepository.GetAllAsync();
                var dtos = _mapper.Map<IEnumerable<SolicitudDto>>(solicitudes);
                return ResponseDto<IEnumerable<SolicitudDto>>.Ok(dtos);
            }
            catch (Exception ex)
            {
                return ResponseDto<IEnumerable<SolicitudDto>>.Fail($"Error: {ex.Message}");
            }
        }

        public async Task<ResponseDto<IEnumerable<SolicitudDto>>> GetByEstudianteAsync(Guid estudianteId)
        {
            try
            {
                var solicitudes = await _solicitudRepository.GetSolicitudesByEstudianteAsync(estudianteId);
                var dtos = _mapper.Map<IEnumerable<SolicitudDto>>(solicitudes);
                return ResponseDto<IEnumerable<SolicitudDto>>.Ok(dtos);
            }
            catch (Exception ex)
            {
                return ResponseDto<IEnumerable<SolicitudDto>>.Fail($"Error: {ex.Message}");
            }
        }

        public async Task<ResponseDto<IEnumerable<SolicitudDto>>> GetByEstadoAsync(string estado)
        {
            try
            {
                var estadoEnum = Enum.Parse<EstadoSolicitud>(estado);
                var solicitudes = await _solicitudRepository.GetSolicitudesByEstadoAsync(estadoEnum);
                var dtos = _mapper.Map<IEnumerable<SolicitudDto>>(solicitudes);
                return ResponseDto<IEnumerable<SolicitudDto>>.Ok(dtos);
            }
            catch (Exception ex)
            {
                return ResponseDto<IEnumerable<SolicitudDto>>.Fail($"Error: {ex.Message}");
            }
        }

        public async Task<ResponseDto<SolicitudDto>> CreateAsync(CreateSolicitudDto createDto)
        {
            try
            {
                var estudiante = await _estudianteRepository.GetByIdAsync(createDto.EstudianteId);
                if (estudiante == null)
                    return ResponseDto<SolicitudDto>.Fail("Estudiante no encontrado");

                var solicitud = new Solicitud
                {
                    Id = Guid.NewGuid(),
                    EstudianteId = createDto.EstudianteId,
                    Estado = "Borrador",
                    Prioridad = 0,
                    FechaCreacion = DateTime.UtcNow,
                    FechaUltimaActualizacion = DateTime.UtcNow
                };

                var created = await _solicitudRepository.AddAsync(solicitud);

                // Datos académicos
                if (createDto.DatosAcademicos != null)
                {
                    var datosAcademicos = new DatosAcademico
                    {
                        Id = Guid.NewGuid(),
                        SolicitudId = created.Id,
                        Carrera = createDto.DatosAcademicos.Carrera ?? "",
                        Sede = createDto.DatosAcademicos.Sede ?? "",
                        Facultad = createDto.DatosAcademicos.Facultad ?? "",
                        PromedioDeclarado = createDto.DatosAcademicos.PromedioDeclarado
                    };
                    await _datosAcademicosRepository.AddAsync(datosAcademicos);
                }

                // Datos socioeconómicos
                if (createDto.DatosSocioeconomicos != null)
                {
                    var datosSocioeconomicos = new DatosSocioeconomico
                    {
                        Id = Guid.NewGuid(),
                        SolicitudId = created.Id,
                        IngresoFamiliar = createDto.DatosSocioeconomicos.IngresoFamiliar,
                        NumDependientes = createDto.DatosSocioeconomicos.NumDependientes
                    };
                    await _datosSocioeconomicosRepository.AddAsync(datosSocioeconomicos);
                }

                // Datos complementarios
                var datosComplementarios = new DatosComplementario
                {
                    Id = Guid.NewGuid(),
                    SolicitudId = created.Id,
                    TipoDiscapacidad = "ninguna"
                };
                await _datosComplementariosRepository.AddAsync(datosComplementarios);

                // Historial
                var historial = new HistorialEstado
                {
                    Id = Guid.NewGuid(),
                    SolicitudId = created.Id,
                    EstadoNuevo = "Borrador",
                    FechaCambio = DateTime.UtcNow
                };
                await _historialRepository.AddAsync(historial);

                var result = await GetByIdAsync(created.Id);
                return result;
            }
            catch (Exception ex)
            {
                return ResponseDto<SolicitudDto>.Fail($"Error al crear: {ex.Message}");
            }
        }

        public async Task<ResponseDto<SolicitudDto>> UpdateAsync(UpdateSolicitudDto updateDto)
        {
            try
            {
                var solicitud = await _solicitudRepository.GetByIdAsync(updateDto.Id);
                if (solicitud == null)
                    return ResponseDto<SolicitudDto>.Fail("Solicitud no encontrada");

                var estadoAnterior = solicitud.Estado;

                solicitud.Estado = updateDto.Estado;
                solicitud.SubEstado = updateDto.SubEstado;
                solicitud.Prioridad = updateDto.Prioridad;
                solicitud.MotivoEstado = updateDto.MotivoEstado;
                solicitud.FechaUltimaActualizacion = DateTime.UtcNow;

                await _solicitudRepository.UpdateAsync(solicitud);

                if (estadoAnterior != solicitud.Estado)
                {
                    var historial = new HistorialEstado
                    {
                        Id = Guid.NewGuid(),
                        SolicitudId = solicitud.Id,
                        EstadoAnterior = estadoAnterior,
                        EstadoNuevo = solicitud.Estado,
                        Motivo = updateDto.MotivoEstado,
                        FechaCambio = DateTime.UtcNow
                    };
                    await _historialRepository.AddAsync(historial);
                }

                var result = await GetByIdAsync(solicitud.Id);
                return result;
            }
            catch (Exception ex)
            {
                return ResponseDto<SolicitudDto>.Fail($"Error al actualizar: {ex.Message}");
            }
        }

        public async Task<ResponseDto<bool>> DeleteAsync(Guid id)
        {
            try
            {
                var solicitud = await _solicitudRepository.GetByIdAsync(id);
                if (solicitud == null)
                    return ResponseDto<bool>.Fail("Solicitud no encontrada");

                await _solicitudRepository.DeleteAsync(solicitud);
                return ResponseDto<bool>.Ok(true, "Solicitud eliminada correctamente");
            }
            catch (Exception ex)
            {
                return ResponseDto<bool>.Fail($"Error al eliminar: {ex.Message}");
            }
        }

        public async Task<ResponseDto<SolicitudDto>> EnviarSolicitudAsync(Guid id)
        {
            try
            {
                var solicitud = await _solicitudRepository.GetByIdAsync(id);
                if (solicitud == null)
                    return ResponseDto<SolicitudDto>.Fail("Solicitud no encontrada");

                if (solicitud.Estado != "Borrador")
                    return ResponseDto<SolicitudDto>.Fail("Solo se pueden enviar solicitudes en estado Borrador");

                solicitud.Estado = "Enviada";
                solicitud.FechaEnvio = DateTime.UtcNow;
                solicitud.FechaUltimaActualizacion = DateTime.UtcNow;

                await _solicitudRepository.UpdateAsync(solicitud);

                var result = await GetByIdAsync(solicitud.Id);
                return result;
            }
            catch (Exception ex)
            {
                return ResponseDto<SolicitudDto>.Fail($"Error al enviar: {ex.Message}");
            }
        }

        public async Task<ResponseDto<SolicitudDto>> ValidarSolicitudAsync(Guid id)
        {
            try
            {
                var solicitud = await _solicitudRepository.GetSolicitudWithDetailsAsync(id);
                if (solicitud == null)
                    return ResponseDto<SolicitudDto>.Fail("Solicitud no encontrada");

                if (solicitud.Estado != "Enviada")
                    return ResponseDto<SolicitudDto>.Fail("Solo se pueden validar solicitudes enviadas");

                var esElegible = true;
                var motivo = string.Empty;

                var promedio = solicitud.DatosAcademicos?.PromedioDeclarado ?? 0;
                if (promedio < 80)
                {
                    esElegible = false;
                    motivo = "Promedio académico inferior al mínimo requerido (80)";
                }

                var ingresoPerCapita = 0m;
                if (solicitud.DatosSocioeconomicos != null)
                {
                    var dependientes = solicitud.DatosSocioeconomicos.NumDependientes;
                    ingresoPerCapita = dependientes > 0
                        ? solicitud.DatosSocioeconomicos.IngresoFamiliar / dependientes
                        : solicitud.DatosSocioeconomicos.IngresoFamiliar;
                }

                if (ingresoPerCapita > 150000 && ingresoPerCapita > 0)
                {
                    esElegible = false;
                    motivo = $"Ingreso per cápita ({ingresoPerCapita:C}) superior al umbral (₡150,000)";
                }

                solicitud.Estado = esElegible ? "Elegible" : "Rechazado";
                solicitud.MotivoEstado = motivo;
                solicitud.FechaUltimaActualizacion = DateTime.UtcNow;

                await _solicitudRepository.UpdateAsync(solicitud);

                var result = await GetByIdAsync(solicitud.Id);
                return result;
            }
            catch (Exception ex)
            {
                return ResponseDto<SolicitudDto>.Fail($"Error al validar: {ex.Message}");
            }
        }

        public async Task<ResponseDto<Dictionary<string, int>>> GetEstadisticasAsync()
        {
            try
            {
                var estadisticas = new Dictionary<string, int>
                {
                    ["Borrador"] = await _solicitudRepository.GetCountByEstadoAsync(EstadoSolicitud.Borrador),
                    ["Enviada"] = await _solicitudRepository.GetCountByEstadoAsync(EstadoSolicitud.Enviada),
                    ["EnValidacion"] = await _solicitudRepository.GetCountByEstadoAsync(EstadoSolicitud.EnValidacion),
                    ["Elegible"] = await _solicitudRepository.GetCountByEstadoAsync(EstadoSolicitud.Elegible),
                    ["Rechazado"] = await _solicitudRepository.GetCountByEstadoAsync(EstadoSolicitud.Rechazado),
                    ["RequiereSubsanacion"] = await _solicitudRepository.GetCountByEstadoAsync(EstadoSolicitud.RequiereSubsanacion)
                };

                return ResponseDto<Dictionary<string, int>>.Ok(estadisticas);
            }
            catch (Exception ex)
            {
                return ResponseDto<Dictionary<string, int>>.Fail($"Error: {ex.Message}");
            }
        }
    }
}