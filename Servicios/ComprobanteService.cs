using System;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using BE; // Ajustá según tu namespace de entidades

namespace Servicios
{
    public class ComprobanteService
    {
        public static void GenerarComprobantePDF(Venta venta, string rutaGuardado)
        {
            // 1. Crear documento en formato A4 con márgenes
            Document doc = new Document(PageSize.A4, 25, 25, 25, 25);

            try
            {
                PdfWriter.GetInstance(doc, new FileStream(rutaGuardado, FileMode.Create));
                doc.Open();

                // 2. Estilos de Fuentes
                Font tituloFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK);
                Font subTituloFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.DARK_GRAY);
                Font textoFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);
                Font cabeceraTablaFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE);

                // 3. Encabezado del Comercio
                Paragraph titulo = new Paragraph("LIBRERÍA ALEJANDRÍA", tituloFont) { Alignment = Element.ALIGN_CENTER };
                Paragraph direccion = new Paragraph("Av. Rivadavia 4900 - Caballito, CABA\nComprobante de Venta", subTituloFont) { Alignment = Element.ALIGN_CENTER };
                doc.Add(titulo);
                doc.Add(direccion);
                doc.Add(new Paragraph("\n"));

                // 4. Datos de la Venta
                doc.Add(new Paragraph($"N° Venta: {venta.NroVenta:D8}", textoFont));
                doc.Add(new Paragraph($"Fecha: {venta.Fecha:dd/MM/yyyy HH:mm}", textoFont));
                doc.Add(new Paragraph($"Atendido por DNI: {venta.DniUsuario}", textoFont));
                doc.Add(new Paragraph($"Medio de Pago: {venta.MedioDePago}", textoFont));
                doc.Add(new Paragraph($"DNI del Cliente: {venta.DniCliente}", textoFont));
                doc.Add(new Paragraph("\n"));

                // 5. Tabla de Productos
                PdfPTable tabla = new PdfPTable(4);
                tabla.WidthPercentage = 100;
                tabla.SetWidths(new float[] { 40f, 15f, 20f, 25f }); // Anchos relativos de columna

                // Cabeceras
                string[] cabeceras = { "Producto", "Cant.", "Precio Unit.", "Subtotal" };
                foreach (var header in cabeceras)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header, cabeceraTablaFont))
                    {
                        BackgroundColor = BaseColor.BLACK,
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Padding = 5
                    };
                    tabla.AddCell(cell);
                }

                // Detalle de Ítems
                foreach (var item in venta.Detalle)
                {
                    tabla.AddCell(new PdfPCell(new Phrase(item.TituloLibro, textoFont)) { Padding = 4 });
                    tabla.AddCell(new PdfPCell(new Phrase(item.Cantidad.ToString(), textoFont)) { HorizontalAlignment = Element.ALIGN_CENTER, Padding = 4 });
                    tabla.AddCell(new PdfPCell(new Phrase($"$ {item.PrecioUnitario:N2}", textoFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 4 });
                    tabla.AddCell(new PdfPCell(new Phrase($"$ {item.Subtotal:N2}", textoFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 4 });
                }

                doc.Add(tabla);
                doc.Add(new Paragraph("\n"));

                // 6. Totales
                Paragraph totales = new Paragraph(
                    $"Subtotal: $ {venta.Subtotal:N2}\n" +
                    $"Descuento: $ {venta.Descuento:N2}\n" +
                    $"TOTAL FINAL: $ {venta.Total:N2}\n",
                    FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK)
                )
                { Alignment = Element.ALIGN_RIGHT };

                doc.Add(totales);

                // Pie de página
                Paragraph pie = new Paragraph("¡Gracias por su compra en Alejandría!", subTituloFont) { Alignment = Element.ALIGN_CENTER };
                doc.Add(new Paragraph("\n\n"));
                doc.Add(pie);

                doc.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el PDF: " + ex.Message);
            }
        }
        public static void GenerarComprobantePrestamo(Prestamo prestamo, string rutaGuardado)
        {
            Document doc = new Document(PageSize.A4, 25, 25, 25, 25);
            try
            {
                PdfWriter.GetInstance(doc, new FileStream(rutaGuardado, FileMode.Create));
                doc.Open();
                AgregarEncabezado(doc, "Comprobante de Préstamo");

                Font textoFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);
                doc.Add(new Paragraph($"N° Préstamo: {prestamo.NroPrestamo:D8}", textoFont));
                doc.Add(new Paragraph($"Fecha de salida: {prestamo.FechaEmision:dd/MM/yyyy HH:mm}", textoFont));
                doc.Add(new Paragraph($"DNI del Cliente: {prestamo.Dni_Cliente}", textoFont));
                doc.Add(new Paragraph($"Atendido por DNI: {prestamo.Dni_Usuario}", textoFont));
                doc.Add(new Paragraph("\n"));

                PdfPTable tabla = CrearTablaLibro(prestamo);
                doc.Add(tabla);
                doc.Add(new Paragraph("\n"));

                Paragraph limite = new Paragraph(
                    $"FECHA LÍMITE DE DEVOLUCIÓN: {prestamo.FechaProgramada:dd/MM/yyyy}",
                    FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK))
                { Alignment = Element.ALIGN_RIGHT };
                doc.Add(limite);

                Font pieFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.DARK_GRAY);
                doc.Add(new Paragraph("\n\n"));
                doc.Add(new Paragraph("Las devoluciones fuera de término generan una multa por día de atraso.", pieFont) { Alignment = Element.ALIGN_CENTER });
                doc.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el PDF: " + ex.Message);
            }
        }

        public static void GenerarConstanciaDevolucion(Prestamo prestamo, decimal multa, int diasAtraso, string dniEmpleado, string rutaGuardado)
        {
            Document doc = new Document(PageSize.A4, 25, 25, 25, 25);
            try
            {
                PdfWriter.GetInstance(doc, new FileStream(rutaGuardado, FileMode.Create));
                doc.Open();
                AgregarEncabezado(doc, "Constancia de Devolución");

                Font textoFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);
                doc.Add(new Paragraph($"N° Préstamo: {prestamo.NroPrestamo:D8}", textoFont));
                doc.Add(new Paragraph($"Fecha de devolución: {prestamo.FechaDevolucionReal:dd/MM/yyyy HH:mm}", textoFont));
                doc.Add(new Paragraph($"Fecha límite pactada: {prestamo.FechaProgramada:dd/MM/yyyy}", textoFont));
                doc.Add(new Paragraph($"DNI del Cliente: {prestamo.Dni_Cliente}", textoFont));
                doc.Add(new Paragraph($"Recibido por DNI: {dniEmpleado}", textoFont));
                doc.Add(new Paragraph("\n"));

                doc.Add(CrearTablaLibro(prestamo));
                doc.Add(new Paragraph("\n"));

                string textoMulta = multa > 0
                    ? $"Devolución con {diasAtraso} día(s) de atraso. MULTA: $ {multa:N2}"
                    : "Devolución en término. Sin multa.";
                doc.Add(new Paragraph(textoMulta, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK)) { Alignment = Element.ALIGN_RIGHT });
                doc.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el PDF: " + ex.Message);
            }
        }

        private static void AgregarEncabezado(Document doc, string tipoComprobante)
        {
            Font tituloFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK);
            Font subTituloFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.DARK_GRAY);
            doc.Add(new Paragraph("LIBRERÍA ALEJANDRÍA", tituloFont) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph("Av. Rivadavia 4900 - Caballito, CABA\n" + tipoComprobante, subTituloFont) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph("\n"));
        }

        private static PdfPTable CrearTablaLibro(Prestamo prestamo)
        {
            Font textoFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);
            Font cabeceraTablaFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE);
            PdfPTable tabla = new PdfPTable(2);
            tabla.WidthPercentage = 100;
            tabla.SetWidths(new float[] { 25f, 75f });
            foreach (var header in new[] { "Código interno", "Título" })
            {
                tabla.AddCell(new PdfPCell(new Phrase(header, cabeceraTablaFont))
                {
                    BackgroundColor = BaseColor.BLACK,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 5
                });
            }
            tabla.AddCell(new PdfPCell(new Phrase(prestamo.CodigoInterno ?? "", textoFont)) { HorizontalAlignment = Element.ALIGN_CENTER, Padding = 4 });
            tabla.AddCell(new PdfPCell(new Phrase(prestamo.Titulo ?? "", textoFont)) { Padding = 4 });
            return tabla;
        }
    }
}
