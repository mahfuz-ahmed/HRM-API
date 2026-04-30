using HRM.Application.Common.Interfaces;
using HRM.Application.IRepository.Authentication;
using HRM.Application.IRepository.SaaS;
using HRM.Domain.Models.Entity.SaaSModule;
using MediatR;
using ErrorOr;

namespace HRM.Application.SaaS.Commands
{
    public record UpgradeSubscriptionCommand(int CompanyId, int PlanId, string StripeToken) : IRequest<ErrorOr<Subscription>>;

    public class UpgradeSubscriptionCommandHandler : IRequestHandler<UpgradeSubscriptionCommand, ErrorOr<Subscription>>
    {
        private readonly ISubscriptionRepository _repository;
        private readonly ITokenUser _tokenUser;
        private readonly IPaymentService _paymentService;

        public UpgradeSubscriptionCommandHandler(ISubscriptionRepository repository, ITokenUser tokenUser, IPaymentService paymentService)
        {
            _repository = repository;
            _tokenUser = tokenUser;
            _paymentService = paymentService;
        }

        public async Task<ErrorOr<Subscription>> Handle(UpgradeSubscriptionCommand request, CancellationToken cancellationToken)
        {
            var plan = await _repository.GetPlanByIdAsync(request.PlanId);
            if (plan == null) return Error.NotFound("SaaS.PlanNotFound", "The requested subscription plan does not exist");

            // Use IPaymentService (Stripe) to process the payment
            long amountInCents = 9900; // Example: $99.00
            bool paymentSuccess = await _paymentService.ProcessPaymentAsync(request.StripeToken, "usd", amountInCents, $"Upgrade Plan {plan.Id}");
            if (!paymentSuccess) return Error.Validation("SaaS.PaymentFailed", "Payment processing failed");

            // Cancel old active subscription
            var existingSub = await _repository.GetByCompanyIdAsync(request.CompanyId);
            if (existingSub != null)
            {
                existingSub.IsCanceled = true;
                await _repository.UpdateAsync(existingSub);
            }

            var newSub = new Subscription
            {
                CompanyId = request.CompanyId,
                PlanId = request.PlanId,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddYears(1), // Assume Annual by default for scaffolding
                IsCanceled = false,
                LastPaymentStatus = "Paid - Stripe",
                CreatedBy = int.Parse(_tokenUser.GetUserId() ?? "1"),
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(newSub);
            return newSub;
        }
    }
}

