using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SavingTraker.App.Dtos.CRUDs;
using SavingTraker.App.Interfaces;

namespace SavingTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CardExpenseController(ICardExpenseService service) : ControllerBase
    {
        [HttpGet(nameof(GetAll))]
        public async Task<ActionResult<List<CardExpenseDto>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await service.GetAll(cancellationToken);
            return Ok(result);
        }

        [HttpGet(nameof(GetAllByWithdrawalId))]
        public async Task<ActionResult<List<CardExpenseDto>>> GetAllByWithdrawalId(int withdrawalId, CancellationToken cancellationToken)
        {
            var result = await service.GetAllByWithdrawalId(withdrawalId, cancellationToken);
            return Ok(result);
        }

        [HttpGet(nameof(GetAllBySavingsPlanId))]
        public async Task<ActionResult<List<CardExpenseDto>>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken)
        {
            var result = await service.GetAllBySavingsPlanId(savingsPlanId, cancellationToken);
            return Ok(result);
        }

        [HttpGet(nameof(GetById))]
        public async Task<ActionResult<CardExpenseDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await service.GetById(id, cancellationToken);
            return Ok(result);
        }

        [HttpPost(nameof(UpSert))]
        public async Task<ActionResult<int>> UpSert([FromBody] CardExpenseDto dto, CancellationToken cancellationToken)
        {
            var result = await service.UpSert(dto, cancellationToken);
            return Ok(result);
        }

        [HttpDelete(nameof(Delete))]
        public async Task<ActionResult<int>> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await service.Delete(id, cancellationToken);
            return Ok(result);
        }
    }
}
