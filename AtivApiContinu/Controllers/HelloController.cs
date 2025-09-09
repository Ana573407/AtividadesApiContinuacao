using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace AtivApiContinu.Controllers
{
    [ApiController]
    [Route("hello")]
    public class HelloController:ControllerBase
    {
        
        [HttpGet]
        public IActionResult GetMensagem()
        {
            var resposta = new { mensagem = "ola, mundo!" };
            return Ok(resposta);
        }

        [HttpGet("apresentar/{nome}")]
        public IActionResult Apresentar(string nome)
        {
            var resposta = new { mensagem = $"ola, meu nome é {nome}" };
            return Ok(resposta);
        }
    }
}