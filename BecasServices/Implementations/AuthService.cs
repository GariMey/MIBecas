using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using BecasCore.Entities;
using BecasDTOs.Auth;
using BecasDTOs.Common;
using BecasInfrastructure.Data;
using BecasServices.Interfaces;

namespace BecasServices.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly SistemaBecasContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(SistemaBecasContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<ResponseDto<AuthResponseDto>> LoginAsync(LoginDto loginDto)
        {
            try
            {
                var usuario = await _context.UsuariosInternos
                    .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

                if (usuario == null)
                    return ResponseDto<AuthResponseDto>.Fail("Credenciales inválidas");

                if (!VerifyPasswordHash(loginDto.Password, usuario.PasswordHash, usuario.PasswordSalt))
                    return ResponseDto<AuthResponseDto>.Fail("Credenciales inválidas");

                var token = GenerateJwtToken(usuario);
                var expiration = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpirationInMinutes"]));

                var response = new AuthResponseDto
                {
                    Success = true,
                    Token = token,
                    Email = usuario.Email,
                    Nombre = usuario.Nombre,
                    Rol = usuario.Rol,
                    Expiration = expiration
                };

                return ResponseDto<AuthResponseDto>.Ok(response, "Login exitoso");
            }
            catch (Exception ex)
            {
                return ResponseDto<AuthResponseDto>.Fail($"Error: {ex.Message}");
            }
        }

        public async Task<ResponseDto<AuthResponseDto>> RegisterAsync(RegisterDto registerDto)
        {
            try
            {
                var existe = await _context.UsuariosInternos
                    .AnyAsync(u => u.Email == registerDto.Email);

                if (existe)
                    return ResponseDto<AuthResponseDto>.Fail("El email ya está registrado");

                CreatePasswordHash(registerDto.Password, out byte[] passwordHash, out byte[] passwordSalt);

                var usuario = new UsuarioInterno
                {
                    Id = Guid.NewGuid(),
                    Nombre = registerDto.Nombre,
                    Email = registerDto.Email,
                    Rol = registerDto.Rol,
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt
                };

                await _context.UsuariosInternos.AddAsync(usuario);
                await _context.SaveChangesAsync();

                var token = GenerateJwtToken(usuario);
                var expiration = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpirationInMinutes"]));

                var response = new AuthResponseDto
                {
                    Success = true,
                    Token = token,
                    Email = usuario.Email,
                    Nombre = usuario.Nombre,
                    Rol = usuario.Rol,
                    Expiration = expiration
                };

                return ResponseDto<AuthResponseDto>.Ok(response, "Usuario registrado exitosamente");
            }
            catch (Exception ex)
            {
                return ResponseDto<AuthResponseDto>.Fail($"Error: {ex.Message}");
            }
        }

        public async Task<ResponseDto<AuthResponseDto>> SetupAdminAsync()
        {
            try
            {
                var existe = await _context.UsuariosInternos.AnyAsync();
                if (existe)
                    return ResponseDto<AuthResponseDto>.Fail("Ya existen usuarios en el sistema");

                CreatePasswordHash("Admin123", out byte[] passwordHash, out byte[] passwordSalt);

                var admin = new UsuarioInterno
                {
                    Id = Guid.NewGuid(),
                    Nombre = "Administrador del Sistema",
                    Email = "admin@becas.sistema",
                    Rol = "administrador",
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt
                };

                await _context.UsuariosInternos.AddAsync(admin);
                await _context.SaveChangesAsync();

                var token = GenerateJwtToken(admin);
                var expiration = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpirationInMinutes"]));

                var response = new AuthResponseDto
                {
                    Success = true,
                    Token = token,
                    Email = admin.Email,
                    Nombre = admin.Nombre,
                    Rol = admin.Rol,
                    Expiration = expiration
                };

                return ResponseDto<AuthResponseDto>.Ok(response, "Administrador creado exitosamente");
            }
            catch (Exception ex)
            {
                return ResponseDto<AuthResponseDto>.Fail($"Error: {ex.Message}");
            }
        }

        private string GenerateJwtToken(UsuarioInterno usuario)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(ClaimTypes.Role, usuario.Rol)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured")));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiration = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpirationInMinutes"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiration,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using var hmac = new HMACSHA512();
            passwordSalt = hmac.Key;
            passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }

        private bool VerifyPasswordHash(string password, byte[]? passwordHash, byte[]? passwordSalt)
        {
            if (passwordHash == null || passwordSalt == null)
                return false;

            using var hmac = new HMACSHA512(passwordSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            return computedHash.SequenceEqual(passwordHash);
        }
    }
}