namespace DividaApi.DTOs;
    public class ContribuinteComDividasResponse
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string CpfCnpj { get; set; }
        
        public List<DividaResponse> Dividas { get; set; } = new List<DividaResponse>();
    }
