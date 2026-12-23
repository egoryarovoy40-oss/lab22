namespace AdapterYar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            Transport[] transports = { new Car(), new Saddle() };
            foreach (var t in transports) t.Go(null);
            lblResult.Visible = true;
            lblResult.Text = "Работает";
        }
    }
}
