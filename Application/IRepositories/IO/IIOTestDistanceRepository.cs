using Domain.Enitties.IO;

namespace Application.IRepositories.IO
{
    public interface IIOTestDistanceRepository : IGenericRepository<TestDistance>
    {
        public Task<List<TestDistance>> GetTestDistanceByIOId(int ioId);
        public Task DeleteTestDistanceByIOId(int id);
    }
}
