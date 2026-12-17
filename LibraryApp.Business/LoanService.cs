using LibraryApp.DataAccess;
using LibraryApp.Entities;
using System.Collections.Generic;

namespace LibraryApp.Business
{
    public class LoanService
    {
        private readonly IBaseRepository<Loan> _repo;

        public LoanService()
        {
            _repo = new LoanRepository();
        }

        public List<Loan> GetAll() => _repo.GetAll();
        public Loan GetById(int id) => _repo.GetById(id);
        public void Add(Loan loan) => _repo.Add(loan);
        public void Update(Loan loan) => _repo.Update(loan);
        public void Delete(int id) => _repo.Delete(id);
    }
}