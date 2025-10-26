namespace DividaApi.DTOs
{
    public class ContribuinteRequest
    {
        public required string Nome { get; set; }
        public required string CpfCnpj { get; set; }
    }
}