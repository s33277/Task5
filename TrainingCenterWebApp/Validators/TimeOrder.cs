using System.ComponentModel.DataAnnotations;
using TrainingCenterWebApp.Models;

namespace TrainingCenterWebApp.Validators;

public class TimeOrderAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (validationContext.ObjectInstance is not Reservation reservation)
            return ValidationResult.Success;

        if (reservation.EndTime <= reservation.StartTime)
        {
            return new ValidationResult("EndTime must be later than StartTime");
        }

        return ValidationResult.Success;
    }
}