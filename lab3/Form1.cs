namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void DisplayBooks(Book[] books)
        {
            listBoxBooks.Items.Clear();

            foreach (Book book in books)
            {
                listBoxBooks.Items.Add(book.GetInfo());
            }
        }

        private void btnLoadBooks_Click(object sender, EventArgs e)
        {
            Book[] books = new Book[]
   {
        new Book { Title = "C# Basics", Author = "John" },
        new Magazine { Title = "Tech Weekly", IssueNumber = 5 },
        new Ebook { Title = "OOP Guide", FileSizeMB = 2.5 },
        new Textbook { Title = "Math 101", Subject = "Algebra" },
        new AudioBook { Title = "Learn C#", Duration = 3.5, Narrator = "Mike" }
   };

            DisplayBooks(books);
        }
    }
}
