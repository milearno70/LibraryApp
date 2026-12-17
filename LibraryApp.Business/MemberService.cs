using LibraryApp.DataAccess;
using LibraryApp.Entities;
using System.Collections.Generic;

namespace LibraryApp.Business
{
    public class MemberService
    {
        private readonly IBaseRepository<Member> _repo;

        public MemberService()
        {
            _repo = new MemberRepository();
        }

        public List<Member> GetAll() => _repo.GetAll();
        public Member GetById(int id) => _repo.GetById(id);
        public void Add(Member member) => _repo.Add(member);
        public void Update(Member member) => _repo.Update(member);
        public void Delete(int id) => _repo.Delete(id);
    }
}