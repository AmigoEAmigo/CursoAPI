using APICatalogo.Context;
using APICatalogo.Models;
using APICatalogo.Pagination;

namespace APICatalogo.Repositories;

public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<PagedList<Categoria>> GetCategoriasAsync(CategoriasParameters categoriasParams)
    {
        var categorias = await GetAllAsync();
        var categoriasOrdenadas = categorias.OrderBy(c => c.CategoriaId).AsQueryable();
        
        var resultado = PagedList<Categoria>.ToPagedList(categoriasOrdenadas, categoriasParams.PageSize, categoriasParams.PageNumber);
        return resultado;
    }
    public async Task<PagedList<Categoria>> GetCategoriasFiltroNomeAsync(CategoriaFiltroNome categoriasFiltroParams)
    {
        var categorias = await GetAllAsync();

        if (!String.IsNullOrEmpty(categoriasFiltroParams.Nome))
        {
           categorias = categorias.Where(c => c.Nome!.Contains(categoriasFiltroParams.Nome));
        }
        var categoriasFiltradas = PagedList<Categoria>.ToPagedList(categorias.AsQueryable(), categoriasFiltroParams.PageSize, categoriasFiltroParams.PageNumber);
        return categoriasFiltradas;
    }
}
