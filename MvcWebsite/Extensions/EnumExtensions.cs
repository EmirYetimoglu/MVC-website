using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MvcWebsite.Extensions;

public static class EnumExtensions
{
    /// <summary>Returns the [Display(Name = ...)] text of an enum value, or its name if it has none.</summary>
    public static string GetDisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
    }
}
