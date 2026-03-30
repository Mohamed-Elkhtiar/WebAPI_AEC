namespace WebAPI_AEC.Repository
{
    public interface IRepository<T>
    {
        void Add(T Entity);
        void Update(T Entity);
        List<T> GetAll();

        T GetById(int id);

        void Delete(T obj);
        void Save();

    }
}
