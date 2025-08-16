using MudBlazor;
using CMSTrain.Client.Models.Base;
using Microsoft.AspNetCore.Components;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Models.Requests.ClassTrainers;
using CMSTrain.Client.Models.Responses.ClassTrainers;

namespace CMSTrain.Client.Pages.State.Trainer;

public partial class TrainerDetails : ComponentBase
{
    [Parameter] public Guid ModuleId { get; set; }
    
    [Parameter] public bool IsTrainerForTraining { get; set; }

    [Parameter] public bool IsAssignable { get; set; }
    
    [Parameter] public EventCallback OnTrainerCountUpdate { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await GetAssignedTrainerDetails();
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
        
        await GetAssignedTrainerDetails();
        
        StateHasChanged();
    }
    #endregion
    
    #region Trainer Details
    private CollectionDto<GetAssignedTrainersDto>? Trainers { get; set; }
    
    private async Task UpdatePageNumber(int pageNumber)
    {
        await GetAssignedTrainerDetails(pageNumber: pageNumber);
    }

    private async Task UpdatePageSize(int pageSize)
    {
        await GetAssignedTrainerDetails(pageSize: pageSize);
    }

    private async Task GetAssignedTrainerDetails(int pageNumber = Constants.Pagination.Page, int pageSize = Constants.Pagination.Size)
    {
        try
        {
            var response = IsTrainerForTraining 
                ? await ClassTrainerService.GetAllTrainersForTraining(ModuleId, pageNumber, pageSize, Search)
                : await ClassTrainerService.GetAllTrainersForClass(ModuleId, pageNumber, pageSize, Search);

            if (response?.Result is null)
            {
                SnackbarService.ShowSnackbar(response?.Message ?? Constants.Message.ExceptionMessage, Severity.Error, Variant.Outlined);
                return;
            }

            Trainers = response;
            
            StateHasChanged();
        }
        catch (Exception ex)
        {
            SnackbarService.ShowSnackbar(ex.Message, Severity.Error, Variant.Outlined);
        }
    }
    #endregion
    
    #region Class Trainers
    private bool IsAssignTrainersModalOpen { get; set; }

    private IReadOnlyCollection<Guid> AssignedTrainerIds { get; set; } = [];
    
    private AssignTrainersDto AssignTrainers { get; set; } = new();

    private List<GetTrainersDto> TrainerList { get; set; } = [];

    private async Task GetAllTrainers()
    {
        try
        {
            var response = await TrainerService.GetAllActiveTrainers();

            if (response?.Result is null)
            {
                SnackbarService.ShowSnackbar(response?.Message ?? Constants.Message.ExceptionMessage, Severity.Error, Variant.Outlined);
                return;
            }

            TrainerList = response.Result;
        }
        catch (Exception ex)
        {
            SnackbarService.ShowSnackbar(ex.Message, Severity.Error, Variant.Outlined);
        }
    }
    
    private async Task OpenClassAssignedTrainerDetails()
    {
        try
        {
            var trainerIds = Trainers?.Result.Select(x => x.Id).ToList()!;

            AssignTrainers = new AssignTrainersDto()
            {
                ClassId = ModuleId,
                TrainerIds = trainerIds
            };

            AssignedTrainerIds = trainerIds;
            
            OpenCloseAssignTrainersModal();

            await GetAllTrainers();
        }
        catch (Exception ex)
        {
            SnackbarService.ShowSnackbar(ex.Message, Severity.Error, Variant.Outlined);
        }
    }

    private async Task AssignTrainerToClasses(bool isClosed)
    {
        if (isClosed)
        {
            OpenCloseAssignTrainersModal();
            return;
        }
        
        try
        {
            AssignTrainers.TrainerIds = AssignedTrainerIds.ToList();
            
            var result = await ClassTrainerService.AssignTrainersToClass(AssignTrainers);

            if (result?.Result is null)
            {
                SnackbarService.ShowSnackbar(result?.Message ?? Constants.Message.ExceptionMessage, Severity.Error, Variant.Outlined);
                return;
            }

            switch (result.StatusCode)
            {
                case StatusCode.Status200Ok:
                    OpenCloseAssignTrainersModal();
                    await GetAssignedTrainerDetails();
                    await OnTrainerCountUpdate.InvokeAsync();
                    SnackbarService.ShowSnackbar(result.Message, Severity.Success, Variant.Outlined);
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
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
    
    private void OpenCloseAssignTrainersModal()
    {
        IsAssignTrainersModalOpen = !IsAssignTrainersModalOpen;
        
        StateHasChanged();
    }
    
    private static string GetUserDisplayName(GetTrainersDto user)
    {
        return $"{user.Name} ({user.EmailAddress})";
    }
    #endregion
}