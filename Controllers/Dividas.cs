using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DividaApi.Data;
using DividaApi.Models; 
using DividaApi.DTOs;

namespace DividaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DividasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DividasController(ApplicationDbContext context)
        {
            _context = context;
        }

    
        [HttpPost]
        public async Task<IActionResult> CreateDivida(DividaRequest requestDto)
        {
   
            var contribuinte = await _context.Contribuintes.FindAsync(requestDto.ContribuinteId);
            if (contribuinte == null)
            {
                return BadRequest("Contribuinte não encontrado.");
            }

            var divida = new Divida
            {
                Tipo = requestDto.Tipo,
                Descricao = requestDto.Descricao,
                Valor = requestDto.Valor,
                DataVencimento = requestDto.DataVencimento,
                Pago = requestDto.Pago,
                ContribuinteId = requestDto.ContribuinteId
            };

            _context.Dividas.Add(divida);
            await _context.SaveChangesAsync();

            var responseDto = new DividaResponse
            {
                Id = divida.Id,
                Tipo = divida.Tipo,
                Descricao = divida.Descricao,
                Valor = divida.Valor,
                DataVencimento = divida.DataVencimento,
                Pago = divida.Pago,
                ContribuinteId = divida.ContribuinteId
            };

            return Ok(responseDto);
        }


        [HttpGet]
        public async Task<IActionResult> GetDividas()
        {
            var dividas = await _context.Dividas
                .Select(d => new DividaResponse
                {
                    Id = d.Id,
                    Tipo = d.Tipo,
                    Descricao = d.Descricao,
                    Valor = d.Valor,
                    DataVencimento = d.DataVencimento,
                    Pago = d.Pago,
                    ContribuinteId = d.ContribuinteId
                })
                .ToListAsync();

            return Ok(dividas);
        }
    }
}