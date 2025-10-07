
using AutoMapper;
using MediaUploadApp.Api.DTOs.AuthDto;
using MediaUploadApp.Data.Models.Auth;

namespace MediaUploadApp.Api.DTOs
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            
            /* -------------------- Auth / User -------------------- */

            // Mapping #1: Entity -> DTO (for API responses)
            // Maps User entity (from database) to UserResponseDto (sent back to client).
            CreateMap<User, DtoResponseMessage>();

            // Mapping #2: DTO -> Entity (for Register)
            // Maps RegisterRequestDto (data provided by client when registering) to User entity.
            // PasswordHash is ignored because password is hashed in AuthService, not mapped directly.
            CreateMap<RegisterRequestDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());

            // Mapping #3: DTO -> Entity (for Login)
            // Maps LoginRequestDto (username + password input) to User entity for validation.
            // Again, PasswordHash is ignored.
            CreateMap<LoginRequestDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());

            //  UpdateUserDto → User mapping:
            // CreateMap<UpdateUserDto, User>()
            //    .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
        
        }
    }
}