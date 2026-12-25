using System.Net;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Email;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Complaints;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DeLaSur.Application.Complaints;

internal sealed class CreateComplaintCommandValidator : AbstractValidator<CreateComplaintCommand>
{
    public CreateComplaintCommandValidator()
    {
        RuleFor(x => x.ConsumerName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(30);
        RuleFor(x => x.DocumentNumber).NotEmpty().MaximumLength(20).Matches("^[A-Za-z0-9-]+$");
        RuleFor(x => x.Address).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(x => x.RepresentativeName).NotEmpty().When(x => x.IsMinor).MaximumLength(200);
        RuleFor(x => x.RepresentativeAddress).NotEmpty().When(x => x.IsMinor).MaximumLength(300);
        RuleFor(x => x.RepresentativePhone).NotEmpty().When(x => x.IsMinor).MaximumLength(30);
        RuleFor(x => x.RepresentativeEmail).NotEmpty().EmailAddress().When(x => x.IsMinor).MaximumLength(254);
        RuleFor(x => x.GoodType).Must(x => x is "Product" or "Service").WithMessage("Selecciona producto o servicio.");
        RuleFor(x => x.GoodDescription).NotEmpty().MaximumLength(500);
        RuleFor(x => x.ClaimedAmount).GreaterThanOrEqualTo(0).When(x => x.ClaimedAmount.HasValue);
        RuleFor(x => x.Type).Must(x => x is "Claim" or "Complaint").WithMessage("Selecciona reclamo o queja.");
        RuleFor(x => x.Detail).NotEmpty().MinimumLength(10).MaximumLength(2000);
        RuleFor(x => x.Request).NotEmpty().MaximumLength(1000);
    }
}
internal sealed class RespondComplaintCommandValidator : AbstractValidator<RespondComplaintCommand>
{
    public RespondComplaintCommandValidator() { RuleFor(x => x.Id).GreaterThan(0); RuleFor(x => x.Response).NotEmpty().MaximumLength(4000); }
}
internal sealed class ChangeComplaintStatusCommandValidator : AbstractValidator<ChangeComplaintStatusCommand>
{
    public ChangeComplaintStatusCommandValidator() { RuleFor(x => x.Id).GreaterThan(0); RuleFor(x => x.Status).NotEmpty().MaximumLength(30); }
}
