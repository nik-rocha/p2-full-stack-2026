using Microsoft.AspNetCore.Mvc;
using p2_full_stack_2026.DTO;
using p2_full_stack_2026.Exceptions;
using p2_full_stack_2026.Interfaces;
using p2_full_stack_2026.Services;

namespace p2_full_stack_2026.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmprestimoController : ControllerBase
    {
        private readonly IEmprestimoService _emprestimoService;

        public EmprestimoController(IEmprestimoService emprestimoService)
        {
            _emprestimoService = emprestimoService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var emprestimos = _emprestimoService.GetAll();
            return Ok(emprestimos);
        }

        [HttpGet("abertos")]
        public IActionResult GetByOpened()
        {
            var emprestimos = _emprestimoService.GetByOpened();
            return Ok(emprestimos);
        }

        [HttpGet("{id:int}")] // :int faz a validação do parâmetro id para ser um número inteiro
        public IActionResult GetById(int id)
        {
            try
            {
                var emprestimo = _emprestimoService.GetById(id);
                return Ok(emprestimo);

            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] EmprestimoRequest requisicao)
        {
            try
            {
                var emprestimoCriado = _emprestimoService.Create(requisicao);
                return CreatedAtAction(nameof(GetById), new { id = emprestimoCriado.Id }, emprestimoCriado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}/devolucao")]
        public IActionResult RegistrarDevolucao(int id)
        {
            try
            {
                var emprestimo = _emprestimoService.RegistrarDevolucao(id);
                return Ok(emprestimo);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (BadRequestException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
}
