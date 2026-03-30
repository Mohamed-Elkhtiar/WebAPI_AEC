using WebAPI_AEC.Models;

namespace WebAPI_AEC.Repository
{
    public interface ICategoryRepository :IRepository<Category>
    {
        List<Category> GetbyName(string name);
    }
}
