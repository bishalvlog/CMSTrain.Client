using CMSTrain.Client.Models.Base;
using CMSTrain.Client.Models.Constants;
using Microsoft.AspNetCore.Components;

namespace CMSTrain.Client.Layout.Component;

public partial class Pagination
{
    [Parameter] public int PageCount { get; set; }
    
    [Parameter] public int SelectedPageSize { get; set; } = Constants.Pagination.Size;

    [Parameter] public int TotalRecords { get; set; } = 0;

    [Parameter] public int DisplayedRecords { get; set; } = 0;
    
    [Parameter] public EventCallback<int> OnPageSizeChange { get; set; }
    
    [Parameter] public EventCallback<int> OnPageNumberChange { get; set; }
}