namespace SANAD.Application.Features.Donations;

public interface IDonationService
{
    Task<IReadOnlyList<DonationCategoryDto>> ListCategoriesAsync(CancellationToken cancellationToken = default);

    Task<ServiceResult<CreateDonationResponse>> CreateAsync(string userId, CreateDonationRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DonationDto>> ListMineAsync(string userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DonationDto>> ListAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    Task<ServiceResult<DonationDto>> RefundAsync(Guid donationId, CancellationToken cancellationToken = default);
}
