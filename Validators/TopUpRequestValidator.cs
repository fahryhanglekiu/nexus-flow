using FluentValidation;
using nexus_flow.DTOs.Users;

namespace nexus_flow.Validators;

public class TopUpRequestValidator : AbstractValidator<TopUpRequest>
{
    public TopUpRequestValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}
