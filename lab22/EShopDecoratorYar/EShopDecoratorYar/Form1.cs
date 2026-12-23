namespace EShopDecoratorYar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            DeliverySystem d = rdoCourier.Checked ? new CourierDelivery()
                         : rdoPostal.Checked ? new PostalDelivery()
                         : new PickupDelivery();

            if (chkExpress.Checked)
                d = new ExpressDeliveryDecorator(d);

            lblResult.Text = $"{d.Name}\nСтоимость: {d.GetCost(nudSum.Value):C}";
        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            DeliverySystem d = rdoCourier.Checked ? new CourierDelivery()
                         : rdoPostal.Checked ? new PostalDelivery()
                         : new PickupDelivery();

            if (chkExpress.Checked)
                d = new ExpressDeliveryDecorator(d);

            lblResult.Text = $"{d.Name}\nСтатус: {d.GetStatus()}";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            lblResult.Text = "";
            dgvAll.DataSource = null;
        }

        private void bbtnShowAll_Click(object sender, EventArgs e)
        {
            decimal sum = nudSum.Value;
            var rows = new List<object>();

            DeliverySystem[] bases = {
            new CourierDelivery(), new PostalDelivery(), new PickupDelivery()
        };

            foreach (var b in bases)
            {
                rows.Add(new { Способ = b.Name, Стоимость = b.GetCost(sum), Статус = b.GetStatus() });
                var w = new ExpressDeliveryDecorator(b);
                rows.Add(new { Способ = w.Name, Стоимость = w.GetCost(sum), Статус = w.GetStatus() });
            }

            dgvAll.DataSource = rows;
        }
    }
}
