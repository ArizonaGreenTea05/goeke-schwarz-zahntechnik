using Microsoft.AspNetCore.Components;

namespace GoekeSchwarz.Website.Localization;

/// <summary>
/// Base of every component that shows texts: receiving the language makes it render again after a switch.
/// </summary>
public abstract class LocalizedComponent : ComponentBase
{
    [CascadingParameter] protected Language Current { get; set; } = null!;
}
