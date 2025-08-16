using MudBlazor;
using CMSTrain.Client.Models.Base;
using Microsoft.AspNetCore.Components;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Layout.Application;
using CMSTrain.Client.Models.Responses.PersonalityTrait;

namespace CMSTrain.Client.Pages.Administrator.Analysis.Personality;

public partial class Traits
{
    private int ActivePanelIndex { get; set; }

    protected override async Task OnInitializedAsync()
    {
        SetPageTitle();

        await GetAllPersonalityTraits();
    }

    #region Page Title
    [CascadingParameter] public MainLayout Layout { get; set; } = new();

    private void SetPageTitle()
    {
        Layout.PageTitle = PageTitle.Facet;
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

        await GetAllPersonalityTraits();
    }
    #endregion
    
    #region Traits
    private CollectionDto<GetPersonalityTraitDto>? PersonalityTraits { get; set; }

    private async Task UpdatePageNumber(int pageNumber)
    {
        await GetAllPersonalityTraits(pageNumber: pageNumber);
    }

    private async Task UpdatePageSize(int pageSize)
    {
        await GetAllPersonalityTraits(pageSize: pageSize);
    }
    
    private async Task GetAllPersonalityTraits(int pageNumber = Constants.Pagination.Page, int pageSize = Constants.Pagination.Size)
    {
        try
        {
            var result = await PersonalityTraitService.GetAllPersonalityTraits(pageNumber, pageSize, Search);
            
            if (result?.Result is null)
            {
                SnackbarService.ShowSnackbar(result?.Message ?? Constants.Message.ExceptionMessage, Severity.Error, Variant.Outlined);
                return;
            }

            PersonalityTraits = result;
        }
        catch (Exception ex)
        {
            SnackbarService.ShowSnackbar(ex.Message, Severity.Error, Variant.Outlined);
        }
    }
    #endregion
}