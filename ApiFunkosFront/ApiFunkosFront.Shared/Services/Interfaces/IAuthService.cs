using ApiFunkosFront.Dto.Auth;
using ApiFunkosFront.Errors;
using CSharpFunctionalExtensions;

namespace ApiFunkosFront.Services.Interfaces;

public interface IAuthService {
    Task<Result<LoginResponseDto, DomainErrors>> Login(LoginDto dto);
}