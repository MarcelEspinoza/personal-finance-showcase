using System.ComponentModel.DataAnnotations;
using PersonalFinance.Domain.Ledger.Enums;

namespace PersonalFinance.Api.Features.PetCare
{
    public sealed class BuyPetPassDto
    {
        public Guid Id { get; set; }

        [Range(1, 6_000_000)]
        public int Minutes { get; set; }

        public Guid? LedgerEntryId { get; set; }
        public PetPurchaseExpenseDto? NewExpense { get; set; }
        public PetPurchaseExpenseDto? NewForecast { get; set; }
    }

    public sealed class PetPurchaseExpenseDto
    {
        public Guid ConceptId { get; set; }
        public Guid AccountId { get; set; }
        public DateOnly Date { get; set; }

        [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true)]
        public decimal Amount { get; set; }
    }

    public sealed class SavePetUsageDto
    {
        public Guid Id { get; set; }
        public DateOnly Date { get; set; }

        [Range(1, 1440)]
        public int? Minutes { get; set; }

        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }

        [MaxLength(300)]
        public string? Note { get; set; }
    }

    public sealed record PetExpenseDto(
        Guid Id, DateOnly Date, string Description, string ConceptName,
        string AccountName, decimal Amount, decimal AllocatedAmount = 0m, EntryStatus Status = EntryStatus.Paid);

    public sealed class SavePetCareStayDto
    {
        public Guid Id { get; set; }
        public string Provider { get; set; } = "";
        public string Kind { get; set; } = "";
        public DateOnly Date { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public int Nights { get; set; }

        [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true)]
        public decimal Amount { get; set; }

        [MaxLength(300)]
        public string? Note { get; set; }
    }

    public sealed class PayPetCareDto
    {
        public List<Guid> StayIds { get; set; } = [];
        public Guid? LedgerEntryId { get; set; }
        public PetPurchaseExpenseDto? NewExpense { get; set; }
        public PetPurchaseExpenseDto? NewForecast { get; set; }
    }

    public sealed record PetCareStayDto(
        Guid Id, string Provider, string Kind, DateOnly Date,
        TimeOnly? StartTime, TimeOnly? EndTime, int Nights, decimal Amount,
        string? Note, PetExpenseDto? Expense);

    public sealed record PetPassDto(
        Guid Id, DateOnly PurchasedOn, int Minutes, int UsedMinutes, int RemainingMinutes,
        PetExpenseDto Expense, int PlannedMinutes = 0);

    public sealed record PetUsageAllocationDto(Guid PassId, DateOnly PurchasedOn, int Minutes);

    public sealed record PetUsageDto(
        Guid Id, DateOnly Date, int Minutes, string? Note,
        IReadOnlyList<PetUsageAllocationDto> Allocations,
        TimeOnly? StartTime = null, TimeOnly? EndTime = null, bool IsPlanned = false);

    public sealed record PetSummaryDto(
        long PurchasedMinutes, long UsedMinutes, long AvailableMinutes,
        decimal TotalSpent, IReadOnlyList<PetPassDto> Passes, IReadOnlyList<PetUsageDto> Usages,
        IReadOnlyList<PetCareStayDto> CareStays, long PlannedMinutes = 0);
}
