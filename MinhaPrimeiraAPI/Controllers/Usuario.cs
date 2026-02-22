using Microsoft.AspNetCore.Mvc;
using MinhaPrimeiraAPI.Models;

namespace MinhaPrimeiraAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class UsuarioController : ControllerBase
{
    [HttpGet("getUsuarios")]
    public Usuario GetUsuarios()
    {
        var usuario = new Usuario
        {
            Nome = "Samuka",
            Email = "samuka@gmail.com",
            Idade = 10,
        };

        return usuario;
    }
}

