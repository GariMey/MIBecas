using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using BecasDTOs.Solicitud;
using BecasServices.Interfaces;

namespace BecasAPI.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SolicitudesController : ControllerBase
    {
        private readonly ISolicitudService _solicitudService;

        public SolicitudesController(ISolicitudService solicitudService)
        {
            _solicitudService = solicitudService;
        }


        [HttpGet("publico")]
        [AllowAnonymous]  // ← Esto permite acceso sin autenticación
        public async Task<IActionResult> GetAllPublic()
        {
            var result = await _solicitudService.GetAllAsync();
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _solicitudService.GetAllAsync();
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _solicitudService.GetByIdAsync(id);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [HttpGet("estudiante/{estudianteId}")]
        public async Task<IActionResult> GetByEstudiante(Guid estudianteId)
        {
            var result = await _solicitudService.GetByEstudianteAsync(estudianteId);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("estado/{estado}")]
        public async Task<IActionResult> GetByEstado(string estado)
        {
            var result = await _solicitudService.GetByEstadoAsync(estado);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("estadisticas")]
        public async Task<IActionResult> GetEstadisticas()
        {
            var result = await _solicitudService.GetEstadisticasAsync();
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSolicitudDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _solicitudService.CreateAsync(createDto);
            if (!result.Success)
                return BadRequest(result);
            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateSolicitudDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _solicitudService.UpdateAsync(updateDto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("{id}/enviar")]
        public async Task<IActionResult> Enviar(Guid id)
        {
            var result = await _solicitudService.EnviarSolicitudAsync(id);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("{id}/validar")]
        public async Task<IActionResult> Validar(Guid id)
        {
            var result = await _solicitudService.ValidarSolicitudAsync(id);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _solicitudService.DeleteAsync(id);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }
    }
}