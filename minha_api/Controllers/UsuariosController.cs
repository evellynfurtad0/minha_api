using Microsoft.AspNetCore.Mvc;
using ApiModels;
using System.Collections.Generic;

namespace ApiControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        // Lista
        private static List<Usuario> _usuarios = new List<Usuario>
        {
            new Usuario { Id = 1, Nome = "João Silva", Email = "joao@email.com" },
            new Usuario { Id = 2, Nome = "Maria Santos", Email = "maria@email.com" },
            new Usuario { Id = 3, Nome = "Pedro Costa", Email = "pedro@email.com" }
        };
        
        private static int _nextId = 4; 

        [HttpGet]
        public ActionResult<List<Usuario>> GetAll()
        {
            return Ok(_usuarios);
        }

        [HttpGet("{id}")]
        public ActionResult<Usuario> GetById(int id)
        {
            var usuario = _usuarios.Find(u => u.Id == id);
            
            if (usuario == null)
            {
                return NotFound();
            }
            
            return Ok(usuario);
        }

        [HttpPost]
        public ActionResult<Usuario> Create(Usuario usuario)
        {
            usuario.Id = _nextId++;
            _usuarios.Add(usuario);
            
            return CreatedAtAction(nameof(GetById), new { id = usuario.Id }, usuario);
        }

        [HttpPut("{id}")]
        public ActionResult<Usuario> Update(int id, Usuario usuarioUpdate)
        {
            var usuario = _usuarios.Find(u => u.Id == id);
            
            if (usuario == null)
            {
                return NotFound();
            }
            
            usuario.Nome = usuarioUpdate.Nome;
            usuario.Email = usuarioUpdate.Email;
            
            return Ok(usuario);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var usuario = _usuarios.Find(u => u.Id == id);
            
            if (usuario == null)
            {
                return NotFound();
            }
            
            _usuarios.Remove(usuario);
            return NoContent();
        }
    }
}