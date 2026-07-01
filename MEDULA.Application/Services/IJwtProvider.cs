using MEDULA.Application.Features.Auth.Login;
using MEDULA.Domain.Entities;

namespace MEDULA.Application.Services
{
    public interface IJwtProvider
    {
        Task<LoginCommandResponse> CreateToken(AppUser user);
    }
}
