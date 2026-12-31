
namespace AppLogic.DTOs;

public sealed record CreateProfessionalAccountRequest(
    string Phone,
    string FullName);