using LibraryApiWithDapper.DTOs;
using LibraryApiWithDapper.Models;

namespace LibraryApiWithDapper.Repositorie
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book> GetByIdAsync(int id);
        Task CreateAsync(BookCreateDto book);
        Task UpdateAsync(int id, BookUpdateDto book);
        Task DeleteAsync(int id);
    }
}
