namespace DividaApi.DTOs;
using DividaApi.Models;

    public class DividaResponse
{
        public TipoDivida Tipo { get; set; }
        public Guid Id { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public bool Pago { get; set; }
        public Guid ContribuinteId { get; set; }
    }
