using lab7.Infrastructure;
using lab7.Model;
using lab7.VIewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace lab7
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

        private int pageSize = 10;
        private int currentPage = 1;



        //Student Challenge Search books

        public async Task<List<BookDTO>> GetAllBookPages(string? Search, int pageNumber)
        {
            try
            {
                using (var context = new BookStoreContext())
                {
                    IQueryable<Books> query = context.Books.Include(c => c.Author);

                    if (Search != null)
                    {
                        query = query.Where(x => x.Title.Contains(Search));


                    }

                    var books = await query
                                    .OrderBy(c => c.BookID)
                                    .Skip((pageNumber - 1) * pageSize)
                                    .Take(pageSize)
                                    .Select(c => new BookDTO
                                    {
                                        BookId = c.BookID,
                                        BookTitle = c.Title,
                                        Authorid = c.AuthorID,
                                        AuthorName = c.Author.Name
                                    }).ToListAsync();

                    return books;
                }


            }
            catch (Exception ex)

            {
                MessageBox.Show("No data found!");
                return new List<BookDTO>();
            }
        }

        public async Task SaveAddBook(string bookTitle, string authorName)
        {

            try
            {
                using (var context = new BookStoreContext())
                {
                    var author = new Author
                    {
                        Name = authorName
                    };

                    var newbook = new Books
                    {
                        Title = bookTitle,
                        Author = author
                    };
                    await context.Authors.AddAsync(author);
                    await context.Books.AddAsync(newbook);

                    await context.SaveChangesAsync();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occur : {ex.Message}");
            }
        }



        public async Task Load(string searchBook = null, string pagenumber = null)
        {
            var books = await GetAllBookPages(searchBook, currentPage);
            listBox1.DataSource = books;
            labelPageNumber.Text = $"Page Number: {currentPage}";
        }

        private async void buttonNextPage_Click(object sender, EventArgs e)
        {
            if (currentPage < pageSize)
            {
                currentPage++;
            }
            await Load();
        }

        private async void buttonPrev_Click(object sender, EventArgs e)
        {
            if (currentPage <= 1)
            {

            }
            else
            {
                currentPage--;
            }
            await Load();
        }

        private async void buttonAdd_Click(object sender, EventArgs e)
        {
            string bookTitle = textBoxBookTitle.Text;
            string authorName = textBoxAuthorsName.Text;

            await SaveAddBook(bookTitle, authorName);

            MessageBox.Show("Book and Author Saved successfully");
            await Load();
        }


        public async Task ExportBookAsync(string filename)
        {
            var books = await GetAllBookPages(null, currentPage);

            using (StreamWriter writer = new StreamWriter(filename))
            {
                foreach (var book in books)
                {
                    await writer.WriteLineAsync($"{book.BookTitle} by {book.AuthorName}");
                }

            }
        }




        private async void buttonExport_Click(object sender, EventArgs e)
        {
            var saveFileDialog = new SaveFileDialog()
            {
                Filter = "Text Files (*.txt)|*.txt",
                Title = "Save Book List"

            };
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string FilePath = saveFileDialog.FileName;
                await ExportBookAsync(FilePath);
                MessageBox.Show("Book exported successfully!");
            }
        }

        //STUDENT CHALLENGE SEARCHING AND IMPORTING 
        public async Task ImportBookAsync()
        {
            using var openFile = new OpenFileDialog()
            {
                Filter = "Text Files (*.txt)|*.txt",
                Title = "Select Title Book"
            };

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFile.FileName;

                var lines = File.ReadAllLinesAsync(filePath);

                foreach (var line in await lines)
                {
                    var parts = line.Trim().Split("by");
                    await SaveAddBook(parts[0], parts[1]);
                }

                MessageBox.Show("All books in the file have been saved successfully!");
            }

        }




        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            string searchBook = textBoxSearchBox.Text;
            if (searchBook.IsNullOrEmpty())
            {
                await Load();
            }
            else
            {
                var books = await GetAllBookPages(searchBook, 1);
                listBox1.DataSource = books;
            }




        }

        //IMPORTINGGG

        private async void buttonImport_Click(object sender, EventArgs e)
        {
            await ImportBookAsync();
            await Load();
        }
    }
}
