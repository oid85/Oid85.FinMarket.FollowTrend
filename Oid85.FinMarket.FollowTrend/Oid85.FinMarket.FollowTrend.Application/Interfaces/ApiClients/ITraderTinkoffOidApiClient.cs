using Oid85.FinMarket.FollowTrend.Core.Requests.ApiClient;
using Oid85.FinMarket.FollowTrend.Core.Responses.ApiClient;

namespace Oid85.FinMarket.FollowTrend.Application.Interfaces.ApiClients
{
    /// <summary>
    /// Клиент сервиса FinMarket.TraderTinkoff
    /// </summary>
    public interface ITraderTinkoffOidApiClient
    {
        /// <summary>
        /// Получить информацию по портфелю
        /// </summary>
        Task<PortfolioInfoResponse> GetPortfolioInfoAsync(TinkoffPortfolioInfoRequest request);
    }
}
