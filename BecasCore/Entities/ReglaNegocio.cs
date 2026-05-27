using System;

namespace BecasCore.Entities
{
    public class ReglaNegocio
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string Condicion { get; set; } = string.Empty;
        public string Accion { get; set; } = string.Empty;
        public string EstadoResultado { get; set; } = string.Empty;
        public bool Activa { get; set; } = true;
        public int OrdenEvaluacion { get; set; } = 100;
        public Guid ModificadoPor { get; set; }
        public DateTime UltimaModificacion { get; set; }
    }
}