using System;

namespace BecasCore.Entities
{
    public class DatosComplementario
    {
        public Guid Id { get; set; }
        public Guid SolicitudId { get; set; }
        public string? ActividadesExtracurriculares { get; set; }
        public string? CondicionesMedicas { get; set; }
        public string TipoDiscapacidad { get; set; } = "ninguna";
        public string? Meritos { get; set; }

        public virtual Solicitud? Solicitud { get; set; }
    }
}