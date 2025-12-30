using Dapper;
using LibraryApiWithDapper.Data;
using LibraryApiWithDapper.DTOs;
using LibraryApiWithDapper.Models;

namespace LibraryApiWithDapper.Repositorie
{
    public class BookRepository : IBookRepository
    {
        private readonly DapperContext _context;

        public BookRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            var sql = @"
                SELECT b.BookId, b.Title, b.Genre,
                       a.AuthorId, a.Name
                FROM Books b
                INNER JOIN Authors a ON b.AuthorId = a.AuthorId";

            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<Book, Author, Book>(
                sql,
                (book, author) =>
                {
                    book.Author = author;
                    return book;
                },
                splitOn: "AuthorId"
            );
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            var sql = @"
                SELECT b.BookId, b.Title, b.Genre,
                       a.AuthorId, a.Name
                FROM Books b
                INNER JOIN Authors a ON b.AuthorId = a.AuthorId
                WHERE b.BookId = @Id";

            using var connection = _context.CreateConnection();

            return (await connection.QueryAsync<Book, Author, Book>(
                sql,
                (book, author) =>
                {
                    book.Author = author;
                    return book;
                },
                new { Id = id },
                splitOn: "AuthorId"
            )).FirstOrDefault();
        }

        public async Task CreateAsync(BookCreateDto book)
        {
            var sql = @"
                DECLARE @AuthorId INT;

                INSERT INTO Authors (Name)
                VALUES (@AuthorName);

                SET @AuthorId = SCOPE_IDENTITY();

                INSERT INTO Books (Title, Genre, AuthorId)
                VALUES (@Title, @Genre, @AuthorId);
            ";

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(sql, book);
        }

        public async Task UpdateAsync(int id, BookUpdateDto book)
        {
            var sql = @"
                UPDATE Books
                SET Title = @Title,
                    Genre = @Genre
                WHERE BookId = @Id";

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(sql, new
            {
                Id = id,
                book.Title,
                book.Genre
            });
        }

        public async Task DeleteAsync(int id)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(
                "DELETE FROM Books WHERE BookId = @Id",
                new { Id = id });
        }
    }
}
