using CMSTrain.Client.Layout.Theme;
using CMSTrain.Client.Models.Themes;
using MudBlazor;

namespace CMSTrain.Client.Layout.Application;

public partial class EmptyLayout
{
    private MudTheme MudTheme { get; } = new LightTheme();
}