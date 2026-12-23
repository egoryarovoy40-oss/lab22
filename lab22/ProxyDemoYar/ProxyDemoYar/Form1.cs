namespace ProxyDemoYar
{
    public partial class Form1 : Form
    {
        private Image i = new ImageProxy();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            lblResult.Text = "Загрузка...";
            Application.DoEvents();
            lblResult.Text = i.Load();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            i = new ImageProxy();
            lblResult.Text = "Прокси сброшен. Следующая загрузка будет долгой.";
        }
    }
}
