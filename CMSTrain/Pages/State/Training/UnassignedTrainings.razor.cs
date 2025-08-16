using MudBlazor;
using Microsoft.AspNetCore.Components;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Layout.Application;
using CMSTrain.Client.Models.Responses.Count;

namespace CMSTrain.Client.Pages.State.Training;

public partial class UnassignedTrainings : ComponentBase
{
    [Parameter] public Guid TrainingId { get; set; }
    
    private int ActivePanelIndex { get; set; }
    
    protected override async Task OnInitializedAsync()
    {
        SetPageTitle();
        
        await GetAllTrainingsCount();
    }
    
    #region Page Title
    [CascadingParameter] public MainLayout Layout { get; set; } = new();

    private void SetPageTitle()
    {
        Layout.PageTitle = PageTitle.AvailableTrainings;
    }
    #endregion
    
    private TrainingDetailsCountDto TrainingDetailsCountDto { get; set; } = new();

    private async Task GetAllTrainingsCount()
    {
        try
        {
            var result = await TrainingService.GetTrainingDetailsCount(TrainingId);

            if (result?.Result is null)
            {
                SnackbarService.ShowSnackbar(result?.Message ?? Constants.Message.ExceptionMessage, Severity.Error, Variant.Outlined);
                return;
            }

            TrainingDetailsCountDto = result.Result;

        }
        catch (Exception ex) 
        {
            SnackbarService.ShowSnackbar(ex.Message, Severity.Error, Variant.Outlined);
        }
    }
}