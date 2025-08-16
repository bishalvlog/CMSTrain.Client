using Microsoft.AspNetCore.Components;

namespace CMSTrain.Client.Layout.Component;

// TODO: Invoke the following component for details fetch as well.
public partial class Loader
{
    [Parameter] public string Type { get; set; } = "GIF";
}