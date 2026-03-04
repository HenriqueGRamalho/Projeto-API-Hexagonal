using Microsoft.AspNetCore.Mvc;
using ProjetoHexagonal.Application;
using ProjetoHexagonal.Domain;

namespace ProjetoHexagonal.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunoController : ControllerBase
    {
        private readonly AlunoService _service;

        public AlunoController(AlunoService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Post([FromBody] Aluno aluno)
        {
            _service.Matricular(aluno.FirstName, aluno.Email);
            return Created("", aluno);
        }

        [HttpGet]
        public IActionResult GetAll() {
            var alunos = _service.Listar();
            return Ok(alunos);

        }

        [HttpGet("email/{Email}")]
        public IActionResult GetByEmail(string Email) {
            var aluno = _service.GetByEmail(Email);
            return Ok(aluno);   
        }
    }
}
