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
            Nome = "Gabi",
            Email = "gabi@gmail.com",
            Idade = 25,
        };

        return usuario;
    }
}

