using Microsoft.AspNetCore.Mvc;
using ApiEvento.Models;
using ApiEvento.Services;

namespace ApiEvento.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InscricaoController : ControllerBase
    {
        private static InscricaoService service = new InscricaoService();

        // consulta por email
        [HttpGet]
        public IActionResult Buscar([FromQuery] string email)
        {
            try
            {
                var resultado = service.BuscarPorEmail(email);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // criar inscrição
        [HttpPost]
        public IActionResult Criar([FromBody] Inscricao inscricao)
        {
            try
            {
                service.Adicionar(inscricao);
                return Ok("Inscrição realizada com sucesso");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}