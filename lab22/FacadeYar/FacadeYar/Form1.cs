using FacadeYar.Facade;
using FacadeYar.Models;
namespace FacadeYar
{
    public partial class Form1 : Form
    {
        private readonly DataFacade _facade = new();
        public Form1()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgvCars.DataSource = null;
            dgvCars.DataSource = _facade.GetCars();
            dgvInstruments.DataSource = null;
            dgvInstruments.DataSource = _facade.GetInstruments();
        }
        private void btnAddCar_Click(object sender, EventArgs e)
        {
            _facade.AddCar(new Car
            {
                Brand = txtBrand.Text,
                Model = txtModel.Text,
                Year = (int)nudYear.Value,
                Price = nudPrice.Value
            });
            LoadData();
        }

        private void btnAddInstrument_Click(object sender, EventArgs e)
        {
            _facade.AddInstrument(new Instrument
            {
                Name = txtName.Text,
                Type = txtType.Text,
                Price = nudInsPrice.Value
            });
            LoadData();
        }

        private void btnAddBoth_Click(object sender, EventArgs e)
        {
            _facade.AddCarWithInstrument(
            new Car
            {
                Brand = txtBrand.Text,
                Model = txtModel.Text,
                Year = (int)nudYear.Value,
                Price = nudPrice.Value
            },
            new Instrument
            {
                Name = txtName.Text,
                Type = txtType.Text,
                Price = nudInsPrice.Value
            });
            LoadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
