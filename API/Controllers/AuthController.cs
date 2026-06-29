using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EsperaGo.Infrastructure.Repositories.Usuarios;
using EsperaGo.Modules.Usuarios.Domain.ValueObjects;
using EsperaGo.Modules.Usuarios.Domain.Aggregates;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IConfiguration _configuration;

    public AuthController(IUsuarioRepository usuarioRepository, IConfiguration configuration)
    {
        _usuarioRepository = usuarioRepository;
        _configuration = configuration;
    }

    public record LoginRequest(string Email, string Password);
    public record RegisterRequest(string Nombre, string Email, string Password, string Rol);
    public record AuthResponse(string Token, string Nombre, string Email, string Rol);

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var usuarios = await _usuarioRepository.ObtenerTodosAsync(null);
        var usuario = usuarios.FirstOrDefault(u => u.Email.Valor.ToLower() == request.Email.ToLower());

        if (usuario == null || !BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash))
            return Unauthorized(new { message = "Credenciales inválidas" });

        if (!usuario.Activo)
            return Unauthorized(new { message = "Usuario desactivado" });

        var token = GenerateToken(usuario);
        return Ok(new AuthResponse(token, usuario.Nombre, usuario.Email.Valor, usuario.Rol));
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        var usuarios = await _usuarioRepository.ObtenerTodosAsync(null);
        if (usuarios.Any(u => u.Email.Valor.ToLower() == request.Email.ToLower()))
            return Conflict(new { message = "El email ya está registrado" });

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var usuario = new Usuario(request.Nombre, new Email(request.Email), request.Rol, passwordHash);
        await _usuarioRepository.AgregarAsync(usuario);

        var token = GenerateToken(usuario);
        return Ok(new AuthResponse(token, usuario.Nombre, usuario.Email.Valor, usuario.Rol));
    }

    private string GenerateToken(Usuario usuario)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nombre),
            new Claim(ClaimTypes.Email, usuario.Email.Valor),
            new Claim(ClaimTypes.Role, usuario.Rol)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                double.Parse(_configuration["Jwt:ExpireMinutes"] ?? "120")),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
