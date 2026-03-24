using AulaMetodosHttp.Models;
using Microsoft.AspNetCore.Mvc;

namespace AulaMetodosHttp.Controllers
{
   [ApiController]
   [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        //simulação de um banco de dados em memória
        private static List<Produto> produtos = new();
        
        //GEt : api/produtos
        [HttpGet]
        public ActionResult<IEnumerable<Produto>> Get()
        {
            return Ok(produtos);
        }
        //POST : api/produtos
        [HttpPost]
        public IActionResult Post([FromBody] Produto novoProduto)
        {
            produtos.Add(novoProduto);

            //Retorna 201 Created e o local do novo recurso
            return CreatedAtAction(nameof(Get), new {id = novoProduto.Id }, novoProduto);
            }
        }
}