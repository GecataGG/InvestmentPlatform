namespace InvestmentPlatform.Data.Repositories.Interfaces
{
    /// Общи операции за всяка таблица.
    public interface IRepository<T> where T : class
    {
        IQueryable<T> All();                     // с проследяване – за промени
        IQueryable<T> AllAsNoTracking();         // само за четене – по-бързо

        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();

        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        void Update(T entity);
        void Delete(T entity);
    }
}