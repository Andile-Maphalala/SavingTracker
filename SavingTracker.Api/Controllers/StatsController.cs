using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SavingTraker.App.Dtos.Summary;
using SavingTraker.App.Interfaces;

namespace SavingTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StatsController(IStatsService service) : ControllerBase
    {
        [HttpGet(nameof(GetCashflow))]
        public async Task<ActionResult<List<CashflowPointDto>>> GetCashflow(int savingsPlanId, int months, CancellationToken cancellationToken)
        {
            var result = await service.GetCashflow(savingsPlanId, months, cancellationToken);
            return Ok(result);
        }

        [HttpGet(nameof(GetSpendByCategory))]
        public async Task<ActionResult<List<CategorySpendDto>>> GetSpendByCategory(int savingsPlanId, CancellationToken cancellationToken)
        {
            var result = await service.GetSpendByCategory(savingsPlanId, cancellationToken);
            return Ok(result);
        }

        [HttpGet(nameof(GetWithdrawalStats))]
        public async Task<ActionResult<WithdrawalStatsDto>> GetWithdrawalStats(int withdrawalId, CancellationToken cancellationToken)
        {
            var result = await service.GetWithdrawalStats(withdrawalId, cancellationToken);
            return Ok(result);
        }
    }
}
