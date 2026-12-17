using LibraryApp.DataAccess;
using LibraryApp.Entities;
using System.Collections.Generic;

namespace LibraryApp.Business
{
    public class BookService
    {
        private readonly IBaseRepository<Book> _repo;

        public BookService()
        {
            _repo = new BookRepository();
        }

        public List<Book> GetAll() => _repo.GetAll();
        public Book GetById(int id) => _repo.GetById(id);
        public void Add(Book book) => _repo.Add(book);
        public void Update(Book book) => _repo.Update(book);
        public void Delete(int id) => _repo.Delete(id);
    }
}