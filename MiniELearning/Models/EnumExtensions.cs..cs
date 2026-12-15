using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MiniELearning.Models;

public static class EnumExtensions
{
    public static string DisplayName(this Enum value) =>
        value.GetType().GetField(value.ToString())?.GetCustomAttribute<DisplayAttribute>()?.GetName()
        ?? value.ToString();
}