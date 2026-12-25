namespace DeLaSur.Application.Abstractions.Payments;

public interface IStoreCheckoutSettings
{
    bool BypassPaymentGateway { get; }
}
