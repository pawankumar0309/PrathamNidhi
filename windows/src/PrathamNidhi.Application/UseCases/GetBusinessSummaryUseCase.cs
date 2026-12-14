using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Application.UseCases;

/// <summary>Retrieves role-isolated BusinessSummary (CashInHand, Sales, Profit, Receivables).</summary>
public sealed class GetBusinessSummaryUseCase(ISummaryRepository summaryRepository)
{
    public Task<BusinessSummary> ExecuteAsync(
        string fromDate,
        string toDate,
        UserRole role,
        CancellationToken cancellationToken = default)
    {
        bool includePurchaseAndProfit = role == UserRole.Owner;
        return summaryRepository.GetSummaryAsync(fromDate, toDate, includePurchaseAndProfit, cancellationToken);
    }
}
