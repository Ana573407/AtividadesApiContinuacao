using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace AtivApiContinu.Controllers
{
    [ApiController]
    [Route("atualizar")]
    public class AtualizarUsuarioController : ControllerBase
    {

        private static List<Usuario> usuarios = new List<Usuario>
        {
            new Usuario { Id = 1, Nome = "Ana", Idade = 20 },
            new Usuario { Id = 2, Nome = "Pedro", Idade = 30 }
        };

        
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Usuario usuarioAtualizado)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound("Usuário não encontrado");
            }

            usuario.Nome = usuarioAtualizado.Nome;
            usuario.Idade = usuarioAtualizado.Idade;

            return Ok(usuario);
        }
    }

   
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
    }
}
