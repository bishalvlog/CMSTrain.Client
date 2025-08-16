using MudBlazor;
using CMSTrain.Client.Models.Base;
using Microsoft.AspNetCore.Components;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Models.Responses.Class;

namespace CMSTrain.Client.Pages.Trainer.Training.Details;

public partial class ClassDetails : ComponentBase
{
    [Parameter] public Guid TrainingId { get; set; }
    
    protected override async Task OnInitializedAsync()
    {
        await GetAllClassesForTrainers();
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

        await GetAllClassesForTrainers();
    }

    private int? Status { get; set; }

    private async Task OnClassDetailsFilter()
    {
        await GetAllClassesForTrainers();
    }
    #endregion
    
    #region Class Details
    private CollectionDto<GetClassForTrainersDto>? Classes { get; set; }

    private async Task UpdatePageNumber(int pageNumber)
    {
        await GetAllClassesForTrainers(pageNumber: pageNumber);
    }
    
    private async Task UpdatePageSize(int pageSize)
    {
        await GetAllClassesForTrainers(pageSize: pageSize);
    }
    
    private async Task GetAllClassesForTrainers(int pageNumber = Constants.Pagination.Page, int pageSize = Constants.Pagination.Size)
    {
        try
        {
            var response = await ClassService.GetAllClassesForTrainers(TrainingId, pageNumber, pageSize, Search, Status);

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

    #region Details
    private void NavigateToClassDetails(Guid classId)
    {
        NavigationManager.NavigateTo($"/trainer/assigned-trainings/trainer-class-details/{classId}");
    }
    #endregion
}