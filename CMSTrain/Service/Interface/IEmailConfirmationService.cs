using CMSTrain.Client.Models.Base;
using CMSTrain.Client.Service.Dependency;
using CMSTrain.Client.Models.Requests.Identity;

namespace CMSTrain.Client.Service.Interface;

public interface IEmailConfirmationService : ITransientService
{
    Task<ResponseDto<bool?>?> SelfRegistration(RegistrationEmailRequestDto request);
    
    Task<ResponseDto<bool?>?> ResetUserPassword(ResetUserPasswordRequestDto request);

    Task<ResponseDto<bool?>?> ForgotPassword(ForgotPasswordRequestDto request);
}