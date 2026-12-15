using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinance.Api.Extensions;
using PersonalFinance.Api.Features.PetCare;
using PersonalFinance.Api.Features.Ledger.Dtos;

namespace PersonalFinance.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/pet-care")]
    public sealed class PetCareController(PetCareService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PetSummaryDto>> Get(CancellationToken ct)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.GetAsync(userId.Value, ct));
        }

        [HttpGet("expenses")]
        public async Task<ActionResult<IReadOnlyList<PetExpenseDto>>> Expenses(
            [FromQuery] int year, [FromQuery] int month, [FromQuery] string? provider, CancellationToken ct,
            [FromQuery] bool forecasts = false)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.ExpensesAsync(userId.Value, year, month, provider, ct, forecasts));
        }

        [HttpPost("passes")]
        public async Task<ActionResult<PetSummaryDto>> Buy(BuyPetPassDto dto, CancellationToken ct)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.BuyAsync(userId.Value, dto, ct));
        }

        [HttpDelete("passes/{id:guid}")]
        public async Task<ActionResult<PetSummaryDto>> RemovePass(Guid id, CancellationToken ct)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.RemovePassAsync(userId.Value, id, ct));
        }

        [HttpPost("passes/{id:guid}/confirm")]
        public async Task<ActionResult<PetSummaryDto>> ConfirmPassPayment(
            Guid id, ConfirmLedgerEntryDto dto, CancellationToken ct)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.ConfirmPassPaymentAsync(userId.Value, id, dto, ct));
        }

        [HttpPost("usage")]
        public async Task<ActionResult<PetSummaryDto>> AddUsage(SavePetUsageDto dto, CancellationToken ct)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.SaveUsageAsync(userId.Value, null, dto, ct));
        }

        [HttpPut("usage/{id:guid}")]
        public async Task<ActionResult<PetSummaryDto>> UpdateUsage(Guid id, SavePetUsageDto dto, CancellationToken ct)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.SaveUsageAsync(userId.Value, id, dto, ct));
        }

        [HttpDelete("usage/{id:guid}")]
        public async Task<ActionResult<PetSummaryDto>> RemoveUsage(Guid id, CancellationToken ct)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.RemoveUsageAsync(userId.Value, id, ct));
        }

        [HttpPost("care")]
        public async Task<ActionResult<PetSummaryDto>> AddCare(SavePetCareStayDto dto, CancellationToken ct)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.SaveCareAsync(userId.Value, null, dto, ct));
        }

        [HttpPut("care/{id:guid}")]
        public async Task<ActionResult<PetSummaryDto>> UpdateCare(Guid id, SavePetCareStayDto dto, CancellationToken ct)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.SaveCareAsync(userId.Value, id, dto, ct));
        }

        [HttpDelete("care/{id:guid}")]
        public async Task<ActionResult<PetSummaryDto>> RemoveCare(Guid id, CancellationToken ct)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.RemoveCareAsync(userId.Value, id, ct));
        }

        [HttpPost("care/payments")]
        public async Task<ActionResult<PetSummaryDto>> PayCare(PayPetCareDto dto, CancellationToken ct)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.PayCareAsync(userId.Value, dto, ct));
        }

        [HttpDelete("care/{id:guid}/payment")]
        public async Task<ActionResult<PetSummaryDto>> UnlinkCarePayment(Guid id, CancellationToken ct)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.UnlinkCarePaymentAsync(userId.Value, id, ct));
        }

        [HttpPost("care/payments/{entryId:guid}/confirm")]
        public async Task<ActionResult<PetSummaryDto>> ConfirmCarePayment(
            Guid entryId, ConfirmLedgerEntryDto dto, CancellationToken ct)
        {
            var userId = User.GetUserId();
            if (userId is null) return Unauthorized();
            return Ok(await service.ConfirmCarePaymentAsync(userId.Value, entryId, dto, ct));
        }
    }
}
