namespace CMSTrain.Client.Models.Requests.Identity;

public class ForgotPasswordRequestDto
{
    public string? UserId { get; set; }

    public string? EmailAddress { get; set; }   
}
