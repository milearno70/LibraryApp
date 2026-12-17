using LibraryApp.Business;
using LibraryApp.Entities;
using System;

namespace LibraryApp.UI
{
    class Program
    {
        static void Main(string[] args)
        {
            var authorService = new AuthorService();
            var bookService = new BookService();
            var memberService = new MemberService();
            var loanService = new LoanService();

            Console.WriteLine("Authors:");
            foreach (var a in authorService.GetAll())
            {
                Console.WriteLine($"{a.Id} - {a.FullName} ({a.BirthYear})");
            }

            Console.WriteLine("\nBooks:");
            foreach (var b in bookService.GetAll())
            {
                Console.WriteLine($"{b.Id} - {b.Title} ({b.PublishedYear}) AuthorId: {b.AuthorId}");
            }

            Console.WriteLine("\nMembers:");
            foreach (var m in memberService.GetAll())
            {
                Console.WriteLine($"{m.Id} - {m.FullName} | {m.Email}");
            }

            Console.WriteLine("\nLoans:");
            foreach (var l in loanService.GetAll())
            {
                Console.WriteLine($"{l.Id} - BookId: {l.BookId}, MemberId: {l.MemberId}, Loan: {l.LoanDate:yyyy-MM-dd}, Return: {(l.ReturnDate.HasValue ? l.ReturnDate.Value.ToString("yyyy-MM-dd") : "-")}");
            }

            Console.ReadLine();
        }
    }
}