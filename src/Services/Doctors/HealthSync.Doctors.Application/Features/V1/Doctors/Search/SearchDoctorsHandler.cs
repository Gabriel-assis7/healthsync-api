using FluentValidation;
using HealthSync.Doctors.Application.Abstractions;
using HealthSync.Doctors.Application.Contracts;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Search;

public sealed class SearchDoctorsHandler(
    IDoctorRepository doctorRepository,
    IValidator<SearchDoctorsRequest> validator)
{
    public async Task<IReadOnlyList<DoctorResponse>> HandleAsync(SearchDoctorsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var doctors = await doctorRepository.SearchAsync(request.Query, cancellationToken);
        return doctors.Select(DoctorResponse.From).ToArray();
    }
}
