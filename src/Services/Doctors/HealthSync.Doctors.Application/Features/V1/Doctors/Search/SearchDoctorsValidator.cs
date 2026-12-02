using FluentValidation;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Search;

public sealed class SearchDoctorsValidator : AbstractValidator<SearchDoctorsRequest>
{
    public SearchDoctorsValidator()
    {
        RuleFor(request => request.Query).NotEmpty().MinimumLength(2).MaximumLength(100);
    }
}
