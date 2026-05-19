using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace lab5
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

        public class Author
        {
            [Key]
            public int AuthorID { get; set; }
            public string Name { get; set; }
            public virtual ICollection<Books> Books { get; set; }
        }


        public class Books
        {
            [Key]
            public int BookID { get; set; }
            public string Title { get; set; }
            public int AuthorID { get; set; }

            public virtual Author Author { get; set; }
        }


        public class BookDTO
        {
            public int BookID { get; set; }
            public string Title { get; set; }
            public int AuthorID { get; set; }
            public string AuthorsName { get; set; }

            public override string ToString()
            {
                return $"{Title} by {AuthorsName}";
            }

        }




        public void AddAuthorWithBooks(string authorName, String Booktitle)
        {
            using (var context = new BookStoreContext())
            {
                var author = new Author() { Name = authorName };

                var book = new Books()
                {
                    Title = Booktitle,
                    Author = author

                };

                context.Authors.Add(author);

                context.Books.Add(book);
                context.SaveChanges();

            }
        }






        public List<BookDTO> GetAllBooksWithAuthor()
        {
            using (var context = new BookStoreContext())
            {
                var booksWithAuthors = context.Books.Include(x => x.Author)
                    .Select(c => new BookDTO
                    {
                        BookID = c.BookID,
                        Title = c.Title,
                        AuthorID = c.AuthorID,
                        AuthorsName = c.Author.Name
                    }
                    )
                    .ToList();

                return booksWithAuthors;
            }
        }

        public void Load()
        {
            var books = GetAllBooksWithAuthor();
            listBox1.DataSource = books;
        }


        private void buttonRead_Click(object sender, EventArgs e)
        {
            Load();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            AddAuthorWithBooks(textBoxAuthorsName.Text, textBoxBookTitle.Text);

            Load();
            textBoxAuthorsName.Text = "";
            textBoxBookTitle.Text = "";
            textBoxBookId.Text = "";
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            int bookid = int.Parse(textBoxBookId.Text);
            string bookname = textBoxBookTitle.Text;
            string authorName = textBoxAuthorsName.Text;
            UpdateData(bookid, bookname, authorName);
            Load();

        }

        private void UpdateData(int bookid, string bookname, string authorName)
        {
            using (var context = new BookStoreContext())
            {

                var book = context.Books
                    .Include(c => c.Author)
                    .FirstOrDefault(x => x.BookID == bookid);

                if (book == null)
                {
                    MessageBox.Show("No book exist");
                }
                book.Title = bookname;
                book.Author.Name = authorName;

                context.SaveChanges();
                MessageBox.Show("Updated successfully");

            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is BookDTO selectedbook)
            {
                int bookId = selectedbook.BookID;
                textBoxBookId.Text = bookId.ToString();
                textBoxAuthorsName.Text = selectedbook.AuthorsName;
                textBoxBookTitle.Text = selectedbook.Title;
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int bookid = int.Parse(textBoxBookId.Text);

            using (var context = new BookStoreContext())
            {
                var checkbook = context.Books.Include(c => c.Author)
                                .FirstOrDefault(x => x.BookID == bookid);

                if (checkbook == null)
                {
                    MessageBox.Show("No book exist");
                }

                context.Books.Remove(checkbook);
                context.SaveChanges();
                MessageBox.Show("Deleted Sucessfully");
            }
            Load();
        }
    }
}
}
