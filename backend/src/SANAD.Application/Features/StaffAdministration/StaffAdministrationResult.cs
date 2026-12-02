namespace SANAD.Application.Features.StaffAdministration;

public enum StaffAdministrationFailure
{
    None,
    InvalidRequest,
    NotFound,
    Conflict
}

public sealed record StaffAdministrationResult<T>(
    T? Data,
    StaffAdministrationFailure Failure,
    string? Error)
{
    public bool Succeeded => Failure == StaffAdministrationFailure.None;

    public static StaffAdministrationResult<T> Success(T data) =>
        new(data, StaffAdministrationFailure.None, null);

    public static StaffAdministrationResult<T> Invalid(string error) =>
        new(default, StaffAdministrationFailure.InvalidRequest, error);

    public static StaffAdministrationResult<T> NotFound(string error) =>
        new(default, StaffAdministrationFailure.NotFound, error);

    public static StaffAdministrationResult<T> Conflict(string error) =>
        new(default, StaffAdministrationFailure.Conflict, error);
}
