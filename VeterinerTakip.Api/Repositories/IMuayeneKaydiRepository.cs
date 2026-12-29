using VeterinerTakip.Api.Entities;

namespace VeterinerTakip.Api.Repositories
{
    public interface IMuayeneKaydiRepository : IGenericRepository<MuayeneKaydi>
    {
        Task<List<MuayeneKaydi>> GetAllWithNotlarAsync();
        Task<MuayeneKaydi?> GetByIdWithNotlarAsync(int id);
    }
}