
using System;

namespace BecasCore.Entities
{
    public class DatosSocioeconomico
    {
        public Guid Id { get; set; }
        public Guid SolicitudId { get; set; }
        public decimal IngresoFamiliar { get; set; }
        public byte NumDependientes { get; set; }
        public string? TipoVivienda { get; set; }
        public decimal? GastosMensuales { get; set; }
        public string? SituacionLaboral { get; set; }
        public byte? NivelSocioeconomico { get; set; }

        // ✅ Propiedad calculada (solo getter)
        public decimal IngresoPerCapita
        {
            get
            {
                if (NumDependientes <= 0)
                    return IngresoFamiliar;
                return IngresoFamiliar / NumDependientes;
            }
        }

        public virtual Solicitud? Solicitud { get; set; }
    }
}