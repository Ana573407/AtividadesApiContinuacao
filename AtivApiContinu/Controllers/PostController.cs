using AtivApiContinu.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtivApiContinu.Controllers
{
    [ApiController]
    [Route("usuario")]
    public class PostController : ControllerBase
    {
        [HttpPost("cadastrar")]
        public IActionResult Cadastrar([FromBody] Usuario usuario)
        {
          
            var resposta = new
            {
                mensagem = $"Usuário {usuario.Nome} cadastrado com sucesso, idade: {usuario.Idade}"
            };

            return Ok(resposta);
        }
    }
}
