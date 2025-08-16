using CMSTrain.Client.Layout.Application;
using CMSTrain.Client.Models.Base;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Models.Requests.Identity;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace CMSTrain.Client.Pages.Administrator.Role;

public partial class Role
{
    protected override async Task OnInitializedAsync()
    {
        SetPageTitle();

        await GetAllRoles();
    }

    #region Page Title
    [CascadingParameter] public MainLayout Layout { get; set; } = new();

    private void SetPageTitle()
    {
        Layout.PageTitle = PageTitle.Roles;
    }
    #endregion

    #region Roles Detail
    private CollectionDto<RolesDto>? Roles { get; set; }

    private async Task UpdatePageNumber(int pageNumber)
    {
        await GetAllRoles(pageNumber: pageNumber);
    }

    private async Task UpdatePageSize(int pageSize)
    {
        await GetAllRoles(pageSize: pageSize);
    }

    private async Task GetAllRoles(int pageNumber = Constants.Pagination.Page, int pageSize = Constants.Pagination.Size)
    {
        var response = await RoleService.GetAllRoles(pageNumber, pageSize, Search);

        if (response?.Result is null)
        {
            SnackbarService.ShowSnackbar(response?.Message ?? Constants.Message.ExceptionMessage, Severity.Error,
                Variant.Outlined);
            return;
        }

        Roles = response;
        
        StateHasChanged();
    }
    #endregion
    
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
        
        await GetAllRoles();
    }
    #endregion
}