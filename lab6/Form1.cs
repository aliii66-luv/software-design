namespace lab6;
using static lab5.Form1;
    using Microsoft.EntityFrameworkCore;

	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

        //public async Task<List<BookDTO>> GetBookAsync(string? BookTitle, IProgress<int> progress)
        //{
        //    if (BookTitle == null)
        //    {
        //        using (var context = new lab5.BookStoreContext())
        //        {
        //            var book = await context.Books.Include(x => x.Author).ToListAsync();


        //            var result = new List<BookDTO>();
        //            var total = book.Count;
        //            int processed = 0;

        //            foreach (var item in book)
        //            {
        //                var dto = new BookDTO()
        //                {
        //                    Title = item.Title,
        //                    BookID = item.BookID,
        //                    AuthorID = item.AuthorID,
        //                    AuthorsName = item.Author.Name
        //                };

        //                result.Add(dto);

        //                await Task.Delay(100);
        //                processed++;

        //                int percent = (int)((processed / (double)total) * 100);

        //                progress?.Report(percent);

        //            }

        //            return result;
        //        }
        //    }
        //    else
        //    {
        //        using (var context = new lab5.BookStoreContext())
        //        {
        //            var book = await context.Books.Include(x => x.Author)
        //                .Where(c => c.Title.Contains(BookTitle))
        //                .ToListAsync();


        //            var result = new List<BookDTO>();
        //            var total = book.Count;
        //            int processed = 0;

        //            foreach (var item in book)
        //            {
        //                var dto = new BookDTO()
        //                {
        //                    Title = item.Title,
        //                    BookID = item.BookID,
        //                    AuthorID = item.AuthorID,
        //                    AuthorsName = item.Author.Name
        //                };

        //                result.Add(dto);

        //                await Task.Delay(100);
        //                processed++;

        //                int percent = (int)((processed / (double)total) * 100);

        //                progress?.Report(percent);

        //            }

        //            return result;
        //        }
        //    }




        //}

        //public async Task Load(string bookTitle = null)
        //{

        //    progressBar1.Value = 0;

        //    var progress = new Progress<int>(percent =>
        //    {
        //        progressBar1.Value = percent;
        //    });

        //    var book = await GetBookAsync(bookTitle, progress);
        //    listBox1.DataSource = book;
        //}

        //private async void btnFetchBooks_Click(object sender, EventArgs e)
        //{
        //    await Load();
        //}

        //public async Task SaveBookAsync(String booktitle, string authorsName)
        //{
        //    using (var context = new lab5.BookStoreContext())
        //    {
        //        var author = new Author() { Name = authorsName };

        //        var newbook = new Books() { Title = booktitle, Author = author };


        //        await context.Authors.AddAsync(author);
        //        await context.Books.AddAsync(newbook);
        //        await context.SaveChangesAsync();
        //    }
        //}

        //private async void buttonAdd_Click(object sender, EventArgs e)
        //{
        //    var bookTitle = textBoxBookTitle.Text;
        //    var authorsName = textBoxAuthorName.Text;
        //    await SaveBookAsync(bookTitle, authorsName);
        //    MessageBox.Show("Book Added Successfully!");
        //    await Load();
        //}

        ////STUDENT CHALLENGE

        //private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    var selectBook = listBox1.SelectedItem as lab5.Form1.BookDTO;

        //    if (selectBook != null)
        //    {
        //        textBoxAuthorName.Text = selectBook.AuthorsName;
        //        textBoxBookTitle.Text = selectBook.Title;
        //    }
        //}

        //public async Task UpdateBookInfo(string bookTitle, string authorName)
        //{
        //    var selectBook = listBox1.SelectedItem as lab5.Form1.BookDTO;
        //    if (selectBook != null)
        //    {
        //        using (var context = new lab5.BookStoreContext())
        //        {
        //            var findBook = await context.Books
        //                .Include(c => c.Author)
        //                .FirstOrDefaultAsync(x => x.BookID == selectBook.BookID);

        //            if (findBook == null) MessageBox.Show("No data Exist!");

        //            else
        //            {
        //                findBook.Title = bookTitle;
        //                findBook.Author.Name = authorName;

        //                await context.SaveChangesAsync();
        //            }
        //        }
        //    }
        //}
        //private async void Update_Click(object sender, EventArgs e)
        //{
        //    string bookTitle = textBoxBookTitle.Text;
        //    string authorName = textBoxAuthorName.Text;

        //    MessageBox.Show("Book Updated Sucessfully!");

        //    await UpdateBookInfo(bookTitle, authorName);
        //    await Load();

        //}

        //private async void buttonDelete_Click(object sender, EventArgs e)
        //{

        //    var selectBook = listBox1.SelectedItem as lab5.Form1.BookDTO;
        //    if (selectBook != null)
        //    {
        //        using (var context = new lab5.BookStoreContext())
        //        {
        //            var removeBook = await context.Books.Include(c => c.Author)
        //                .FirstOrDefaultAsync(x => x.BookID == selectBook.BookID);

        //            if (removeBook != null)
        //            {
        //                context.Books.Remove(removeBook);
        //                await context.SaveChangesAsync();

        //            }
        //        }
        //    }
        //    MessageBox.Show("Book Deleted Successfully!");
        //    await Load();

        //}


        ////SEARCHING BOOK TITLE
        //private async void buttonSearch_Click(object sender, EventArgs e)
        //{
        //    string searchBar = textBoxBookSearch.Text;

        //    await Load(searchBar);

        //}
    }

