namespace CentroCostosASM
{
    public partial class FormCentroCosto : Form
    {
        public FormCentroCosto()
        {
            InitializeComponent();
            DefinirDatagrid();
        }
        public void DefinirDatagrid()
        {
            // Configuración general del DataGridView
            dataGridViewCentroCosto.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCentroCosto.AllowUserToAddRows = false;
            dataGridViewCentroCosto.ReadOnly = true;

            //Columnas
            dataGridViewCentroCosto.Columns.Add("Codigo", "Código");
            dataGridViewCentroCosto.Columns.Add("DescripcionAlmacen", "Descripción - Almacén");
            dataGridViewCentroCosto.Columns.Add("Cliente", "Cliente");
            dataGridViewCentroCosto.Columns.Add("Status", "Status");

            dataGridViewCentroCosto.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "FechaAlmacen",
                HeaderText = "Fecha - Almacén",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });

            dataGridViewCentroCosto.Columns.Add("DescripcionTrabajo", "Descripción - Trabajo");
            dataGridViewCentroCosto.Columns.Add("Vendedor", "Vendedor");

            dataGridViewCentroCosto.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "CostoTotalIngresado",
                HeaderText = "Costo Total Ingresado",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });

            dataGridViewCentroCosto.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "TotalFacturado",
                HeaderText = "Total Facturado",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });

            dataGridViewCentroCosto.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "TotalAbonado",
                HeaderText = "Total Abonado",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });

            dataGridViewCentroCosto.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "PendientePago",
                HeaderText = "Pendiente de Pago",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });

            dataGridViewCentroCosto.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "MargenUtilidad",
                HeaderText = "Margen de Utilidad",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "P2" } // porcentaje
            });

        }
    }
}
