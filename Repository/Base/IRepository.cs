namespace EF_Core_A02.Repository.Base;

internal interface IRepository<T> where T : class
{
    void Add(T entity);
    IEnumerable<T> GetAll();
    void Update(T entity);
    void Delete(int id);
}
