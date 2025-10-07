using ProyectoDistribuidora2025.Models;
using Supabase;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoDistribuidora2025.Services
{
    public class ProductoService
    {
        private readonly SupabaseService _supabase = SupabaseService.Instance;

        public async Task<ObservableCollection<Producto>> GetAllProductosAsync()
        {
            var client = await _supabase.GetClientAsync();
            var resp = await client.From<Producto>().Get();
            // Cargar también categoría
            var list = new ObservableCollection<Producto>();
            foreach (var p in resp.Models)
            {
                var catResp = await client
                    .From<Categoria>()
                    .Filter("idcategoria", Postgrest.Constants.Operator.Equals, p.IdCategoria.ToString())
                    .Get();
                if (catResp.Models.Any())
                    p.Categoria = catResp.Models.First();
                list.Add(p);
            }
            return list;
        }

        public async Task<bool> CreateProductoAsync(Producto producto)
        {
            var client = await _supabase.GetClientAsync();
            // no pongas producto.Categoria = null aquí; pero SÍ deja producto.Imagen
            var resp = await client.From<Producto>().Insert(producto);
            return resp.Models.Any();
        }

        public async Task<bool> UpdateProductoAsync(Producto producto)
        {
            var client = await _supabase.GetClientAsync();
            var resp = await client
                .From<Producto>()
                .Where(x => x.IdProd == producto.IdProd)
                .Update(producto);
            return resp.Models.Any();
        }

        public async Task<bool> DeleteProductoAsync(string idProd)
        {
            var client = await _supabase.GetClientAsync();
            await client.From<Producto>()
                .Where(x => x.IdProd == idProd)
                .Delete();
            return true;
        }

        public async Task<List<Categoria>> GetAllCategoriasAsync()
        {
            var client = await _supabase.GetClientAsync();
            var resp = await client.From<Categoria>().Get();
            return resp.Models.ToList();
        }
    }
}
