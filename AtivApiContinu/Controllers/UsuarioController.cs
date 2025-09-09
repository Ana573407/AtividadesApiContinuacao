using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace AtivApiContinu.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController:ControllerBase
    {
        [HttpGet("idade/{nome}/{dataNascimento}")]
        public IActionResult CalcularIdade(string nome, DateTime dataNascimento)
        {
            var hoje = DateTime.Today;
            var idade = hoje.Year - dataNascimento.Year;

        
            if (dataNascimento.Date > hoje.AddYears(-idade))
            {
                idade--;
            }

            var resposta = new
            {
                nome,
                idade
            };

            return Ok(resposta);
        }
    }
}