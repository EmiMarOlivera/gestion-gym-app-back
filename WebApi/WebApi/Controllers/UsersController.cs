using Microsoft.AspNetCore.Mvc;
using AppLogic.DTOs;
using WebApi.Security;
using AppLogic.Interfaces;

namespace WebApi.Controllers;

[ApiController]
[Route("users")]
public class UsersController : ControllerBase
{

    private readonly ICreateProfessionalAccount _createProfessionalAccount;

    public UsersController(ICreateProfessionalAccount createProfessionalAccount)
    {
        _createProfessionalAccount = createProfessionalAccount;
    }

    [HttpPost("professional")]
    public async Task<IActionResult> CreateProfessional([FromBody] CreateProfessionalAccountRequest request, CancellationToken cancellationToken)
    {
        var oid = User.GetObjectId();
        var email = User.GetEmail();

        if (string.IsNullOrWhiteSpace(oid) || string.IsNullOrWhiteSpace(email)) return Unauthorized();

        var result = await _createProfessionalAccount.ExecuteAsync(request, oid, email, cancellationToken);

        switch (result.Status)
        {
            case CreateProfessionalAccountStatus.Created:
                return StatusCode(StatusCodes.Status201Created, result.User);
            case CreateProfessionalAccountStatus.AlreadyExists:
                return StatusCode(StatusCodes.Status409Conflict, new { message = "Este usuario ya existe" });
            case CreateProfessionalAccountStatus.InvalidData:
                return StatusCode(StatusCodes.Status400BadRequest, new { message = "Datos inválidos" });

            default:
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error interno del servidor" });
        }


    }
}

