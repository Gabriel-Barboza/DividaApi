using System.Collections.Generic;

namespace DividaApi.Models
{
    public class Contribuinte
    {
        public Guid Id { get; set; }
        public required string Nome { get; set; } 
        public required string CpfCnpj { get; set; }

        public virtual ICollection<Divida>? Dividas { get; set; } = new List<Divida>();
    }
}