using System.Threading.Tasks;

namespace HRM.Application.Common.Interfaces
{
    public interface IPaymentService
    {
        Task<bool> ProcessPaymentAsync(string token, string currency, long amount, string description);
    }
}
