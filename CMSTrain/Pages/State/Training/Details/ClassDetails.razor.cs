using MudBlazor;
using CMSTrain.Client.Models.Base;
using Microsoft.AspNetCore.Components;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Models.Responses.Class;
using CMSTrain.Client.Models.Responses.TrainingCandidate;

namespace CMSTrain.Client.Pages.State.Training.Details;

public partial class ClassDetails : ComponentBase
{
    [Parameter] public Guid TrainingId { get; set; }

    [Parameter] public TrainingCandidateAssignmentDetailsDto TrainingCandidateAssignment { get; set; } = new();
    
    protected override async Task OnInitializedAsync()
    {
        await GetAllClasses();
    }
    
    // TODO: Implementation of Component Based Through Out
    private bool IsDisplayedAsGrid { get; set; } = true;

    private void HandleDisplayFormatChange(bool value)
    {
        IsDisplayedAsGrid = value;
        
        StateHasChanged();
    }
    
    #region Search and Filter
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

        await GetAllClasses();
    }

    private int? Status { get; set; }

    private async Task OnClassDetailsFilter()
    {
        await GetAllClasses();
    }
    #endregion

    #region Class Details
    private CollectionDto<GetClassDto>? Classes { get; set; }

    private async Task UpdatePageNumber(int pageNumber)
    {
        await GetAllClasses(pageNumber: pageNumber);
    }
    
    private async Task UpdatePageSize(int pageSize)
    {
        await GetAllClasses(pageSize: pageSize);
    }
    
    private async Task GetAllClasses(int pageNumber = Constants.Pagination.Page, int pageSize = Constants.Pagination.Size)
    {
        try
        {
            var response = await ClassService.GetAllClasses(TrainingId, pageNumber, pageSize, Search, Status);

            if (response?.Result is null)
            {
                SnackbarService.ShowSnackbar(response?.Message ?? Constants.Message.ExceptionMessage, Severity.Error, Variant.Outlined);
                return;
            }

            Classes = response;

            foreach (var @class in Classes.Result)
            {
                if (!string.IsNullOrEmpty(@class.ImageUrl))
                    @class.ImageUrl =
                        FileManager.FetchFileUrl(@class.ImageUrl, Constants.FilePath.ClassesImagesFilePath);
            }
        }
        catch (Exception ex)
        {
            SnackbarService.ShowSnackbar(ex.Message, Severity.Error, Variant.Outlined);
        }
    }
    #endregion
}