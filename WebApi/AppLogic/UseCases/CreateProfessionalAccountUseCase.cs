using System.Text.RegularExpressions;
using AppLogic.DTOs;
using AppLogic.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace AppLogic.UseCases;

public sealed class CreateProfessionalAccountUseCase : ICreateProfessionalAccount  
{
    private readonly IUserAccountRepository _repository;

    public CreateProfessionalAccountUseCase(IUserAccountRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreateProfessionalAccountResult> ExecuteAsync(
        CreateProfessionalAccountRequest request,
        string oid,
        string email,
        CancellationToken cancellationToken)
    {
       
        if (!IsValid(request))
            return  CreateProfessionalAccountResult.InvalidData();  

       
        var exists = await _repository.ExistsByOidOrEmailAsync(oid, email, cancellationToken);
        if (exists)
            return CreateProfessionalAccountResult.AlreadyExists(); 

       
        var user = new User
        {
            Email = email,            
            ProviderSubject = oid,  
            FullName = request.FullName.Trim(),         
            Phone = request.Phone.Trim(),            
            Role = UserRole.PersonalTrainer,             
        };
        _repository.Add(user);
await _repository.TrySaveChangesAsync(cancellationToken);

 
        var dto = new CurrentUserDto(user.Id, user.Role, user.FullName, user.Email, null);  
        return CreateProfessionalAccountResult.Created(dto);  
    }

    
    private static bool IsValid(CreateProfessionalAccountRequest request)
    {
      
{
    
    if (string.IsNullOrWhiteSpace(request.FullName)) return false;
    if (request.FullName.Trim().Length < 2) return false;

    
    if (string.IsNullOrWhiteSpace(request.Phone)) return false;
    if (!Regex.IsMatch(request.Phone.Trim(), @"^\+?[\d\s]+$", RegexOptions.None, TimeSpan.FromMilliseconds(100))) return false;
  
    var digits = request.Phone.Count(char.IsDigit);
    if (digits < 8 || digits > 15) return false;

    
    return true;
}
    }
    }
