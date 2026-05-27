using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BecasCore.Entities
{
    [Table("USUARIO_INTERNO")]
    public class UsuarioInterno
    {
        [Column("id")]
        public Guid Id { get; set; }

        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("rol")]
        public string Rol { get; set; } = string.Empty;

        [Column("activo")]
        public bool Activo { get; set; } = true;

        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; }

        [Column("password_hash")]
        public byte[]? PasswordHash { get; set; }

        [Column("password_salt")]
        public byte[]? PasswordSalt { get; set; }

        public virtual ICollection<HistorialEstado>? HistorialEstados { get; set; }
    }
}