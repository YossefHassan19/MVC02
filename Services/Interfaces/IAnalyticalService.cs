using MVC02.ViewModels.Analitycal;

namespace MVC02.Services.Interfaces
{
    public interface IAnalyticalService
    {
        Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default);
    }
}
