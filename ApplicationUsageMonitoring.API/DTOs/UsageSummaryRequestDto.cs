using System.ComponentModel.DataAnnotations;

namespace ApplicationUsageMonitoring.API.DTOs;

public class UsageSummaryRequestDto : IValidatableObject
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Application ID must be greater than zero.")]
    public int ApplicationId { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (FromDate.HasValue &&
            ToDate.HasValue &&
            FromDate.Value.Date > ToDate.Value.Date)
        {
            yield return new ValidationResult(
                "FromDate cannot be greater than ToDate.",
                new[] { nameof(FromDate), nameof(ToDate) });
        }
    }
}