using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace AtivApiContinu.Controllers
{
    [ApiController]
    [Route("calcular")]
    public class CalculadoraController : ControllerBase
    {
        public IActionResult Calcular([FromQuery] decimal a, [FromQuery] decimal b)
        {
            if (b == 0)
            {
                return BadRequest(new { mensagem = "Divisão por zero não é permitida." });
            }
            var resultado = new
            {
                Soma = a + b,
                Subtracao = a - b,
                Divisao = a / b,
                Multiplicacao = a * b,
            };
            return Ok(resultado);
        }
    }
}