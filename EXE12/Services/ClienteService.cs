using EXE12.Data;
using Microsoft.EntityFrameworkCore;

namespace EXE12.Services
{
    public class ClienteService
    {

        private readonly BestTripContext _context;

        public ClienteService(BestTripContext context)
        {
            _context = context;
        }

        public async Task MarcarExcluidoAsync(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                cliente.DeletedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Cliente>> ListarAtivosAsync() =>
            await _context.Clientes.Where(c => c.DeletedAt == null).ToListAsync();
    }

}


