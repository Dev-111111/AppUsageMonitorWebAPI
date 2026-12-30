using System.ComponentModel.DataAnnotations;

namespace ApplicationUsageMonitoring.API.DTOs;

public class UsageFilterDto : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int? ApplicationId { get; set; }

    public string? UserId { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    public string SortDirection { get; set; } = "desc";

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

        if (!string.Equals(SortDirection, "asc",
                StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(SortDirection, "desc",
                StringComparison.OrdinalIgnoreCase))
        {
            yield return new ValidationResult(
                "SortDirection must be 'asc' or 'desc'.",
                new[] { nameof(SortDirection) });
        }
    }
}