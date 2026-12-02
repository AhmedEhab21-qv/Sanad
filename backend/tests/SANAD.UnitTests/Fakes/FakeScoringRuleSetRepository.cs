using SANAD.Application.Features.ScoringRules;
using SANAD.Domain.Entities;

namespace SANAD.UnitTests.Fakes;

public sealed class FakeScoringRuleSetRepository : IScoringRuleSetRepository
{
    private readonly List<ScoringRuleSet> _items = [];

    public IReadOnlyList<ScoringRuleSet> Items => _items;

    public Task<ScoringRuleSet?> GetActiveAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.FirstOrDefault(item => item.IsActive));

    public Task<IReadOnlyList<ScoringRuleSet>> ListAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<ScoringRuleSet>>(_items.OrderByDescending(item => item.Version).ToList());

    public Task<int> GetLatestVersionAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.Count == 0 ? 0 : _items.Max(item => item.Version));

    public Task AddAndActivateAsync(ScoringRuleSet ruleSet, CancellationToken cancellationToken = default)
    {
        foreach (var existing in _items)
        {
            existing.IsActive = false;
        }

        _items.Add(ruleSet);
        return Task.CompletedTask;
    }
}