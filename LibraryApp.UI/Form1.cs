using LibraryApp.Business;
using LibraryApp.Entities;
using System;
using System.Windows.Forms;

namespace LibraryApp.UI
{
    public partial class Form1 : Form
    {
        private readonly AuthorService _authorService = new AuthorService();
        private readonly BookService _bookService = new BookService();
        private readonly MemberService _memberService = new MemberService();
        private readonly LoanService _loanService = new LoanService();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvData.DataSource = _authorService.GetAll();
        }

        private void btnAuthors_Click(object sender, EventArgs e)
        {
            dgvData.DataSource = _authorService.GetAll();
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            dgvData.DataSource = _bookService.GetAll();
        }

        private void btnMembers_Click(object sender, EventArgs e)
        {
            dgvData.DataSource = _memberService.GetAll();
        }

        private void btnLoans_Click(object sender, EventArgs e)
        {
            dgvData.DataSource = _loanService.GetAll();
        }

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAuthorName.Text))
            {
                MessageBox.Show("Ad bos ola bilmez");
                return;
            }

            int? year = null;
            if (int.TryParse(txtBirthYear.Text, out int parsedYear))
            {
                year = parsedYear;
            }

            _authorService.Add(new Author
            {
                FullName = txtAuthorName.Text,
                BirthYear = year
            });

            dgvData.DataSource = _authorService.GetAll();
            txtAuthorName.Clear();
            txtBirthYear.Clear();
        }

        private void btnDeleteAuthor_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null)
                return;

            int id = Convert.ToInt32(dgvData.CurrentRow.Cells["Id"].Value);
            _authorService.Delete(id);
            dgvData.DataSource = _authorService.GetAll();
        }
    }
}