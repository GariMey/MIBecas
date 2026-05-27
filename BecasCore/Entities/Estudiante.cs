using System;
using System.Collections.Generic;

namespace BecasCore.Entities
{
    public class Estudiante
    {
        public Guid Id { get; set; }
        public string Cedula { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public string? EstadoCivil { get; set; }
        public DateTime FechaCreacion { get; set; }

        public virtual ICollection<Solicitud> Solicitudes { get; set; } = new List<Solicitud>();
    }
}