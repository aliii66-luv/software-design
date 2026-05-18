namespace Task4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            int[] numbers = { 3, 1, 5, 2, 4 };

            Sorter sorter = new Sorter();
            int[] result = sorter.SortDescending(numbers);

            listBoxResults.DataSource = result;
        }
    }
}
