using Microsoft.EntityFrameworkCore;
using BecasCore.Entities;

namespace BecasInfrastructure.Data
{
    public class SistemaBecasContext : DbContext
    {
        public SistemaBecasContext(DbContextOptions<SistemaBecasContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<UsuarioInterno> UsuariosInternos { get; set; }
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Solicitud> Solicitudes { get; set; }
        public DbSet<DatosAcademico> DatosAcademicos { get; set; }
        public DbSet<DatosSocioeconomico> DatosSocioeconomicos { get; set; }
        public DbSet<DatosComplementario> DatosComplementarios { get; set; }
        public DbSet<Documento> Documentos { get; set; }
        public DbSet<Expediente> Expedientes { get; set; }
        public DbSet<HistorialEstado> HistorialEstados { get; set; }
        public DbSet<ReglaNegocio> ReglasNegocio { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }
        public DbSet<Subsanacion> Subsanaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =============================================
            // MAPEO EXPLÍCITO DE TABLAS (NOMBRES EN MAYÚSCULAS)
            // =============================================

            // UsuarioInterno → USUARIO_INTERNO
            modelBuilder.Entity<UsuarioInterno>().ToTable("USUARIO_INTERNO");
            modelBuilder.Entity<UsuarioInterno>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<UsuarioInterno>().Property(e => e.Nombre).HasColumnName("nombre");
            modelBuilder.Entity<UsuarioInterno>().Property(e => e.Email).HasColumnName("email");
            modelBuilder.Entity<UsuarioInterno>().Property(e => e.Rol).HasColumnName("rol");
            modelBuilder.Entity<UsuarioInterno>().Property(e => e.Activo).HasColumnName("activo");
            modelBuilder.Entity<UsuarioInterno>().Property(e => e.FechaCreacion).HasColumnName("fecha_creacion");
            modelBuilder.Entity<UsuarioInterno>().Property(e => e.PasswordHash).HasColumnName("password_hash");
            modelBuilder.Entity<UsuarioInterno>().Property(e => e.PasswordSalt).HasColumnName("password_salt");

            // Estudiante → ESTUDIANTE
            modelBuilder.Entity<Estudiante>().ToTable("ESTUDIANTE");
            modelBuilder.Entity<Estudiante>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<Estudiante>().Property(e => e.Cedula).HasColumnName("cedula");
            modelBuilder.Entity<Estudiante>().Property(e => e.Nombre).HasColumnName("nombre");
            modelBuilder.Entity<Estudiante>().Property(e => e.Apellidos).HasColumnName("apellidos");
            modelBuilder.Entity<Estudiante>().Property(e => e.Email).HasColumnName("email");
            modelBuilder.Entity<Estudiante>().Property(e => e.Telefono).HasColumnName("telefono");
            modelBuilder.Entity<Estudiante>().Property(e => e.Direccion).HasColumnName("direccion");
            modelBuilder.Entity<Estudiante>().Property(e => e.EstadoCivil).HasColumnName("estado_civil");
            modelBuilder.Entity<Estudiante>().Property(e => e.FechaCreacion).HasColumnName("fecha_creacion");

            // Solicitud → SOLICITUD
            modelBuilder.Entity<Solicitud>().ToTable("SOLICITUD");
            modelBuilder.Entity<Solicitud>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<Solicitud>().Property(e => e.EstudianteId).HasColumnName("estudiante_id");
            modelBuilder.Entity<Solicitud>().Property(e => e.Estado).HasColumnName("estado");
            modelBuilder.Entity<Solicitud>().Property(e => e.SubEstado).HasColumnName("sub_estado");
            modelBuilder.Entity<Solicitud>().Property(e => e.Prioridad).HasColumnName("prioridad");
            modelBuilder.Entity<Solicitud>().Property(e => e.MotivoEstado).HasColumnName("motivo_estado");
            modelBuilder.Entity<Solicitud>().Property(e => e.FirmaDigital).HasColumnName("firma_digital");
            modelBuilder.Entity<Solicitud>().Property(e => e.FechaFirma).HasColumnName("fecha_firma");
            modelBuilder.Entity<Solicitud>().Property(e => e.FechaEnvio).HasColumnName("fecha_envio");
            modelBuilder.Entity<Solicitud>().Property(e => e.FechaUltimaActualizacion).HasColumnName("fecha_ultima_actualizacion");
            modelBuilder.Entity<Solicitud>().Property(e => e.FechaCreacion).HasColumnName("fecha_creacion");

            // DatosAcademico → DATOS_ACADEMICOS
            modelBuilder.Entity<DatosAcademico>().ToTable("DATOS_ACADEMICOS");
            modelBuilder.Entity<DatosAcademico>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<DatosAcademico>().Property(e => e.SolicitudId).HasColumnName("solicitud_id");
            modelBuilder.Entity<DatosAcademico>().Property(e => e.Carrera).HasColumnName("carrera");
            modelBuilder.Entity<DatosAcademico>().Property(e => e.Sede).HasColumnName("sede");
            modelBuilder.Entity<DatosAcademico>().Property(e => e.Facultad).HasColumnName("facultad");
            modelBuilder.Entity<DatosAcademico>().Property(e => e.PromedioDeclarado).HasColumnName("promedio_declarado");
            modelBuilder.Entity<DatosAcademico>().Property(e => e.PromedioErp).HasColumnName("promedio_erp");
            modelBuilder.Entity<DatosAcademico>().Property(e => e.CreditosAprobados).HasColumnName("creditos_aprobados");
            modelBuilder.Entity<DatosAcademico>().Property(e => e.EstadoAcademico).HasColumnName("estado_academico");
            modelBuilder.Entity<DatosAcademico>().Property(e => e.DiscrepanciaPromedio).HasColumnName("discrepancia_promedio");
            modelBuilder.Entity<DatosAcademico>().Property(e => e.FechaConsultaErp).HasColumnName("fecha_consulta_erp");
            modelBuilder.Entity<DatosAcademico>().Property(e => e.IntentosErp).HasColumnName("intentos_erp");

            // DatosSocioeconomico → DATOS_SOCIOECONOMICOS
            modelBuilder.Entity<DatosSocioeconomico>().ToTable("DATOS_SOCIOECONOMICOS");
            modelBuilder.Entity<DatosSocioeconomico>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<DatosSocioeconomico>().Property(e => e.SolicitudId).HasColumnName("solicitud_id");
            modelBuilder.Entity<DatosSocioeconomico>().Property(e => e.IngresoFamiliar).HasColumnName("ingreso_familiar");
            modelBuilder.Entity<DatosSocioeconomico>().Property(e => e.NumDependientes).HasColumnName("num_dependientes");
            modelBuilder.Entity<DatosSocioeconomico>().Property(e => e.TipoVivienda).HasColumnName("tipo_vivienda");
            modelBuilder.Entity<DatosSocioeconomico>().Property(e => e.GastosMensuales).HasColumnName("gastos_mensuales");
            modelBuilder.Entity<DatosSocioeconomico>().Property(e => e.SituacionLaboral).HasColumnName("situacion_laboral");
            modelBuilder.Entity<DatosSocioeconomico>().Property(e => e.NivelSocioeconomico).HasColumnName("nivel_socioeconomico");

            // DatosComplementario → DATOS_COMPLEMENTARIOS
            modelBuilder.Entity<DatosComplementario>().ToTable("DATOS_COMPLEMENTARIOS");
            modelBuilder.Entity<DatosComplementario>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<DatosComplementario>().Property(e => e.SolicitudId).HasColumnName("solicitud_id");
            modelBuilder.Entity<DatosComplementario>().Property(e => e.TipoDiscapacidad).HasColumnName("tipo_discapacidad");

            // Documento → DOCUMENTO
            modelBuilder.Entity<Documento>().ToTable("DOCUMENTO");
            modelBuilder.Entity<Documento>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<Documento>().Property(e => e.SolicitudId).HasColumnName("solicitud_id");
            modelBuilder.Entity<Documento>().Property(e => e.TipoDocumento).HasColumnName("tipo_documento");
            modelBuilder.Entity<Documento>().Property(e => e.NombreArchivo).HasColumnName("nombre_archivo");
            modelBuilder.Entity<Documento>().Property(e => e.Estado).HasColumnName("estado");

            // Expediente → EXPEDIENTE
            modelBuilder.Entity<Expediente>().ToTable("EXPEDIENTE");
            modelBuilder.Entity<Expediente>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<Expediente>().Property(e => e.SolicitudId).HasColumnName("solicitud_id");
            modelBuilder.Entity<Expediente>().Property(e => e.Validado).HasColumnName("validado");

            // HistorialEstado → HISTORIAL_ESTADOS
            modelBuilder.Entity<HistorialEstado>().ToTable("HISTORIAL_ESTADOS");
            modelBuilder.Entity<HistorialEstado>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<HistorialEstado>().Property(e => e.SolicitudId).HasColumnName("solicitud_id");
            modelBuilder.Entity<HistorialEstado>().Property(e => e.EstadoAnterior).HasColumnName("estado_anterior");
            modelBuilder.Entity<HistorialEstado>().Property(e => e.EstadoNuevo).HasColumnName("estado_nuevo");
            modelBuilder.Entity<HistorialEstado>().Property(e => e.FechaCambio).HasColumnName("fecha_cambio");

            // =============================================
            // CONFIGURACIONES ADICIONALES
            // =============================================

            // Precisión para decimales
            modelBuilder.Entity<DatosAcademico>()
                .Property(d => d.PromedioDeclarado)
                .HasPrecision(5, 2);

            modelBuilder.Entity<DatosAcademico>()
                .Property(d => d.PromedioErp)
                .HasPrecision(5, 2);

            modelBuilder.Entity<DatosSocioeconomico>()
                .Property(d => d.IngresoFamiliar)
                .HasPrecision(12, 2);
        }
    }
}