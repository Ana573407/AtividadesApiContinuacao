using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using AtivApiContinu.Models;

namespace AtivApiContinu.Controllers
{
    [ApiController]
    [Route("produtos")]
    public class ProdutosFilController : ControllerBase
    {
  
        private static List<Produto> produtos = new List<Produto>();

     
        [HttpGet]
        public IActionResult GetProdutos([FromQuery] decimal? minPreco, [FromQuery] decimal? maxPreco)
        {
            var resultado = produtos.AsEnumerable();

            if (minPreco.HasValue)
                resultado = resultado.Where(p => p.Preco >= minPreco.Value);

            if (maxPreco.HasValue)
                resultado = resultado.Where(p => p.Preco <= maxPreco.Value);

            return Ok(resultado);
        }

     
        [HttpGet("{id}")]
        public IActionResult GetProdutoPorId(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
                return NotFound("Produto não encontrado.");

            return Ok(produto);
        }

 
        [HttpPost]
        public IActionResult AdicionarProduto([FromBody] Produto novoProduto)
        {
            novoProduto.Id = produtos.Count > 0 ? produtos.Max(p => p.Id) + 1 : 1;
            produtos.Add(novoProduto);
            return CreatedAtAction(nameof(GetProdutoPorId), new { id = novoProduto.Id }, novoProduto);
        }
    }
}
