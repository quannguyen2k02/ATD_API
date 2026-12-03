using Domain.Enitties.IO;

namespace Application.IRepositories.IO
{
    public interface IIOVccdRepository : IGenericRepository<VccdItem>
    {
        public Task<List<VccdItem>> GetVccdByIOId(int ioId);
        public Task DeleteVccdByIOId(int id);
    }
}
