using Microsoft.EntityFrameworkCore;
using VeterinerTakip.Api.Data;
using VeterinerTakip.Api.Entities;

namespace VeterinerTakip.Api.Repositories
{
    public class EfMuayeneKaydiRepository : EfGenericRepository<MuayeneKaydi>, IMuayeneKaydiRepository
    {
        public EfMuayeneKaydiRepository(VeterinerDbContext context) : base(context)
        {
        }

        public async Task<List<MuayeneKaydi>> GetAllWithNotlarAsync()
        {
            var liste = await _context.MuayeneKayitlari
                .Include(x => x.Notlar)
                .ToListAsync();

            return liste;
        }

        public async Task<MuayeneKaydi?> GetByIdWithNotlarAsync(int id)
        {
            var kayit = await _context.MuayeneKayitlari
                .Include(x => x.Notlar)
                .FirstOrDefaultAsync(x => x.Id == id);

            return kayit;
        }
    }
}