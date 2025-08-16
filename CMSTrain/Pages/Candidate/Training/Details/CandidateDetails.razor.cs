using MudBlazor;
using CMSTrain.Client.Models.Base;
using Microsoft.AspNetCore.Components;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Models.Responses.Candidate;
using CMSTrain.Client.Models.Responses.TrainingCandidate;

namespace CMSTrain.Client.Pages.Candidate.Training.Details;

public partial class CandidateDetails : ComponentBase
{
    [Parameter] public Guid TrainingId { get; set; }

    [Parameter] public TrainingCandidateAssignmentDetailsDto TrainingCandidateAssignment { get; set; } = new();
    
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
    private int CandidateType { get; set; } = Constants.CandidateType.All;
    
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

    private async Task OnCandidateFilter()
    {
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
            var response = CandidateType == Constants.CandidateType.All 
                ? await TrainingCandidateService.GetAllColleagueCandidatesForTraining(TrainingId, pageNumber, pageSize, Search)
                : await TrainingCandidateService.GetAllOrganizationalCandidatesForTraining(TrainingId, pageNumber, pageSize, Search);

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
}