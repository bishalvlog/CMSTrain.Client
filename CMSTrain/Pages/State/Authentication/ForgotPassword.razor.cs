using MudBlazor;
using Microsoft.AspNetCore.Components;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Models.Requests.Identity;
using CMSTrain.Client.Layout.Application;

namespace CMSTrain.Client.Pages.State.Authentication;

public partial class ForgotPassword : ComponentBase
{
    protected override void OnInitialized()
    {
        SetPageTitle();
    }

    private bool BusySubmitting { get; set; }

    private ForgotPasswordRequestDto ForgotPasswordDto { get; set; } = new();

    private async Task HandleValidSubmit()
    {
        BusySubmitting = true;

        try
        {
            var result = await AuthenticationService.SendForgotPasswordEmailConfirmation(ForgotPasswordDto);

            if (result?.Result is null)
            {
                SnackbarService.ShowSnackbar(result?.Message ?? Constants.Message.ExceptionMessage, Severity.Error, Variant.Outlined);
                BusySubmitting = false;
                return;
            }

            switch (result.StatusCode)
            {
                case StatusCode.Status200Ok:
                    SnackbarService.ShowSnackbar(result.Message, Severity.Success, Variant.Outlined);
                    NavigationManager.NavigateTo("login");
                    break;
                case StatusCode.Status404NotFound:
                case StatusCode.Status400BadRequest:
                case StatusCode.Status401Unauthorized:
                    SnackbarService.ShowSnackbar(result.Message, Severity.Warning, Variant.Outlined);
                    break;
                case StatusCode.Status500InternalServerError:
                    SnackbarService.ShowSnackbar(result.Message, Severity.Error, Variant.Outlined);
                    break;
            }
        }
        catch (Exception ex)
        {
            SnackbarService.ShowSnackbar(ex.Message, Severity.Error, Variant.Outlined);
        }

        BusySubmitting = false;
    }

    #region Page Title
    [CascadingParameter] public MainLayout Layout { get; set; } = new();

    private void SetPageTitle()
    {
        Layout.PageTitle = PageTitle.ForgotPassword;
    }
    #endregion
}