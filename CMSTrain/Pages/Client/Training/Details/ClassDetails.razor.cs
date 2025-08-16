using CMSTrain.Client.Models.Base;
using MudBlazor;
using Microsoft.AspNetCore.Components;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Models.Responses.Class;

namespace CMSTrain.Client.Pages.Client.Training.Details;

public partial class ClassDetails : ComponentBase
{
    [Parameter] public Guid TrainingId { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await GetAllClassesForCandidates();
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

        await GetAllClassesForCandidates();
    }

    private int? Status { get; set; }

    private async Task OnClassDetailsFilter()
    {
        await GetAllClassesForCandidates();
    }
    #endregion

    #region Class Details

    private CollectionDto<GetClassForCandidatesDto>? Classes { get; set; }

    private async Task UpdatePageNumber(int pageNumber)
    {
        await GetAllClassesForCandidates(pageNumber: pageNumber);
    }

    private async Task UpdatePageSize(int pageSize)
    {
        await GetAllClassesForCandidates(pageSize: pageSize);
    }

    private async Task GetAllClassesForCandidates(int pageNumber = Constants.Pagination.Page,
        int pageSize = Constants.Pagination.Size)
    {
        try
        {
            var response = await ClassService.GetAllClassesForCandidates(TrainingId, pageNumber, pageSize, Search, Status);

            if (response?.Result is null)
            {
                SnackbarService.ShowSnackbar(response?.Message ?? Constants.Message.ExceptionMessage, Severity.Error, Variant.Outlined);
                return;
            }

            Classes = response;

            foreach (var classes in Classes.Result)
            {
                classes.ImageUrl = classes.ImageUrl != null
                    ? FileManager.FetchFileUrl(classes.ImageUrl, Constants.FilePath.ClassesImagesFilePath)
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

    #region Navigation to Class Details View

    private void NavigateToClassDetails(Guid classId)
    {
        NavigationManager.NavigateTo($"client/assigned-trainings/client-class-details/{classId}");
    }

    #endregion
}