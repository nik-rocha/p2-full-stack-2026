using Microsoft.AspNetCore.Mvc;
using p2_full_stack_2026.DTO;
using p2_full_stack_2026.Interfaces;

namespace p2_full_stack_2026.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class LivroController : ControllerBase
    {
        private readonly ILivroService _livroService;

        public LivroController(ILivroService livroService)
        {
            _livroService = livroService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var livros = _livroService.GetAll();
            return Ok(livros);
        }

        [HttpGet("autor/{autorId:int}")]
        public IActionResult GetByAuthorId(int autorId)
        {
            var livros = _livroService.GetByAuthorId(autorId);
            return Ok(livros);
        }

        [HttpGet("{id:int}")] // :int faz a validação do parâmetro id para ser um número inteiro
        public IActionResult GetById(int id)
        {
            try
            {
                var livro = _livroService.GetById(id);
                return Ok(livro);

            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] LivroRequest requisicao)
        {
            try
            {
                var livroCriado = _livroService.Create(requisicao);
                return CreatedAtAction(nameof(GetById), new { id = livroCriado.Id }, livroCriado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] LivroRequest requisicao)
        {
            try
            {
                var livroAtualizado = _livroService.Update(id, requisicao);
                return Ok(livroAtualizado);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _livroService.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
