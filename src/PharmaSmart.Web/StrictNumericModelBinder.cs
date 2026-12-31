using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace PharmaSmart.Web;

public sealed class StrictNumericModelBinder : IModelBinder
{
    private static readonly Regex DecimalPattern = new(@"^[0-9]+(?:\.[0-9]+)?$", RegexOptions.Compiled);
    private static readonly Regex IntegerPattern = new(@"^[0-9]+$", RegexOptions.Compiled);

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (value == ValueProviderResult.None)
        {
            bindingContext.ModelState.AddModelError(bindingContext.ModelName, "Enter a number.");
            bindingContext.Result = ModelBindingResult.Failed();
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, value);
        var input = value.FirstValue?.Trim();
        var type = Nullable.GetUnderlyingType(bindingContext.ModelType) ?? bindingContext.ModelType;

        if (string.IsNullOrEmpty(input))
        {
            bindingContext.ModelState.AddModelError(bindingContext.ModelName, "Enter a number.");
            bindingContext.Result = ModelBindingResult.Failed();
        }
        else if (type == typeof(decimal) &&
                 DecimalPattern.IsMatch(input) &&
                 decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var decimalValue))
        {
            bindingContext.Result = ModelBindingResult.Success(decimalValue);
        }
        else if (type == typeof(int) &&
                 IntegerPattern.IsMatch(input) &&
                 int.TryParse(input, NumberStyles.None, CultureInfo.InvariantCulture, out var intValue))
        {
            bindingContext.Result = ModelBindingResult.Success(intValue);
        }
        else if (type == typeof(long) &&
                 IntegerPattern.IsMatch(input) &&
                 long.TryParse(input, NumberStyles.None, CultureInfo.InvariantCulture, out var longValue))
        {
            bindingContext.Result = ModelBindingResult.Success(longValue);
        }
        else
        {
            bindingContext.ModelState.AddModelError(bindingContext.ModelName, "Use digits only; decimals may use a period.");
            bindingContext.Result = ModelBindingResult.Failed();
        }

        return Task.CompletedTask;
    }
}
