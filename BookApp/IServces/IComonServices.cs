using BookApp.DTO_s;

namespace BookApp.Servces
{
    public interface IComonServices<T>
    {
        public List<string> Errors {  get; }
        Task<IEnumerable<T>> Get();
        Task<T> Add(T dto);
        Task<T> Update(int id, T dto);
        Task<T> Delete(int id);
        Task<T> GetById(int id);

        bool ValidateAdd(T dto);
        bool ValidateUpdate(T dto);
    }
}
