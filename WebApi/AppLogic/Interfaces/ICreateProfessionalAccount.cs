using AppLogic.DTOs;      
namespace AppLogic.Interfaces;      

public interface ICreateProfessionalAccount    
{
    Task<CreateProfessionalAccountResult>     
    ExecuteAsync(                   
        CreateProfessionalAccountRequest request,
        string oid,
        string email,     
        CancellationToken cancellationToken);   
}



    