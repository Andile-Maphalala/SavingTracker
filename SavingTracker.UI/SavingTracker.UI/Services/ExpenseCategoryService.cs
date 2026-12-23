using MapsterMapper;
using SavingTracker.ApiClient;
using SavingTracker.UI.Models.CRUDs;
using SavingTraker.App.Interfaces;

namespace SavingTracker.UI.Services
{
    public class ExpenseCategoryService(SavingTrackerApiClient apiClient, IMapper mapper) : IExpenseCategoryService
    {
        public async Task<int> Delete(int Id, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiExpenseCategoryDeleteAsync(Id, cancellationToken);
            return result;
        }

        public async Task<List<ExpenseCategoryModel>> GetAll(int? savingsPlanId, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiExpenseCategoryGetAllAsync(savingsPlanId, cancellationToken);
            var mappedResult = mapper.Map<List<ExpenseCategoryModel>>(result);
            return mappedResult;
        }

        public async Task<ExpenseCategoryModel?> GetById(int Id, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiExpenseCategoryGetByIdAsync(Id, cancellationToken);
            var mappedResult = mapper.Map<ExpenseCategoryModel>(result);
            return mappedResult;
        }

        public async Task<int> UpSert(ExpenseCategoryModel model, CancellationToken cancellationToken)
        {
            var dto = mapper.Map<ExpenseCategoryDto>(model);
            var result = await apiClient.ApiExpenseCategoryUpSertAsync(dto, cancellationToken);
            return result;
        }
    }
}
