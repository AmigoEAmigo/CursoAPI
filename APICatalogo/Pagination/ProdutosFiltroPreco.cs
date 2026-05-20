namespace APICatalogo.Pagination
{
    public class ProdutosFiltroPreco : QueryStringPagination
    {
        public decimal? Preco {  get; set; }
        public string? PrecoCriterio { get; set; } //"maior", "menor" ou "igual"
    }
}
