namespace DividaApi.Models;
using System.Text.Json.Serialization;


    public class Divida
    {
        public Guid Id { get; set; }
        public TipoDivida Tipo { get; set; }
        public string Descricao { get; set; } 
        public decimal Valor { get; set; } 
        public DateTime DataVencimento { get; set; } 
        public bool Pago { get; set; } 
        public Guid ContribuinteId{ get; set; }

        [JsonIgnore]
        public virtual Contribuinte Contribuinte { get; set; } 
    }
