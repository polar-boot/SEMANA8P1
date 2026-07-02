using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using SEMANA8EVALUACIONP1.Models;

namespace SEMANA8EVALUACIONP1.Forms
{
    public partial class FormReporte : Form
    {
        private List<Factura> _facturas;

        public FormReporte(List<Factura> facturas)
        {
            InitializeComponent();
            _facturas = facturas;
        }

        private void FormReporte_Load(object sender, EventArgs e)
        {
            GenerarReporte();
        }

        private void GenerarReporte()
        {
            StringBuilder reporte = new StringBuilder();
            decimal totalGeneral = 0;

            reporte.AppendLine("=== REPORTE DE FACTURAS POR CLIENTE ===");
            reporte.AppendLine();
            reporte.AppendLine($"Cliente: {_facturas[0].Cliente.Nombre}");
            reporte.AppendLine($"Fecha de Generación: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            reporte.AppendLine();
            reporte.AppendLine("-------------------------------------------");
            reporte.AppendLine();

            foreach (var factura in _facturas)
            {
                reporte.AppendLine($"Factura ID: {factura.FacturaId}");
                reporte.AppendLine($"Fecha: {factura.FechaEmision:dd/MM/yyyy}");
                reporte.AppendLine($"Estado: {factura.Estado}");
                reporte.AppendLine();
                reporte.AppendLine("Productos:");
                reporte.AppendLine("  Producto                Cantidad   Precio Unit.   Subtotal");
                reporte.AppendLine("  " + new string('-', 65));

                foreach (var detalle in factura.DetallesFactura)
                {
                    reporte.AppendLine(string.Format("  {0,-20} {1,8} {2,15:F2} {3,15:F2}",
                        detalle.Producto.Nombre,
                        detalle.Cantidad,
                        detalle.PrecioUnitario,
                        detalle.Subtotal));
                }

                reporte.AppendLine();
                reporte.AppendLine($"Total Factura: ${factura.Total:F2}");
                reporte.AppendLine();
                reporte.AppendLine("-------------------------------------------");
                reporte.AppendLine();

                totalGeneral += factura.Total;
            }

            reporte.AppendLine();
            reporte.AppendLine($"TOTAL GENERAL: ${totalGeneral:F2}");

            txtReporte.Text = reporte.ToString();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    System.Drawing.Printing.PrintDocument doc = new System.Drawing.Printing.PrintDocument();
                    doc.Print();
                    MessageBox.Show("Reporte enviado a imprimir", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al imprimir: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Archivo de Texto (*.txt)|*.txt";
                saveDialog.FileName = $"Reporte_Facturas_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(saveDialog.FileName, txtReporte.Text);
                    MessageBox.Show("Reporte exportado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
