using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using AtividadeH1;
using AtividadeH1.Dtos;
using System.Reflection.PortableExecutable;

namespace AtividadeH1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoaController : ControllerBase
    {
        [HttpPost("calcular-imc")]
        public IActionResult CalcularIMC([FromBody] Pessoa pessoa)
        {
            if (pessoa.Altura <= 0 || pessoa.Peso <= 0)
                return BadRequest("Peso e altura devem ser maiores que zero.");

            double imc = pessoa.Peso / (pessoa.Altura * pessoa.Altura);

            return Ok(new
            {
                Nome = pessoa.Nome,
                Peso = pessoa.Peso,
                Altura = pessoa.Altura,
                IMC = Math.Round(imc, 2)
            });
        }
        [HttpGet("consulta-tabela-imc")]
        public IActionResult ConsultaTabelaIMC(double imc)
        {
            string descricao;

            if (imc < 18.5)
                descricao = "Abaixo do peso";
            else if (imc < 25)
                descricao = "Peso normal";
            else if (imc < 30)
                descricao = "Sobrepeso";
            else if (imc < 35)
                descricao = "Obesidade Grau I";
            else if (imc < 40)
                descricao = "Obesidade Grau II";
            else
                descricao = "Obesidade Grau III";
            return Ok(new
            {
                IMC = imc,
                Classificacao = descricao
            });
        }
    }
}