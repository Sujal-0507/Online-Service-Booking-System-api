using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Project2.Models;
using System.Data;
using System.IO;

namespace Project2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public PaymentController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("SqlConnection"));
        }

        // ================= CREATE PAYMENT =================
        // 🛠️ Changed back from [FromBody] to [FromForm]
        [HttpPost("CreatePayment")]
        public async Task<IActionResult> CreatePayment([FromForm] CreatePaymentRequest request)
        {
            if (request == null || request.BookingId <= 0 || request.Amount <= 0)
            {
                return BadRequest(new { success = false, message = "Invalid request data" });
            }

            try
            {
                using SqlConnection con = GetConnection();
                using SqlCommand cmd = new SqlCommand("CreatePayment", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@BookingId", SqlDbType.Int).Value = request.BookingId;
                cmd.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrEmpty(request.PaymentMethod) ? "UPI" : request.PaymentMethod;
                cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = request.Amount;

                await con.OpenAsync();

                object result = await cmd.ExecuteScalarAsync();

                return Ok(new
                {
                    success = true,
                    paymentId = result != null ? Convert.ToInt32(result) : 0,
                    status = "Pending"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // ================= COMPLETE PAYMENT =================
        // 🛠️ Changed back from [FromBody] to [FromForm]
        [HttpPost("CompletePayment")]
        public async Task<IActionResult> CompletePayment([FromForm] CompletePaymentRequest request)
        {
            if (request == null || request.BookingId <= 0)
            {
                return BadRequest(new { success = false, message = "Invalid request" });
            }

            try
            {
                using SqlConnection con = GetConnection();
                using SqlCommand cmd = new SqlCommand("CompletePayment", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@BookingId", SqlDbType.Int).Value = request.BookingId;
                cmd.Parameters.Add("@TransactionId", SqlDbType.NVarChar, 100).Value =
                    request.TransactionId ?? "";
                cmd.Parameters.Add("@PaymentGateway", SqlDbType.NVarChar, 50).Value =
                    request.PaymentGateway ?? "Manual";

                await con.OpenAsync();

                int rows = await cmd.ExecuteNonQueryAsync();

                if (rows == 0)
                    return NotFound(new { success = false, message = "Payment not found" });

                return Ok(new { success = true, message = "Payment completed successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        // ================= GET PAYMENT =================
        [HttpGet("GetPayment/{bookingId}")]
        public async Task<IActionResult> GetPayment(int bookingId)
        {
            if (bookingId <= 0)
                return BadRequest(new { success = false, message = "Invalid BookingId" });

            try
            {
                using SqlConnection con = GetConnection();
                using SqlCommand cmd = new SqlCommand("GetPaymentByBookingId", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@BookingId", SqlDbType.Int).Value = bookingId;

                await con.OpenAsync();

                using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                if (!reader.HasRows)
                    return NotFound(new { success = false, message = "Payment not found" });

                await reader.ReadAsync();

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        PaymentId = reader["PaymentId"],
                        BookingId = reader["BookingId"],
                        Amount = reader["Amount"],
                        Status = reader["PaymentStatus"],
                        Method = reader["PaymentMethod"],
                        TransactionId = reader["TransactionId"],
                        PaidAt = reader["PaidAt"]
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // ================= DOWNLOAD RECEIPT (PDF) =================
        [HttpGet("DownloadReceipt/{bookingId}")]
        public async Task<IActionResult> DownloadReceipt(int bookingId)
        {
            try
            {
                PaymentReceiptModel? receipt = null;

                using (SqlConnection con = GetConnection())
                {
                    using SqlCommand cmd = new SqlCommand("GetPaymentReceipt", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@BookingId", bookingId);

                    await con.OpenAsync();

                    using SqlDataReader dr = await cmd.ExecuteReaderAsync();

                    if (await dr.ReadAsync())
                    {
                        receipt = new PaymentReceiptModel
                        {
                            BookingId = Convert.ToInt32(dr["BookingId"]),
                            ServiceName = dr["ServiceName"]?.ToString() ?? "",
                            WorkerName = dr["WorkerName"]?.ToString() ?? "",
                            WorkerPhone = dr["WorkerPhone"]?.ToString() ?? "",
                            BookingDate = dr["BookingDate"]?.ToString() ?? "",
                            TimeSlot = dr["TimeSlot"]?.ToString() ?? "",
                            Amount = Convert.ToDecimal(dr["Amount"]),
                            PaymentMethod = dr["PaymentMethod"]?.ToString() ?? "",
                            TransactionId = dr["TransactionId"]?.ToString() ?? "",
                            PaidAt = dr["PaidAt"]?.ToString() ?? "",
                            PaymentStatus = dr["PaymentStatus"]?.ToString() ?? ""
                        };
                    }
                }

                if (receipt == null)
                    return NotFound("Receipt not found");

                using MemoryStream stream = new MemoryStream();
                PdfWriter writer = new PdfWriter(stream);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf);

                // Initialize Standard Monochromatic Fonts
                PdfFont fontRegular = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                PdfFont fontBold = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                // Define Monochromatic Color Palette
                Color darkSlate = new DeviceRgb(33, 37, 41);
                Color mutedGrey = new DeviceRgb(108, 117, 125);
                Color lightGreyBG = new DeviceRgb(248, 249, 250);
                Color borderGrey = new DeviceRgb(222, 226, 230);

                // ================= 1. HEADER SECTION =================
                Table headerTable = new Table(2).UseAllAvailableWidth();
                headerTable.SetMarginBottom(20f);

                // Left Side: Brand Identity
                Cell brandCell = new Cell().Add(new Paragraph("HOME SERVICE APP")
                    .SetFont(fontBold)
                    .SetFontSize(20f)
                    .SetFontColor(darkSlate))
                    .Add(new Paragraph("Premium On-Demand Solutions\nSupport: customer@test.com")
                    .SetFont(fontRegular)
                    .SetFontSize(9f)
                    .SetFontColor(mutedGrey));
                brandCell.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                headerTable.AddCell(brandCell);

                // Right Side: Document Title & Base Meta
                Cell titleCell = new Cell().Add(new Paragraph("PAYMENT RECEIPT")
                    .SetFont(fontBold)
                    .SetFontSize(14f)
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetFontColor(darkSlate))
                    .Add(new Paragraph($"Receipt ID: REC-{receipt.BookingId}-{DateTime.Now:yyyyMMdd}\nDate: {receipt.PaidAt}")
                    .SetFont(fontRegular)
                    .SetFontSize(9f)
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetFontColor(mutedGrey));
                titleCell.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                headerTable.AddCell(titleCell);

                document.Add(headerTable);

                // Minimalist Divider Line
                Table lineDivider = new Table(1).UseAllAvailableWidth();
                Cell lineCell = new Cell().SetHeight(1f).SetBackgroundColor(borderGrey);
                lineCell.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                lineDivider.AddCell(lineCell);
                lineDivider.SetMarginBottom(25f);
                document.Add(lineDivider);

                // ================= 2. METADATA SUMMARY GRID =================
                Table metaGrid = new Table(2).UseAllAvailableWidth();
                metaGrid.SetMarginBottom(30f);

                // Left Column: Core Booking Target Details
                Cell customerDetails = new Cell().Add(new Paragraph("Service Order Details")
                    .SetFont(fontBold).SetFontSize(11f).SetMarginBottom(5f))
                    .Add(new Paragraph($"Booking Reference: #{receipt.BookingId}\nService Rendered: {receipt.ServiceName}\nSchedule Window: {receipt.BookingDate} ({receipt.TimeSlot})")
                    .SetFont(fontRegular).SetFontSize(10f).SetFontColor(darkSlate).SetMultipliedLeading(1.2f)); // <-- FIXED
                customerDetails.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                metaGrid.AddCell(customerDetails);

                // Right Column: Professional Provider Details
                Cell providerDetails = new Cell().Add(new Paragraph("Assigned Professional")
                    .SetFont(fontBold).SetFontSize(11f).SetMarginBottom(5f))
                    .Add(new Paragraph($"Name: {receipt.WorkerName}\nContact: {receipt.WorkerPhone}\nStatus: {receipt.PaymentStatus}")
                    .SetFont(fontRegular).SetFontSize(10f).SetFontColor(darkSlate).SetMultipliedLeading(1.2f));
                providerDetails.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                metaGrid.AddCell(providerDetails);

                document.Add(metaGrid);

                // ================= 3. TRANSACTION LEDGER TABLE =================
                Table itemTable = new Table(new float[] { 3, 1 }).UseAllAvailableWidth();

                // Table Headers
                itemTable.AddHeaderCell(new Cell().Add(new Paragraph("Transaction Parameters Description").SetFont(fontBold).SetFontSize(10f)).SetBackgroundColor(lightGreyBG).SetPadding(8f));
                itemTable.AddHeaderCell(new Cell().Add(new Paragraph("Details / Log").SetFont(fontBold).SetFontSize(10f).SetTextAlignment(TextAlignment.RIGHT)).SetBackgroundColor(lightGreyBG).SetPadding(8f));

                // Rows Mapping Data Matrix
                AddReceiptRow(itemTable, "Payment Gateway Method", receipt.PaymentMethod, fontRegular, false, lightGreyBG);
                AddReceiptRow(itemTable, "Gateway Transaction Reference", receipt.TransactionId, fontRegular, true, lightGreyBG);
                AddReceiptRow(itemTable, "Settlement Timestamp", receipt.PaidAt, fontRegular, false, lightGreyBG);
                AddReceiptRow(itemTable, "Current Payment Processing Status", receipt.PaymentStatus, fontRegular, true, lightGreyBG);

                // Final Explicit Summary Amount Total Row
                Cell aggregateLabelCell = new Cell().Add(new Paragraph("Total Settled Amount")
                    .SetFont(fontBold).SetFontSize(11f))
                    .SetPadding(10f)
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetBackgroundColor(lightGreyBG);
                aggregateLabelCell.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                itemTable.AddCell(aggregateLabelCell);

                Cell aggregateValueCell = new Cell().Add(new Paragraph($"₹ {receipt.Amount:F2}")
                    .SetFont(fontBold).SetFontSize(12f).SetFontColor(darkSlate))
                    .SetPadding(10f)
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetBackgroundColor(lightGreyBG);
                aggregateValueCell.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                itemTable.AddCell(aggregateValueCell);

                document.Add(itemTable);

                // ================= 4. DOCUMENT FOOTER =================
                document.Add(new Paragraph("\n\n\n"));
                Paragraph footer = new Paragraph("Thank you for your business!\nThis is a system-generated electronic payment record document and requires no physical authorization signatures.")
                    .SetFont(fontRegular)
                    .SetFontSize(8f)
                    .SetFontColor(mutedGrey)
                    .SetTextAlignment(TextAlignment.CENTER);
                document.Add(footer);

                document.Close();
                return File(stream.ToArray(), "application/pdf", $"Receipt_{bookingId}.pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // Helper Method for Alternating Row Presentation Styles
        private static void AddReceiptRow(Table table, String fieldLabel, String fieldValue, PdfFont font, bool isAlternate, Color altColor)
        {
            Cell labelCell = new Cell().Add(new Paragraph(fieldLabel).SetFont(font).SetFontSize(9f)).SetPadding(6f);
            Cell valueCell = new Cell().Add(new Paragraph(fieldValue ?? "-").SetFont(font).SetFontSize(9f).SetTextAlignment(TextAlignment.RIGHT)).SetPadding(6f);

            // Remove rigid bounding boxes; rely purely on standard grid spacing
            labelCell.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
            valueCell.SetBorder(iText.Layout.Borders.Border.NO_BORDER);

            if (isAlternate)
            {
                labelCell.SetBackgroundColor(altColor);
                valueCell.SetBackgroundColor(altColor);
            }

            table.AddCell(labelCell);
            table.AddCell(valueCell);
        }
    }
    
}