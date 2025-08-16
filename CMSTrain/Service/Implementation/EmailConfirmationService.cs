using System.Text.Json;
using CMSTrain.Client.Models.Base;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Models.Requests.Identity;
using CMSTrain.Client.Service.Base;
using CMSTrain.Client.Service.Interface;

namespace CMSTrain.Client.Service.Implementation;

public class EmailConfirmationService(IBaseService baseService) : IEmailConfirmationService
{
    public async Task<ResponseDto<bool?>?> SelfRegistration(RegistrationEmailRequestDto request)
    {
        var jsonRequest = JsonSerializer.Serialize(request);

        var content = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");
        
        var response = await baseService.PostAsync<bool?>(ApiEndpoints.EmailConfirmation.SelfRegistration, content);
        
        return response;
    }

    public async Task<ResponseDto<bool?>?> ResetUserPassword(ResetUserPasswordRequestDto request)
    {
        var jsonRequest = JsonSerializer.Serialize(request);

        var content = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");
        
        var response = await baseService.PostAsync<bool?>(ApiEndpoints.EmailConfirmation.ResetUserPassword, content);
        
        return response;
    }

    public async Task<ResponseDto<bool?>?> ForgotPassword(ForgotPasswordRequestDto request)
    {
        var jsonRequest = JsonSerializer.Serialize(request);

        var content = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");
        
        var response = await baseService.PostAsync<bool?>(ApiEndpoints.EmailConfirmation.ForgotPassword, content);
        
        return response;
    }
}