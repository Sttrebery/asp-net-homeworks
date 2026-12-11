using System.ComponentModel.DataAnnotations;

namespace homework_12.Tests.Helpers;

public static class ValidationHelper
{
    public static IList<ValidationResult> ValidateModel(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model, serviceProvider: null, items: null);

        // validateAllProperties: true — проверяет все свойства, а не только [Required]
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }
}