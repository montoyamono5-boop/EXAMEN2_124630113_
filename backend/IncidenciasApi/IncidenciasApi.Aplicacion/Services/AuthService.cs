using IncidenciasApi.Aplicacion.DTOs;
using IncidenciasApi.Aplicacion.Interfaces;
using IncidenciasApi.Dominio.Exceptions;

namespace IncidenciasApi.Aplicacion.Services
{
    public class AuthService : IAuthService
    {
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(IJwtTokenGenerator jwtTokenGenerator)
        {
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = request.Usuario.Trim().ToLowerInvariant();

            if ((user != "admin" && user != "tecnico") || request.Password != "1234")
            {
                throw new UnauthorizedDomainException("Usuario o contraseña incorrectos.");
            }

            var (token, expiracion) = _jwtTokenGenerator.GenerateToken(user);

            return Task.FromResult(new LoginResponseDto
            {
                Token = token,
                TipoToken = "Bearer",
                ExpiraEn = expiracion,
                Usuario = user
            });
        }
    }
}
