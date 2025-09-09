using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace AtivApiContinu.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DataHoraController:ControllerBase
    {
        [HttpGet("ObterDataHoraAtual")]
        public IActionResult ObterDataHoraAtual()
        {
            var obj = new
            {
                Data = DateTime.Now.ToLongDateString(),
                Hora = DateTime.Now.ToShortTimeString(),
            };
            return Ok(obj);
        }

        [HttpGet("Apresentar/{nome}")]
        public IActionResult Apresentar(string nome)
        {
            string mensagem = $"Olá meu nome é {nome}";
            return Ok(new { mensagem });
        }

        [HttpGet("NomeDataDeNascimento/{nome}/{dataNascimento}")]
        public IActionResult NomeDataDeNascimento(string nome, DateTime dataNascimento)
        {
            int idade = DateTime.Now.Year - dataNascimento.Year;
            if (dataNascimento > DateTime.Now.AddYears(-idade)) 
            {
                idade--;
            }

            return Ok(new 
            { 
              Nome = nome, 
              Idade = idade 
            });
        }

    }
}