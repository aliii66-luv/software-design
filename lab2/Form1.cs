namespace lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //task1
        public int Factorial(int n)
        {
            if (n == 0 || n == 1)
                return 1;

            return n * Factorial(n - 1);
        }

        private void txtNumber_TextChanged(object sender, EventArgs e)
        {
            int n = int.Parse(txtNumber.Text);

            int result = Factorial(n);

            lblResult.Text = "Result: " + result;
        }

        //task2
        public int SumArray(int[] arr, int index)
        {
            if (index == arr.Length)
                return 0;

            return arr[index] + SumArray(arr, index + 1);
        }

        private void btnCalculateSum_Click(object sender, EventArgs e)
        {
            string[] input = txtArrayInput.Text.Split(',');

            int[] numbers = Array.ConvertAll(input, int.Parse);

            int result = SumArray(numbers, 0);

            lblSumResult.Text = "Sum: " + result;
        }

        //task3
        public int Fibonacci(int n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;

            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        private void btnFib_Click(object sender, EventArgs e)
        {

            int n = int.Parse(txtFib.Text);

            int result = Fibonacci(n);

            lblFib.Text = "Fibonacci: " + result;

        }

        //task3.2
        public int Power(int x, int n)
        {
            if (n == 0)
                return 1;

            return x * Power(x, n - 1);
        }

        private void btnPower_Click(object sender, EventArgs e)
        {
            int x = int.Parse(txtBase.Text);
            int n = int.Parse(txtExponent.Text);

            int result = Power(x, n);

            lblPower.Text = "Result: " + result;
        }
    }
}
