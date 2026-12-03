using Domain.Enitties.IO;

namespace Application.IRepositories.IO
{
    public interface IIOPlugRepository : IGenericRepository<PlugItem>
    {
        public Task<List<PlugItem>> GetPlugItemsByIOId(int ioId);
        public Task DeletePortByIoId(int ioId);
    }
}
