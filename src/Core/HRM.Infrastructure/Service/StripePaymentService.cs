using HRM.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Stripe;
using System;
using System.Threading.Tasks;

namespace HRM.Infrastructure.Service
{
    public class StripePaymentService : IPaymentService
    {
        private readonly ILogger<StripePaymentService> _logger;

        public StripePaymentService(IConfiguration config, ILogger<StripePaymentService> logger, System.Net.Http.IHttpClientFactory httpClientFactory)
        {
            StripeConfiguration.ApiKey = config["Stripe:SecretKey"] ?? "sk_test_mocked_key";
            _logger = logger;

            var httpClient = httpClientFactory.CreateClient("StripeClient");
            var key = config["Stripe:SecretKey"] ?? "sk_test_mocked_key";
            StripeConfiguration.StripeClient = new StripeClient(key, httpClient: new SystemNetHttpClient(httpClient));
        }

        public async Task<bool> ProcessPaymentAsync(string token, string currency, long amount, string description)
        {
            try
            {
                var options = new ChargeCreateOptions
                {
                    Amount = amount,
                    Currency = currency,
                    Description = description,
                    Source = token,
                };
                var service = new ChargeService();
                var charge = await service.CreateAsync(options);
                
                return charge.Paid;
            }
            catch (StripeException e)
            {
                _logger.LogError(e, "Stripe API error during payment processing");
                return false;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "General error during payment processing");
                return false;
            }
        }
    }
}
