using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SEMANA8EVALUACIONP1.Models;
using SEMANA8EVALUACIONP1.Services;

namespace SEMANA8EVALUACIONP1.Forms
{
    public partial class FormFacturas : Form
    {
        private FacturaService _facturaService;
        private ClienteService _clienteService;
        private ProductoService _productoService;
        private DetalleFacturaService _detalleService;
        private List<Factura> facturas;

        public FormFacturas()
        {
            InitializeComponent();
            _facturaService = new FacturaService();
            _clienteService = new ClienteService();
            _productoService = new ProductoService();
            _detalleService = new DetalleFacturaService();
        }

        private void FormFacturas_Load(object sender, EventArgs e)
        {
            CargarFacturas();
            CargarClientes();
        }

        private void CargarFacturas()
        {
            facturas = _facturaService.ObtenerTodas();
            dgvFacturas.DataSource = facturas;
        }

        private void CargarClientes()
        {
            var clientes = _clienteService.ObtenerTodos();
            cmbClientes.DataSource = clientes;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "ClienteId";
        }

        private void btnNuevaFactura_Click(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Factura factura = new Factura
                {
                    ClienteId = (int)cmbClientes.SelectedValue,
                    Total = 0,
                    Estado = "Activa"
                };

                _facturaService.Crear(factura);
                MessageBox.Show("Factura creada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarFacturas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear factura: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int clienteId = (int)cmbClientes.SelectedValue;
                var facturasPorCliente = _facturaService.ObtenerFacturasPorCliente(clienteId);

                if (facturasPorCliente.Count == 0)
                {
                    MessageBox.Show("Este cliente no tiene facturas", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                FormReporte formReporte = new FormReporte(facturasPorCliente);
                formReporte.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvFacturas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFacturas.Rows[e.RowIndex];
                int facturaId = (int)row.Cells[0].Value;

                Factura factura = _facturaService.ObtenerPorId(facturaId);
                if (factura != null)
                {
                    FormDetalleFactura formDetalle = new FormDetalleFactura(facturaId);
                    formDetalle.ShowDialog();
                }
            }
        }
    }
}
