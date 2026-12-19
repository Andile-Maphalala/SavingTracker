using MapsterMapper;
using SavingTracker.ApiClient;
using SavingTracker.UI.Models.CRUDs;
using SavingTraker.App.Interfaces;

namespace SavingTracker.UI.Services
{
    public class InterestService(SavingTrackerApiClient apiClient, IMapper mapper) : IInterestService
    {
        public async Task<int> Delete(int Id, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiInterestDeleteAsync(Id, cancellationToken);
            return result;
        }

        public async Task<List<InterestModel>> GetAll(CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiInterestGetAllAsync(cancellationToken);
            var mappedResult = mapper.Map<List<InterestModel>>(result);
            return mappedResult;
        }

        public async Task<List<InterestModel>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiInterestGetAllBySavingsPlanIdAsync(savingsPlanId, cancellationToken);
            var mappedResult = mapper.Map<List<InterestModel>>(result);
            return mappedResult;
        }

        public async Task<InterestModel?> GetById(int Id, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiInterestGetByIdAsync(Id, cancellationToken);
            var mappedResult = mapper.Map<InterestModel>(result);
            return mappedResult;
        }

        public async Task<int> UpSert(InterestModel model, CancellationToken cancellationToken)
        {
            var dto = mapper.Map<InterestDto>(model);
            var result = await apiClient.ApiInterestUpSertAsync(dto, cancellationToken);
            return result;
        }

        public async Task<List<int>> BulkUpsert(List<InterestModel> models, CancellationToken cancellationToken)
        {
            var dtos = mapper.Map<List<InterestDto>>(models);
            var result = await apiClient.ApiInterestBulkUpsertAsync(dtos, cancellationToken);
            return result.ToList();
        }
    }
}
