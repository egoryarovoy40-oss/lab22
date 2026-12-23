using StorageComposite.Calculators;

namespace StorageComposite
{
    public partial class Form1 : Form
    {
        private Component or;
        public Form1()
        {
            InitializeComponent();
            or = OrderFactory.CreateOrder();
        }

        private void btnTree_Click(object sender, EventArgs e)
        {
            var lines = new List<string>();
            or.Print(0, lines);
            txtTree.Text = string.Join(Environment.NewLine, lines);
        }

        private void btnSum_Click(object sender, EventArgs e)
        {
            txtSum.Text = or.GetPrice().ToString();
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            var calc = new DeliveryCostCalculator();
            or.Accept(calc);
            txtResult.Text = "Стоимость доставки: " + calc.Total.ToString();
        }

        private void btnTax_Click(object sender, EventArgs e)
        {
            var calc = new TaxCalculator();
            or.Accept(calc);
            txtResult.Text = "Сумма налога: " + calc.Total.ToString();
        }
    }
}
