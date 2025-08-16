using MudBlazor;
using CMSTrain.Client.Models.Base;
using Microsoft.AspNetCore.Components;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Models.Responses.TrainingCandidate;

namespace CMSTrain.Client.Pages.Candidate.Training;

public partial class AssignedTrainingsList : ComponentBase
{
    [Parameter] public int StatusAction { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await GetAllTrainingsForCandidate();
    }
    
    // TODO: Implementation of Component Based Through Out
    private bool IsDisplayedAsGrid { get; set; } = true;

    private void HandleDisplayFormatChange(bool value)
    {
        IsDisplayedAsGrid = value;
        
        StateHasChanged();
    }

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
        
        await GetAllTrainingsForCandidate();
    }
    #endregion
    
    #region Training Details
    private CollectionDto<GetAllTrainingsForCandidate>? TrainingDetails { get; set; }

    private async Task UpdatePageNumber(int pageNumber)
    {
        await GetAllTrainingsForCandidate(pageNumber: pageNumber);
    }

    private async Task UpdatePageSize(int pageSize)
    {
        await GetAllTrainingsForCandidate(pageSize: pageSize);
    }

    private async Task GetAllTrainingsForCandidate(int pageNumber = Constants.Pagination.Page, int pageSize = Constants.Pagination.Size)
    {
        try
        {
            var response = await TrainingService.GetAllAssignedTrainingsForCandidate(StatusAction, pageNumber, pageSize, Search);

            if (response?.Result is null)
            {
                SnackbarService.ShowSnackbar(response?.Message ?? Constants.Message.ExceptionMessage, Severity.Error, Variant.Outlined);
                return;
            }

            TrainingDetails = response;

            foreach (var training in TrainingDetails.Result)
            {
                training.ImageUrl = training.ImageUrl != null
                    ? FileManager.FetchFileUrl(training.ImageUrl, Constants.FilePath.TrainingsImagesFilePath)
                    : "images/dummy-img.png";
            }
            
            StateHasChanged();
        }
        catch (Exception ex)
        {
            SnackbarService.ShowSnackbar(ex.Message, Severity.Error, Variant.Outlined);
        }
    }
    #endregion

    private void NavigateToAssignedTrainingDetails(Guid trainingId)
    {
        NavigationManager.NavigateTo($"candidate/assigned-trainings/training-details/{trainingId}");
    }
}