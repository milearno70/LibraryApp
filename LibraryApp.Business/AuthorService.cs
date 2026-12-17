using LibraryApp.DataAccess;
using LibraryApp.Entities;
using System.Collections.Generic;

namespace LibraryApp.Business
{
    public class AuthorService
    {
        private readonly IBaseRepository<Author> _repo;

        public AuthorService()
        {
            _repo = new AuthorRepository();
        }

        public List<Author> GetAll() => _repo.GetAll();
        public Author GetById(int id) => _repo.GetById(id);
        public void Add(Author author) => _repo.Add(author);
        public void Update(Author author) => _repo.Update(author);
        public void Delete(int id) => _repo.Delete(id);
    }
}