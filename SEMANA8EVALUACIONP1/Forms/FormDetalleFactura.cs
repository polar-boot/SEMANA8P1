using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SEMANA8EVALUACIONP1.Models;
using SEMANA8EVALUACIONP1.Services;

namespace SEMANA8EVALUACIONP1.Forms
{
    public partial class FormDetalleFactura : Form
    {
        private int _facturaId;
        private FacturaService _facturaService;
        private ProductoService _productoService;
        private DetalleFacturaService _detalleService;
        private Factura _factura;

        public FormDetalleFactura(int facturaId)
        {
            InitializeComponent();
            _facturaId = facturaId;
            _facturaService = new FacturaService();
            _productoService = new ProductoService();
            _detalleService = new DetalleFacturaService();
        }

        private void FormDetalleFactura_Load(object sender, EventArgs e)
        {
            _factura = _facturaService.ObtenerPorId(_facturaId);
            CargarProductos();
            CargarDetalles();
        }

        private void CargarProductos()
        {
            var productos = _productoService.ObtenerTodos();
            cmbProductos.DataSource = productos;
            cmbProductos.DisplayMember = "Nombre";
            cmbProductos.ValueMember = "ProductoId";
        }

        private void CargarDetalles()
        {
            dgvDetalles.DataSource = _factura.DetallesFactura;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                return;
            }

            try
            {
                Producto producto = _productoService.ObtenerPorId((int)cmbProductos.SelectedValue);
                int cantidad = int.Parse(txtCantidad.Text);

                DetalleFactura detalle = new DetalleFactura
                {
                    FacturaId = _facturaId,
                    ProductoId = producto.ProductoId,
                    Cantidad = cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = cantidad * producto.Precio
                };

                _detalleService.Crear(detalle);

                _factura.Total += detalle.Subtotal;
                _factura.DetallesFactura.Add(detalle);
                _facturaService.Actualizar(_factura);

                MessageBox.Show("Detalle agregado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarDetalles();
                lblTotal.Text = $"Total: ${_factura.Total:F2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar detalle: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDetalles.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("¿Desea eliminar este detalle?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        int id = (int)dgvDetalles.SelectedRows[0].Cells[0].Value;
                        DetalleFactura detalle = _detalleService.ObtenerPorId(id);

                        _factura.Total -= detalle.Subtotal;
                        _detalleService.Eliminar(id);
                        _facturaService.Actualizar(_factura);

                        MessageBox.Show("Detalle eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarDetalles();
                        lblTotal.Text = $"Total: ${_factura.Total:F2}";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar detalle: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un detalle", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCampos()
        {
            txtCantidad.Text = "";
            cmbProductos.SelectedIndex = 0;
        }

        private bool ValidarCampos()
        {
            if (cmbProductos.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un producto", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
