using WebAPI_AEC.Models;

namespace WebAPI_AEC.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        Context context;
        public CategoryRepository(Context _context)
        {
            this.context = _context;
        }
        public void Add(Category Entity)
        {
            context.Add(Entity);
        }
        public void Update(Category Entity)
        {
            context.Update(Entity);
        }

        public void Delete(Category d)
        {
           context.Categories.Remove(d);
          
        }

        public List<Category> GetAll()
        {
            return context.Categories.ToList();
        }

        public Category GetById(int id)
        {
           return context.Categories.FirstOrDefault(x => x.Id == id);
        }

        public void Save()
        {
           context.SaveChanges();
        }

        public  List<Category> GetbyName(string name)
        {
            return context.Categories.Where(c=>c.Name==name).ToList();
        }
    }
}
