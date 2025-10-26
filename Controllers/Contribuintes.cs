using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DividaApi.Data;
using DividaApi.Models;
using DividaApi.DTOs;


namespace DividaApi.Controllers
{
  [Route("api/[controller]")]
    [ApiController]
    public class ContribuintesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ContribuintesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
       public async Task<IActionResult> Contribuinte(ContribuinteRequest requestDto)
        {
            if (!Regex.IsMatch(requestDto.Nome, @"^[a-zA-ZáàâãéèêíïóôõöúçñÁÀÂÃÉÈÊÍÏÓÔÕÖÚÇÑ\s]+$"))
            {
                ModelState.AddModelError("Nome", "O nome deve conter apenas letras, acentos e espaços.");
            }

            var cpfCnpjLimpo = requestDto.CpfCnpj
                .Replace(".", "").Replace("-", "").Replace("/", "");

            if (string.IsNullOrWhiteSpace(cpfCnpjLimpo))
            {
                 ModelState.AddModelError("CpfCnpj", "O CPF/CNPJ é obrigatório.");
            }
            else if (!Regex.IsMatch(cpfCnpjLimpo, @"^[0-9]+$"))
            {
                ModelState.AddModelError("CpfCnpj", "O CPF/CNPJ possui caracteres inválidos. Apenas números e os símbolos '.', '-', '/' são permitidos.");
            }
            else if (cpfCnpjLimpo.Length != 11 && cpfCnpjLimpo.Length != 14)
            {
                ModelState.AddModelError("CpfCnpj", "O CPF/CNPJ deve ter 11 dígitos (CPF) ou 14 dígitos (CNPJ) após a remoção dos símbolos.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); 
            }
            

            var contribuinte = new Contribuinte
            {
                Nome = requestDto.Nome,
                CpfCnpj = cpfCnpjLimpo 
            };

       
            _context.Contribuintes.Add(contribuinte);
            await _context.SaveChangesAsync();

  
            var responseDto = new ContribuinteResponse
            {
                Id = contribuinte.Id,
                Nome = contribuinte.Nome,
                CpfCnpj = contribuinte.CpfCnpj 
            };

            return CreatedAtAction(nameof(GetContribuinte), new { id = contribuinte.Id }, responseDto);
        }
        [HttpGet]
        public async Task<IActionResult> GetContribuintes()
        {
            var contribuintes = await _context.Contribuintes

                .Select(c => new ContribuinteResponse 
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    CpfCnpj = c.CpfCnpj
                })
                .ToListAsync();

            return Ok(contribuintes);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetContribuinte(Guid id)
        {
            var contribuinte = await _context.Contribuintes
                .Include(c => c.Dividas) 
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contribuinte == null) return NotFound();

 
            var responseDto = new ContribuinteComDividasResponse
            {
                Id = contribuinte.Id,
                Nome = contribuinte.Nome,
                CpfCnpj = contribuinte.CpfCnpj,
                Dividas = contribuinte.Dividas.Select(d => new DividaResponse
                {
                    Id = d.Id,
                    Descricao = d.Descricao,
                    Valor = d.Valor,
                    DataVencimento = d.DataVencimento,
                    Pago = d.Pago,
                    ContribuinteId = d.ContribuinteId
                }).ToList()
            };

            return Ok(responseDto);
        }
    }
}