using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace AtivApiContinu.Controllers
{
    [ApiController]
    [Route("tabuada")]

    public class TabuadaController : ControllerBase
    {
        [HttpGet("{numero}")]
        public IActionResult GetTabuada(int numero)
        {
            var tabuada = new List<string>();
            for (int i = 1; i <= 10; i++)
            {
                tabuada.Add($"{numero} x {i} = {numero * i}");
            }

            return Ok(tabuada);
        }
    }
}
        

