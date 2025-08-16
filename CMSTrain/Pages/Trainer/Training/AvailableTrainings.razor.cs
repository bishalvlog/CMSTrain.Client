using MudBlazor;
using CMSTrain.Client.Models.Base;
using Microsoft.AspNetCore.Components;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Models.Responses.Training;
using CMSTrain.Client.Layout.Application;

namespace CMSTrain.Client.Pages.Trainer.Training;

public partial class AvailableTrainings : ComponentBase
{
    protected override async Task OnInitializedAsync()
    {
        SetPageTitle();
        await GetAllAvailableTrainingsForTrainers();
    }
    
    // TODO: Implementation of Component Based Through Out
    private bool IsDisplayedAsGrid { get; set; } = true;

    private void HandleDisplayFormatChange(bool value)
    {
        IsDisplayedAsGrid = value;
        
        StateHasChanged();
    }

    #region Page Title
    [CascadingParameter] public MainLayout Layout { get; set; } = new();

    private void SetPageTitle()
    {
        Layout.PageTitle = PageTitle.AvailableTrainings;
    }
    #endregion

    #region Search
    private string _search = string.Empty;
    
    private string Search
    {
        get => _search;
        set
        {
            if (_search == value) return;
            _search = value;
            _ = OnSearchInputAsync(_search);
        }
    }
    
    private async Task OnSearchInputAsync(string search)
    {
        Search = search;
        
        await GetAllAvailableTrainingsForTrainers();
    }
    #endregion
    
    #region Available Trainings
    private CollectionDto<GetTrainingDto>?  Trainings { get; set; }

    private async Task UpdatePageNumber(int pageNumber)
    {
        await GetAllAvailableTrainingsForTrainers(pageNumber: pageNumber);
    }
    
    private async Task UpdatePageSize(int pageSize)
    {
        await GetAllAvailableTrainingsForTrainers(pageSize: pageSize);
    }
    
    private async Task GetAllAvailableTrainingsForTrainers(int pageNumber = Constants.Pagination.Page, int pageSize = Constants.Pagination.Size)
    {
        try
        {
            var response = await TrainingService.GetAllTrainingsForTrainer(pageNumber, pageSize, Search);
            
            if (response?.Result is null)
            {
                SnackbarService.ShowSnackbar(response?.Message ?? Constants.Message.ExceptionMessage, Severity.Error, Variant.Outlined);
                return;
            }

            Trainings = response;
            
            foreach (var training in Trainings.Result)
            {
                training.ImageUrl = training.ImageUrl != null 
                    ? FileManager.FetchFileUrl(training.ImageUrl, Constants.FilePath.TrainingsImagesFilePath) 
                    :  "images/training-img.jpeg";
            }
            
            StateHasChanged();
        }
        catch (Exception ex)
        {
            SnackbarService.ShowSnackbar(ex.Message, Severity.Error, Variant.Outlined);
        }
    }
    #endregion

    #region Navigate to Unassigned Training Details
    private void NavigateToUnassignedTrainingDetails(Guid trainingId)
    {
        NavigationManager.NavigateTo($"trainer/available-trainings/training-details/{trainingId}");
    }
    #endregion
}