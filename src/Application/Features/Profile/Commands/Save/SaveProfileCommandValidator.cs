using FluentValidation;

namespace Application.Features.Profile.Commands.Save;

public sealed class SaveProfileCommandValidator : AbstractValidator<SaveProfileCommand>
{
    public SaveProfileCommandValidator()
    {
        RuleFor(c => c.UserId)
            .NotEmpty();

        RuleFor(c => c.Version)
            .NotNull()
            .Length(Domain.Aggregates.Profile.VersionLength)
            .Must(v => v.All(char.IsAsciiHexDigitLower))
            .WithMessage($"The version must be {Domain.Aggregates.Profile.VersionLength} lowercase hex characters.");

        RuleFor(c => c.Ciphertext)
            .NotNull()
            .Must(c => c.Length is > 0 and <= Domain.Aggregates.Profile.MaxCiphertextLength)
            .WithMessage($"The ciphertext must be between 1 and {Domain.Aggregates.Profile.MaxCiphertextLength} bytes.");

        RuleFor(c => c.Avatar)
            .Must(a => a is null || a.Length is > 0 and <= Domain.Aggregates.Profile.MaxAvatarLength)
            .WithMessage($"The avatar must be between 1 and {Domain.Aggregates.Profile.MaxAvatarLength} bytes.");
    }
}
