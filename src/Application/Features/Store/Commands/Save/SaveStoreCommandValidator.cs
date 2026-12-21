using Domain.Aggregates;
using FluentValidation;

namespace Application.Features.Store.Commands.Save;

public sealed class SaveStoreCommandValidator : AbstractValidator<SaveStoreCommand>
{
    public SaveStoreCommandValidator()
    {
        RuleFor(c => c.UserId)
            .NotEmpty();

        RuleFor(c => c.ExpectedVersion)
            .GreaterThanOrEqualTo(0);

        RuleFor(c => c.Ciphertext)
            .NotNull()
            .Must(c => AccountStore.AllowedSizes.Contains(c.Length))
            .WithMessage("The ciphertext must be padded to one of the allowed sizes.");

        RuleFor(c => c.RecoveryBox)
            .NotNull()
            .Must(b => b.Length is > 0 and <= AccountStore.MaxRecoveryBoxLength)
            .WithMessage($"The recovery box must be between 1 and {AccountStore.MaxRecoveryBoxLength} bytes.");
    }
}
