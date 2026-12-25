using DeLaSur.Application.Abstractions.Payments;
using Microsoft.Extensions.Configuration;

namespace DeLaSur.Infrastructure.Payments;

internal sealed class StoreCheckoutSettings(IConfiguration configuration) : IStoreCheckoutSettings
{
    public bool BypassPaymentGateway => configuration.GetValue<bool>("StoreCheckout:BypassPaymentGateway");
}
