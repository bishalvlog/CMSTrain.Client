using CMSTrain.Client.Models.Base;
using MudBlazor;
using Microsoft.AspNetCore.Components;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Models.Responses.Candidate;

namespace CMSTrain.Client.Pages.Trainer.Training.Details;

public partial class CandidateDetails : ComponentBase
{
    [Parameter] public Guid TrainingId { get; set; }
    
    protected override async Task OnInitializedAsync()
    {
        await GetApprovedCandidateDetails();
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
        
        await GetApprovedCandidateDetails();
    }
    #endregion
    
    #region Candidate Details
    private CollectionDto<GetApprovedCandidateDetailsDto>? CandidateDetail { get; set; }

    private async Task UpdatePageNumber(int pageNumber)
    {
        await GetApprovedCandidateDetails(pageNumber: pageNumber);
    }

    private async Task UpdatePageSize(int pageSize)
    {
        await GetApprovedCandidateDetails(pageSize: pageSize);
    }
    
    private async Task GetApprovedCandidateDetails(int pageNumber = Constants.Pagination.Page, int pageSize = Constants.Pagination.Size)
    {
        try
        {
            var response = await TrainingCandidateService.GetAllApprovedCandidatesForTraining(TrainingId, pageNumber, pageSize, Search);

            if (response?.Result is null)
            {
                SnackbarService.ShowSnackbar(response?.Message ?? Constants.Message.ExceptionMessage, Severity.Error, Variant.Outlined);
                return;
            }

            CandidateDetail = response;
            
            StateHasChanged();
        }
        catch (Exception ex)
        {
            SnackbarService.ShowSnackbar(ex.Message, Severity.Error, Variant.Outlined);
        }
    }
    #endregion

    private void NavigateToCandidateDetails(Guid trainingCandidateId)
    {
        NavigationManager.NavigateTo($"trainings/candidate/{trainingCandidateId}");
    }
}