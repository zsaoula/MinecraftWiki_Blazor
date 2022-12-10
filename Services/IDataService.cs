using SaveYourServer.Models;

namespace SaveYourServer.Services
{
    public interface IDataService
    {
        Task Add(ServerModel model);

        Task<int> Count();

        Task<List<Server>> List(int currentPage, int pageSize);
    }
}
