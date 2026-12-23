using BridgeLogYar.BridgeLogYar;
using static BridgeLogYar.Logs;

namespace BridgeLogYar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cbType.Items.AddRange(new object[] { "Заказ", "Доставка", "Оплата" });
            cbTarget.Items.AddRange(new object[] { "Файл", "Экран" });
            cbType.SelectedIndex = 0;
            cbTarget.SelectedIndex = 0;
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            Imp target = cbTarget.SelectedIndex == 0 ? new tx() : (Imp)new tb(txtOutput);
            BridgeLog logger = cbType.SelectedIndex switch
            {
                0 => new OLog(target),
                1 => new DLog(target),
                _ => new PLog(target)
            };
            logger.Log(txtMessage.Text);
        }
    }
}
