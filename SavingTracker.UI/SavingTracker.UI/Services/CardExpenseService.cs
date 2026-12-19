using MapsterMapper;
using SavingTracker.ApiClient;
using SavingTracker.UI.Models.CRUDs;
using SavingTraker.App.Interfaces;

namespace SavingTracker.UI.Services
{
    public class CardExpenseService(SavingTrackerApiClient apiClient, IMapper mapper) : ICardExpenseService
    {
        public async Task<int> Delete(int Id, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiCardExpenseDeleteAsync(Id, cancellationToken);
            return result;
        }

        public async Task<List<CardExpenseModel>> GetAll(CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiCardExpenseGetAllAsync(cancellationToken);
            var mappedResult = mapper.Map<List<CardExpenseModel>>(result);
            return mappedResult;
        }

        public async Task<List<CardExpenseModel>> GetAllByWithdrawalId(int withdrawalId, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiCardExpenseGetAllByWithdrawalIdAsync(withdrawalId, cancellationToken);
            var mappedResult = mapper.Map<List<CardExpenseModel>>(result);
            return mappedResult;
        }

        public async Task<CardExpenseModel?> GetById(int Id, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiCardExpenseGetByIdAsync(Id, cancellationToken);
            var mappedResult = mapper.Map<CardExpenseModel>(result);
            return mappedResult;
        }

        public async Task<int> UpSert(CardExpenseModel model, CancellationToken cancellationToken)
        {
            var dto = mapper.Map<CardExpenseDto>(model);
            var result = await apiClient.ApiCardExpenseUpSertAsync(dto, cancellationToken);
            return result;
        }
    }
}
