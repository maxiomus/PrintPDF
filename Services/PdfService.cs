using System.Collections;
using System.Globalization;
using System.Drawing.Printing;
using System.Runtime.InteropServices;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
//using Microsoft.Extensions.Hosting;

using iTextSharp.text;
using iTextSharp.text.pdf;

//using iText.Kernel.Pdf.Action;
//using iText.IO.Source;

using PrintPDF.Models;
using Microsoft.Data.SqlClient;
using PrintPDF.Models.Contexts;
using PrintPDF.Models.DTO;
using System.Linq;
using Microsoft.EntityFrameworkCore.Internal;
using PrintPDF.Models.AG;


namespace PrintPDF.Services
{
    public class PdfService
    {        
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<PdfService> _logger;
        private readonly PrintJobTracker _tracker;
        private readonly IServiceScopeFactory _scopeFactory;

        //private static readonly string filePath = @"\\27AUGUST\source\IMAGES";
        private static readonly string imagePath = @"\\27AUGUST\source\IMAGES\200xImages";

        public PdfService(PrintJobTracker tracker, ILogger<PdfService> logger, IServiceScopeFactory scopeFactory, IWebHostEnvironment env)
        {            
            _env = env;
            _scopeFactory = scopeFactory;
            _logger = logger;
            _tracker = tracker;
        }

        public async Task GeneratePdf(JobParemeters jobParams)
        {
            //Font HeaderFont = FontFactory.GetFont("Arial", 19, Font.BOLD);
            //Font FooterFont = FontFactory.GetFont("Arial", 13, Font.BOLD);

            //Font FontTitle = FontFactory.GetFont("Arial", 17, Font.BOLD);
            //Font FontCategory = FontFactory.GetFont("Arial", 8, Font.BOLD);
            Font FontContent = FontFactory.GetFont("Arial", 8, Font.NORMAL);
            Font FontWarning = FontFactory.GetFont("Arial", 6, Font.BOLDITALIC, BaseColor.RED);
            
            PdfPCell space1 = new PdfPCell()
            {
                FixedHeight = 8.0f,
                Border = PdfPCell.NO_BORDER
            };

            PdfPCell space2 = new PdfPCell()
            {
                Colspan = 2,
                FixedHeight = 8.0f,
                Border = PdfPCell.NO_BORDER
            };

            PdfPCell space3 = new PdfPCell()
            {
                Colspan = 3,
                FixedHeight = 8.0f,
                Border = PdfPCell.NO_BORDER
            };

            string jobId = jobParams.JobId;
            List<string> order_types = jobParams.OrderTypes;

            using (var scope = _scopeFactory.CreateScope())
            {
                var n41db = scope.ServiceProvider.GetRequiredService<N41Entities>();            
                var agdb = scope.ServiceProvider.GetRequiredService<AGEntities>();

                var jobExist = await agdb.AutoJobs.Select(a => a.ProcessId).ToListAsync();

                var pickhs = await n41db.PickHs                        
                    //.Include(p => p.PickDs)
                    .Join(
                        n41db.SOHs,
                        p => p.Sono,
                        s => s.Orderno,
                        (p, s) => new
                        {
                            pickno = p.Pickno,
                            pickDate = p.PickDate,

                            orderdecision = s.OrderDecision,

                            status = p.Status,
                            canceldate = p.Canceldate,
                            sono = p.Sono,
                            warehouse = p.Warehouse,
                            freight = p.Freight,
                            bolno = p.Bolno,
                            customer = s.Customer.Trim(),
                            shiptostore = s.ShipToStore,
                            shipTo = s.ShipTo,
                            dc = s.Dc,
                            dcrate = s.DiscountRate,
                            customerpo = s.Po,
                            division = s.Division,
                            
                            dept = s.Dept,
                            soshipdate = s.StartDate,
                            socxldate = s.CancelDate,
                            sotype = s.Type.Trim(),
                            terms = s.Term,
                            paymentcode = s.Paymentcode,
                            shipvia = s.ShipVia,
                            factor = s.Factor,
                            bulkorder = s.BulkOrder,
                            pricelevel = s.PriceLevel,
                            so_credit_appr = s.SoCreditApprv,
                            cit_app_code = s.CitAppCode,
                            cit_ref_no = s.CitRefNo,

                            printcount = p.Printcount,
                            lastPrintDate = p.LastPrintDate,
                            memo = p.Memo,
                            houseMemo = p.HouseMemo,
                            createuser = p.CreateUser,
                            createdate = p.Createdate,
                            updateuser = p.UpdateUser,
                            updatedate = p.Updatedate,

                            salesrep1 = s.Salesrep1,
                            salesrep2 = s.Salesrep2,

                            sosno = 0,
                            comrate1 = s.Comrate1,
                            comrate2 = s.Comrate2,

                            PickDs = p.PickDs
                        })
                    .Where(p => !jobExist.Contains(p.pickno) && p.status == "Open" && order_types.Contains(p.sotype) && p.customerpo.StartsWith("WEB:C") && p.lastPrintDate == null)                    
                    .AsNoTracking()
                    .OrderBy(o => o.sotype).ThenBy(o => o.pickno)                        
                    .ToListAsync();

                int cnt = 0;
                int total = pickhs.Count();
                foreach (var pickh in pickhs)
                {
                    var customer = n41db.Customers
                                    .Where(c => c.Code == pickh.customer)
                                    .SingleOrDefault();

                    var ss = n41db.Stores
                              .Where(s => s.Customer == pickh.customer && s.Code == pickh.shipTo)
                              .SingleOrDefault();

                    using (var pdfStream = new MemoryStream())
                    {
                        Document doc = new Document(PageSize.LETTER, 0.0f, 0.0f, 0.0f, 0.0f);
                        doc.SetMargins(0.8f, 0.0f, 0.8f, 0.3f);
                        Rectangle pageSize = doc.PageSize;                        

                        // Create PdfWriter and PdfDocument for each PDF file
                        PdfWriter writer = PdfWriter.GetInstance(doc, pdfStream);
                        //writer.CloseStream = false;
                        if (writer == null)
                            throw new Exception("PdfWriter initialization failed");

                        writer.PageEvent = new PDFFooter(pickh, _env.WebRootPath);

                        doc.Open();

                        // relative col widths in propertions...
                        //int n = int.Parse(template.Split('-')[1]);

                        // Table Construct...
                        PdfPTable mainTable = new PdfPTable(1);
                        float[] widths = { 1.0f };
                        mainTable.SetWidths(widths);

                        //mainTable.TotalWidth = pageSize.Width - (doc.LeftMargin + doc.RightMargin);
                        mainTable.WidthPercentage = 100.0f;
                        mainTable.HorizontalAlignment = 1; // 0 = Element.ALIGN_JUSTIFIED;
                        mainTable.DefaultCell.VerticalAlignment = Element.ALIGN_TOP;
                        mainTable.DefaultCell.Border = PdfPCell.NO_BORDER;

                        mainTable.DefaultCell.PaddingRight = 12.0f;
                        mainTable.DefaultCell.PaddingLeft = 12.0f;

                        mainTable.SplitRows = true;
                        mainTable.HeaderRows = 1;

                        //DateTime cDate = new DateTime(int.Parse(line.season.Substring(0, 4)), int.Parse(line.season.Substring(4, 2)), 1);
                        //DateTime cDate = DateTime.Now;
                        PdfPTable topTable = new PdfPTable(2);
                        float[] oWidths = { 1.9f, 1.0f };
                        topTable.SetWidths(oWidths);
                        topTable.WidthPercentage = 100.0f;
                        //sampleTable.HorizontalAlignment = 1; // 0 = Element.ALIGN_JUSTIFIED;
                        //sampleTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        //sampleTable.DefaultCell.Padding = 40;
                        topTable.DefaultCell.Border = PdfPCell.NO_BORDER;
                        topTable.DefaultCell.BorderWidth = 1.0f;

                        PdfContentByte cb = writer.DirectContent;


                        PdfPTable barTable = new PdfPTable(2);
                        barTable.SetWidths(new float[] { 1.0f, 1.3f });
                        //barTable.WidthPercentage = 50.0f;

                        //barTable.HorizontalAlignment = 1; // 0 = Element.ALIGN_JUSTIFIED;
                        //barTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        barTable.DefaultCell.PaddingLeft = 0.0f;
                        barTable.DefaultCell.Border = PdfPCell.NO_BORDER;
                        barTable.DefaultCell.BorderWidth = 1.0f;


                        barTable.AddCell(space1);
                        barTable.AddCell(new PdfPCell() { Phrase = new Phrase("Pick Ticket", fontB(19)), Border = PdfPCell.NO_BORDER, PaddingBottom = 10.0f, PaddingLeft = 5.0f, HorizontalAlignment = PdfPCell.ALIGN_CENTER });

                        // Barcode Image
                        //barTable.AddCell(new PdfPCell(image128, false) { Border = PdfPCell.NO_BORDER, HorizontalAlignment = 2, PaddingRight = 64.0f });

                        PdfPTable numTable = new PdfPTable(2);
                        numTable.SetWidths(new float[] { 1.0f, 1.0f });
                        numTable.WidthPercentage = 100.0f;
                        //numTable.HorizontalAlignment = 1; // 0 = Element.ALIGN_JUSTIFIED;
                        //numTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        //numTable.DefaultCell.Padding = 40;

                        numTable.DefaultCell.Border = PdfPCell.BOX;
                        numTable.DefaultCell.BorderWidth = 1.0f;

                        numTable.AddCell(new PdfPCell() { Phrase = new Phrase("Pick #", fontB(12)), Border = PdfPCell.BOX, PaddingBottom = 4.0f, PaddingLeft = 5.0f });
                        numTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickh.pickno.ToString(), fontN(12)), Border = PdfPCell.BOX, PaddingBottom = 4.0f, PaddingLeft = 5.0f });
                        numTable.AddCell(new PdfPCell() { Phrase = new Phrase("Pick Date", fontB(12)), Border = PdfPCell.BOX, PaddingBottom = 4.0f, PaddingLeft = 5.0f });
                        numTable.AddCell(new PdfPCell() { Phrase = new Phrase(String.Format("{0:yyyy-M-d}", pickh.pickDate), fontN(12)), Border = PdfPCell.BOX, PaddingBottom = 4.0f, PaddingLeft = 5.0f });
                        numTable.CompleteRow();

                        barTable.AddCell(space1);
                        barTable.AddCell(new PdfPCell() { Table = numTable, Colspan = 1, Border = PdfPCell.NO_BORDER, PaddingRight = 0.0f });

                        barTable.AddCell(space1);
                        barTable.AddCell(new PdfPCell() { Phrase = new Phrase(string.Format("** {0} **", pickh.paymentcode.Trim()), fontB(11)), Colspan = 1, Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f, PaddingLeft = 42.0f });
                        barTable.CompleteRow();

                        topTable.AddCell(new PdfPCell() { Table = barTable, Colspan = 1, Border = PdfPCell.NO_BORDER, PaddingRight = 50.0f });

                        PdfPTable infoTable = new PdfPTable(3);
                        float[] iWidths = { 1.6f, 1.5f, 1.5f };
                        infoTable.SetWidths(iWidths);
                        infoTable.WidthPercentage = 100.0f;

                        //infoTable.HorizontalAlignment = 1; // 0 = Element.ALIGN_JUSTIFIED;
                        //infoTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        //infoTable.DefaultCell.Padding = 40;
                        infoTable.DefaultCell.Border = PdfPCell.BOX;
                        infoTable.DefaultCell.BorderWidth = 1.0f;
                        infoTable.SpacingBefore = 50.0f;

                        string[] soLabel = { "S.O #", "Customer P.O #", "S.O Cancel Date", "S.O Ship Date", "Status", "S.O Type / Dept #", "Term", "Ship Via", "Payment Code", "UPS ACCT #", "Sales Rep 1", "Sales Rep 2", "Store / DC", "Create User", "Create Time" };

                        Dictionary<string, string> soInfo = new Dictionary<string, string>
                        {
                            { "S.O #", pickh.sono.ToString() },
                            { "Customer P.O #",  pickh.customerpo },
                            { "S.O Cancel Date", string.Format("{0:yyyy-M-d}", pickh.canceldate) },
                            { "S.O Ship Date", string.Format("{0:yyyy-M-d}", pickh.soshipdate) },
                            { "Status", pickh.status },
                            { "S.O Type / Dept #", pickh.sotype + "@@" + pickh.dept },
                            { "Term", pickh.terms },
                            { "Ship Via", pickh.shipvia },
                            { "Payment Code", pickh.paymentcode },
                            { "UPS ACCT #", pickh.cit_app_code },
                            { "Sales Rep 1", pickh.salesrep1 },
                            { "Sales Rep 2", pickh.salesrep2 },
                            { "Store / DC", pickh.shiptostore + "@@" + pickh.dc },
                            { "Create User", pickh.createuser },
                            { "Create Time", string.Format("{0:yyyy-M-d}", pickh.createdate) }
                        };

                        int colspan = 2;

                        foreach (var label in soLabel)
                        {
                            infoTable.AddCell(new PdfPCell() { Phrase = new Phrase(label, FontContent) });

                            var value = !string.IsNullOrEmpty(soInfo[label]) ? soInfo[label].Trim() : "";
                            if (label == "S.O Type / Dept #" || label == "Store / DC")
                            {
                                colspan = 1;

                                infoTable.AddCell(new PdfPCell() { Phrase = new Phrase(value.Substring(0, value.IndexOf("@@")), FontContent), Colspan = colspan });
                                value = value.Substring(value.IndexOf("@@") + 2);
                            }

                            infoTable.AddCell(new PdfPCell() { Phrase = new Phrase(value, FontContent), Colspan = colspan });
                            colspan = 2;

                        }

                        infoTable.CompleteRow();
                        topTable.AddCell(new PdfPCell() { Table = infoTable, Border = PdfPCell.NO_BORDER, Rowspan = 3, PaddingTop = 0.0f, VerticalAlignment = Element.ALIGN_BOTTOM });

                        PdfPTable shipTable = new PdfPTable(4);
                        shipTable.SetWidths(new float[] { 0.6f, 2.2f, 0.6f, 2.0f });
                        shipTable.WidthPercentage = 100.0f;
                        //shipTable.HorizontalAlignment = 1; // 0 = Element.ALIGN_JUSTIFIED;
                        //shipTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        shipTable.DefaultCell.Padding = 0;
                        shipTable.DefaultCell.Border = PdfPCell.BOX;
                        shipTable.DefaultCell.BorderWidth = 1.0f;
                        shipTable.SpacingBefore = 15.0f;

                        string[] shipLabels = { "Name", "Addr1", "Addr2", "City", "State", "Zip", "Country", "Phone" };

                        shipTable.AddCell(new PdfPCell() { Phrase = new Phrase("Customer", FontContent), Border = PdfPCell.BOX });
                        shipTable.AddCell(new PdfPCell() { Phrase = new Phrase(customer.Code, FontContent), Border = PdfPCell.BOX });
                        shipTable.AddCell(new PdfPCell() { Phrase = new Phrase("Ship To", FontContent), Border = PdfPCell.BOX });
                        shipTable.AddCell(new PdfPCell() { Phrase = new Phrase(ss.Code, FontContent), Border = PdfPCell.BOX });

                        Dictionary<string, string> customerInfo = new Dictionary<string, string>();
                        Dictionary<string, string> shipInfo = new Dictionary<string, string>();

                        PdfPTable innerTable1 = new PdfPTable(6);

                        innerTable1.SetWidths(new float[] { 0.5f, 1.9f, 0.7f, 0.5f, 0.5f, 0.8f });
                        innerTable1.WidthPercentage = 100.0f;
                        innerTable1.SpacingAfter = 0;
                        innerTable1.SpacingBefore = 0;
                        //innerTable1.HorizontalAlignment = 1; // 0 = Element.ALIGN_JUSTIFIED;
                        //innerTable1.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        innerTable1.DefaultCell.Padding = 0.0f;
                        innerTable1.DefaultCell.Border = PdfPCell.NO_BORDER;
                        innerTable1.DefaultCell.BorderWidth = 0.0f;

                        PdfPTable innerTable2 = new PdfPTable(6);
                        float[] tWidths = { 0.5f, 1.9f, 0.7f, 0.5f, 0.5f, 0.8f };
                        innerTable2.SetWidths(tWidths);
                        innerTable2.WidthPercentage = 100.0f;
                        //innerTable2.HorizontalAlignment = 1; // 0 = Element.ALIGN_JUSTIFIED;
                        //innerTable2.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        innerTable2.DefaultCell.Padding = 0.0f;
                        innerTable2.DefaultCell.Border = PdfPCell.BOX;
                        innerTable2.DefaultCell.BorderWidth = 0.0f;

                        foreach (var label in shipLabels)
                        {
                            switch (label)
                            {
                                case "Name":
                                    customerInfo.Add(label, customer.Name);
                                    shipInfo.Add(label, ss.Name);
                                    break;
                                case "Addr1":
                                    customerInfo.Add(label, customer.Addr1);
                                    shipInfo.Add(label, ss.Addr1);
                                    break;
                                case "Addr2":
                                    customerInfo.Add(label, customer.Addr2);
                                    shipInfo.Add(label, ss.Addr2);
                                    break;
                                case "City":
                                    customerInfo.Add(label, customer.City);
                                    shipInfo.Add(label, ss.City);
                                    break;
                                case "State":
                                    customerInfo.Add(label, customer.State);
                                    shipInfo.Add(label, ss.State);
                                    break;
                                case "Zip":
                                    customerInfo.Add(label, customer.Zip);
                                    shipInfo.Add(label, ss.Zip);
                                    break;
                                case "Country":
                                    customerInfo.Add(label, customer.Country);
                                    shipInfo.Add(label, ss.Country);
                                    break;
                                case "Phone":
                                    customerInfo.Add(label, customer.Phone1);
                                    shipInfo.Add(label, ss.Phone1);
                                    break;
                            }

                            if (label == "City" || label == "State" || label == "Zip")
                            {
                                innerTable1.AddCell(new PdfPCell() { Phrase = new Phrase(label, FontContent), Border = PdfPCell.BOX });
                                innerTable1.AddCell(new PdfPCell() { Phrase = new Phrase(customerInfo[label], FontContent), Border = PdfPCell.BOX });

                                innerTable2.AddCell(new PdfPCell() { Phrase = new Phrase(label, FontContent), Border = PdfPCell.BOX });
                                innerTable2.AddCell(new PdfPCell() { Phrase = new Phrase(shipInfo[label], FontContent), Border = PdfPCell.BOX });

                                if (label == "Zip")
                                {
                                    innerTable1.CompleteRow();
                                    innerTable2.CompleteRow();

                                    shipTable.AddCell(new PdfPCell() { Table = innerTable1, Colspan = 2, Padding = 0, Border = PdfPCell.NO_BORDER });
                                    shipTable.AddCell(new PdfPCell() { Table = innerTable2, Colspan = 2, Padding = 0, Border = PdfPCell.NO_BORDER });
                                }
                            }
                            else
                            {
                                shipTable.AddCell(new PdfPCell() { Phrase = new Phrase(label, FontContent), Border = PdfPCell.BOX });
                                shipTable.AddCell(new PdfPCell() { Phrase = new Phrase(customerInfo[label], FontContent), Border = PdfPCell.BOX });

                                shipTable.AddCell(new PdfPCell() { Phrase = new Phrase(label, FontContent), Border = PdfPCell.BOX });
                                shipTable.AddCell(new PdfPCell() { Phrase = new Phrase(shipInfo[label], FontContent), Border = PdfPCell.BOX });
                            }
                        }

                        shipTable.AddCell(new PdfPCell() { Phrase = new Phrase("Memo", FontContent), Border = PdfPCell.BOX, FixedHeight = 60.0f });
                        shipTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickh.memo, fontN(8)), Border = PdfPCell.BOX });

                        shipTable.AddCell(new PdfPCell() { Phrase = new Phrase("House Memo", fontN(8)), Border = PdfPCell.BOX, FixedHeight = 60.0f });
                        shipTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickh.houseMemo, fontN(8)), Border = PdfPCell.BOX });

                        shipTable.CompleteRow();

                        topTable.AddCell(new PdfPCell() { FixedHeight = 1.0f, Border = PdfPCell.NO_BORDER });
                        topTable.AddCell(new PdfPCell() { Table = shipTable, Colspan = 1, Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_BOTTOM });

                        topTable.CompleteRow();
                        mainTable.AddCell(topTable);

                        if (pickh.PickDs.Any())
                        {
                            //RoundRectangle rr = new RoundRectangle();
                            PdfPTable orderItemTable = new PdfPTable(17);
                            orderItemTable.SetWidths(new float[] { 1.7f, 1.3f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.2f, 1.2f, 1.5f, 1.1f, 0.8f });
                            orderItemTable.WidthPercentage = 100.0f;

                            orderItemTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER; // 0 = Element.ALIGN_JUSTIFIED;
                                                                                                   //sampleTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                                                                                                   //orderItemTable.DefaultCell.Padding = 8;

                            //orderItemTable.SpacingBefore = 30.0f;
                            //orderItemTable.SpacingAfter = 50.0f;
                            orderItemTable.DefaultCell.Border = PdfPCell.NO_BORDER;
                            orderItemTable.DefaultCell.BorderWidth = 1.0f;
                            //orderItemTable.SpacingAfter = 3.0f;

                            decimal? total_qty = 0;
                            decimal? sub_total = 0;
                            bool isPremium = false;

                            var PickDs = (from d in n41db.PickDs
                                          join s in n41db.StyleColors
                                          on new { d.Style, d.Color } equals new { s.Style, s.Color }
                                          select new
                                          {
                                              id = d.Id,
                                              pickno = d.Pickno,
                                              style = d.Style,
                                              color = d.Color,
                                              descript = s.Descript,
                                              bundle = d.Bundle,
                                              pcsPerBundle = d.PcsPerBundle,
                                              bundlePerBox = d.BundlePerBox,
                                              pcsPerBox = d.PcsPerBox,
                                              numBox = d.NumBox,
                                              memo = d.Memo,
                                              unit1 = d.Unit1,
                                              unit2 = d.Unit2,
                                              unit3 = d.Unit3,
                                              unit4 = d.Unit4,
                                              unit5 = d.Unit5,
                                              unit6 = d.Unit6,
                                              unit7 = d.Unit7,
                                              unit8 = d.Unit8,
                                              unit9 = d.Unit9,
                                              unit10 = d.Unit10,
                                              unit11 = d.Unit11,
                                              unit12 = d.Unit12,
                                              unit13 = d.Unit13,
                                              unit14 = d.Unit14,
                                              unit15 = d.Unit15,
                                              totalUnit = d.TotalUnit,
                                              price = d.Price,
                                              extPrice = d.TotalUnit * d.Price,
                                              status = d.Status,
                                              sono = d.Sono,
                                              bun1 = d.Bun1,
                                              bun2 = d.Bun2,
                                              bun3 = d.Bun3,
                                              bun4 = d.Bun4,
                                              bun5 = d.Bun5,
                                              bun6 = d.Bun6,
                                              bun7 = d.Bun7,
                                              bun8 = d.Bun8,
                                              bun9 = d.Bun9,
                                              bun10 = d.Bun10,
                                              bun11 = d.Bun11,
                                              bun12 = d.Bun12,
                                              bun13 = d.Bun13,
                                              bun14 = d.Bun14,
                                              bun15 = d.Bun15,
                                              sodid = d.Sodid,
                                              allocno = d.Allocno,
                                              line = d.Line,
                                              warehouse = d.Warehouse,
                                              systemupdate = d.Systemupdate,
                                              //sodStatus = db.SODs.Find(d.sodid).status,
                                              //invoiceNO = db.SOSDs.FirstOrDefault(p => p.pickno == d.pickno) != null ? db.SOSDs.FirstOrDefault(p => p.pickno == d.pickno).invoiceNO : 0,
                                              //sosno = db.SOSDs.FirstOrDefault(p => p.pickno == d.pickno) != null ? db.SOSDs.FirstOrDefault(p => p.pickno == d.pickno).sosno : 0,
                                              size1 = s.Size.Size1,
                                              size2 = s.Size.Size2,
                                              size3 = s.Size.Size3,
                                              size4 = s.Size.Size4,
                                              size5 = s.Size.Size5,
                                              size6 = s.Size.Size6,
                                              size7 = s.Size.Size7,
                                              size8 = s.Size.Size8,
                                              size9 = s.Size.Size9,
                                              size10 = s.Size.Size10,
                                              size11 = s.Size.Size11,
                                              size12 = s.Size.Size12,
                                              size13 = s.Size.Size13,
                                              size14 = s.Size.Size14,
                                              size15 = s.Size.Size15,
                                              binlocation = s.Binlocation,
                                              binlocation2 = s.Binlocation2,
                                              subdivision = s.Subdivision
                                          }).Where(p => p.pickno == pickh.pickno);

                            if (PickDs.Any())
                            {
                                foreach (var pickd in PickDs)
                                {

                                    var styleImagePath = Path.Combine(imagePath, string.Format("{0}_{1}_front.jpg", pickd.style.Trim(), pickd.color.Trim()));

                                    if (File.Exists(styleImagePath))
                                    {
                                        //string imgpath = HttpContext.Current.Server.MapPath("~/DLIB/");
                                        iTextSharp.text.Image styleImg = iTextSharp.text.Image.GetInstance(styleImagePath);
                                        //styleImg.ScaleAbsoluteWidth(32.0f);
                                        // add a image         
                                        PdfPCell styleImgCell = new PdfPCell(styleImg, true);
                                        styleImgCell.Rowspan = 4;
                                        //styleImgCell.FixedHeight = 68.0f;

                                        styleImgCell.HorizontalAlignment = 0;
                                        styleImgCell.PaddingBottom = 4.0f;
                                        styleImgCell.PaddingRight = 3.0f;

                                        styleImgCell.Border = PdfPCell.NO_BORDER;

                                        orderItemTable.AddCell(styleImgCell);
                                    }
                                    else
                                    {
                                        orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(""), Rowspan = 4, Border = PdfPCell.BOX });

                                    }

                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase("Style:", fontB(11)), Colspan = 2, Border = PdfPCell.NO_BORDER, PaddingBottom = 6.0f, PaddingLeft = 28.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.style, fontB(11)), Colspan = 3, Border = PdfPCell.NO_BORDER, PaddingBottom = 6.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(" ", FontContent), Colspan = 12, Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });

                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase("Color", fontN(9)), Colspan = 2, Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f, PaddingLeft = 8.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.size1, fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.size2, fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.size3, fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.size4, fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.size5, fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.size6, fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.size7, fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.size8, fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.size9, fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    //orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.size10, fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase("Total", fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase("Price", fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase("Ext. Price", fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase("Status", fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase("WH", fontN(9)), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });

                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.color, fontN(9)), Colspan = 2, Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f, PaddingLeft = 8.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.unit1 != 0 ? string.Format("{0:N0}", pickd.unit1) : "", fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.unit2 != 0 ? string.Format("{0:N0}", pickd.unit2) : "", fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.unit3 != 0 ? string.Format("{0:N0}", pickd.unit3) : "", fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.unit4 != 0 ? string.Format("{0:N0}", pickd.unit4) : "", fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.unit5 != 0 ? string.Format("{0:N0}", pickd.unit5) : "", fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.unit6 != 0 ? string.Format("{0:N0}", pickd.unit6) : "", fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.unit7 != 0 ? string.Format("{0:N0}", pickd.unit7) : "", fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.unit8 != 0 ? string.Format("{0:N0}", pickd.unit8) : "", fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.unit9 != 0 ? string.Format("{0:N0}", pickd.unit9) : "", fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    //orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.unit10 != 0 ? string.Format("{0:N0}", pickd.unit10) : "", fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.totalUnit != 0 ? string.Format("{0:N0}", pickd.totalUnit) : "", fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(string.Format(CultureInfo.CurrentCulture, "{0:C2}", pickd.price), fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(string.Format(CultureInfo.CurrentCulture, "{0:C2}", pickd.extPrice), fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.status, fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.warehouse, fontN(9)), Border = PdfPCell.NO_BORDER, PaddingBottom = 3.0f });

                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase("Memo:", fontB(9)), Border = PdfPCell.NO_BORDER, PaddingTop = 1.0f, PaddingLeft = 8.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(string.Format("{0}", pickd.memo), fontN(9)), Colspan = 6, Border = PdfPCell.NO_BORDER, PaddingTop = 1.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase("Bin Location:", fontB(9)), Colspan = 2, Border = PdfPCell.NO_BORDER, PaddingTop = 1.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.binlocation, fontN(9)), Colspan = 3, Border = PdfPCell.NO_BORDER, PaddingTop = 1.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase("Bin Location 2:", fontB(9)), Colspan = 2, Border = PdfPCell.NO_BORDER, PaddingTop = 1.0f });
                                    orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(pickd.binlocation2, fontN(9)), Colspan = 2, Border = PdfPCell.NO_BORDER, PaddingTop = 1.0f });
                                    //orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase(" ", FontContent), Border = PdfPCell.NO_BORDER, PaddingBottom = 6.0f });                    

                                    total_qty += pickd.totalUnit;
                                    sub_total += pickd.extPrice;

                                    if (pickd.subdivision == "PREMIUM")
                                    {
                                        isPremium = true;
                                    }
                                    //orderItemTable.AddCell(new PdfPCell() { Colspan = 2, Border = PdfPCell.NO_BORDER, FixedHeight = 4.0f });

                                }
                            }

                            orderItemTable.CompleteRow();
                            mainTable.AddCell(orderItemTable);

                            PdfPTable routeTable = new PdfPTable(6);
                            routeTable.SetWidths(new float[] { 1.0f, 8.0f, 0.1f, 1.3f, 2.0f, 0.2f });
                            routeTable.WidthPercentage = 100.0f;

                            //infoTable.HorizontalAlignment = 1; // 0 = Element.ALIGN_JUSTIFIED;
                            //infoTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                            //infoTable.DefaultCell.Padding = 40;
                            routeTable.DefaultCell.Border = PdfPCell.BOX;
                            routeTable.DefaultCell.BorderWidth = 1.0f;
                            //routeTable.SpacingAfter = 20.0f;

                            //orderItemTable.AddCell(new PdfPCell() { Phrase = new Phrase("Desc: " + sample.descript, FontContent), Border = PdfPCell.BOTTOM_BORDER, PaddingBottom = 3.0f });
                            routeTable.AddCell(space3);
                            routeTable.AddCell(new PdfPCell() { Phrase = new Phrase("Grand Total", fontB(12)), Colspan = 3, Border = PdfPCell.NO_BORDER, PaddingLeft = 10.0f, PaddingBottom = 5.0f });
                            routeTable.AddCell(new PdfPCell() { Phrase = new Phrase("Routing Guide", fontB(9)), Rowspan = 2, HorizontalAlignment = PdfPCell.ALIGN_CENTER, Border = PdfPCell.BOX });
                            routeTable.AddCell(new PdfPCell() { Phrase = new Phrase(" ", FontContent), Rowspan = 2, Border = PdfPCell.BOX });
                            routeTable.AddCell(new PdfPCell() { Phrase = new Phrase(" ", FontContent), Rowspan = 2, Border = PdfPCell.NO_BORDER });
                            routeTable.AddCell(new PdfPCell() { Phrase = new Phrase("Amount:", fontB(10)), Border = PdfPCell.BOX, HorizontalAlignment = PdfPCell.ALIGN_RIGHT, PaddingRight = 5.0f, FixedHeight = 19.0f });
                            routeTable.AddCell(new PdfPCell() { Phrase = new Phrase(string.Format(CultureInfo.CurrentCulture, "{0:C2}", sub_total), fontB(10)), Border = PdfPCell.BOX, PaddingLeft = 5.0f });
                            routeTable.AddCell(new PdfPCell() { Phrase = new Phrase(" ", FontContent), Rowspan = 2, Border = PdfPCell.NO_BORDER });
                            routeTable.AddCell(new PdfPCell() { Phrase = new Phrase("Qty: ", fontB(10)), Border = PdfPCell.BOX, HorizontalAlignment = PdfPCell.ALIGN_RIGHT, PaddingRight = 5.0f, FixedHeight = 19.0f });
                            routeTable.AddCell(new PdfPCell() { Phrase = new Phrase(string.Format("{0:N0}", total_qty), fontB(10)), Border = PdfPCell.BOX, PaddingLeft = 5.0f });

                            //mainTable.SpacingAfter = 10.0f;
                            //mainTable.AddCell(new Paragraph("Hello World!!!!"));
                            //orderItemTable.AddCell(new PdfPCell() { CellEvent = new RoundRectangle(11.0f, 3.5f, 8.0f, 8.0f, 2.0f), Border = PdfPCell.NO_BORDER, PaddingBottom = 6.0f });
                            //orderItemTable.AddCell(new PdfPCell() { CellEvent = new RoundRectangle(18.0f, 3.5f, 8.0f, 8.0f, 2.0f), Border = PdfPCell.NO_BORDER, PaddingBottom = 6.0f });
                            routeTable.CompleteRow();
                            mainTable.AddCell(routeTable);


                            PdfPTable attTable = new PdfPTable(15);
                            attTable.SetWidths(new float[] { 0.3f, 1.2f, 0.2f, 1.2f, 0.2f, 1.2f, 0.2f, 1.2f, 0.2f, 1.2f, 0.2f, 1.2f, 0.2f, 3.0f, 0.2f });

                            attTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
                            //attTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                            //attTable.DefaultCell.Padding = 40;
                            attTable.DefaultCell.Border = PdfPCell.BOX;
                            attTable.DefaultCell.BorderWidth = 2.0f;
                            attTable.DefaultCell.FixedHeight = 56.0f;

                            attTable.SpacingBefore = 5.0f;

                            attTable.AddCell(new PdfPCell { Border = PdfPCell.NO_BORDER });
                            attTable.AddCell(new Phrase("Box Size", FontFactory.GetFont("Arial", 10, Font.UNDERLINE)));
                            attTable.AddCell(new PdfPCell { Border = PdfPCell.NO_BORDER });
                            attTable.AddCell(new Phrase("Carton No", FontFactory.GetFont("Arial", 10, Font.UNDERLINE)));
                            attTable.AddCell(new PdfPCell { Border = PdfPCell.NO_BORDER });
                            attTable.AddCell(new Phrase("# Ctns", FontFactory.GetFont("Arial", 10, Font.UNDERLINE)));
                            attTable.AddCell(new PdfPCell { Border = PdfPCell.NO_BORDER });
                            attTable.AddCell(new Phrase("# Pieces", FontFactory.GetFont("Arial", 10, Font.UNDERLINE)));
                            attTable.AddCell(new PdfPCell { Border = PdfPCell.NO_BORDER });
                            attTable.AddCell(new Phrase("Freight", FontFactory.GetFont("Arial", 10, Font.UNDERLINE)));
                            attTable.AddCell(new PdfPCell { Border = PdfPCell.NO_BORDER });
                            attTable.AddCell(new Phrase("Weight", FontFactory.GetFont("Arial", 10, Font.UNDERLINE)));
                            attTable.AddCell(new PdfPCell { Border = PdfPCell.NO_BORDER });

                            PdfPTable calTable = new PdfPTable(1);
                            calTable.SetWidths(new float[] { 1.0f });
                            calTable.WidthPercentage = 100.0f;

                            calTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;

                            calTable.DefaultCell.Border = PdfPCell.BOX;
                            calTable.DefaultCell.BorderWidth = 1.0f;

                            calTable.AddCell(new Phrase("Sales Order Discount Rate", fontB(9)));
                            calTable.AddCell(new Phrase(string.Format("{0:P2}", pickh.dcrate), fontN(9)));
                            calTable.AddCell(new Phrase("Customer Contact 1", fontB(9)));
                            calTable.AddCell(new Phrase(string.Format("{0}", customer.Contact1), fontN(9)));
                            calTable.CompleteRow();

                            attTable.AddCell(new PdfPCell { Table = calTable, Border = PdfPCell.NO_BORDER, PaddingLeft = 14.0f, PaddingRight = 10.0f });
                            attTable.AddCell(new PdfPCell { Border = PdfPCell.NO_BORDER });

                            attTable.AddCell(new PdfPCell { Phrase = new Phrase("Picked BY:", fontB(15)), Colspan = 4, Border = PdfPCell.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, PaddingLeft = 5.0f, PaddingTop = 10.0f });
                            attTable.AddCell(new PdfPCell { Border = PdfPCell.BOTTOM_BORDER, Colspan = 4 });
                            attTable.AddCell(new PdfPCell { Phrase = new Phrase("Packed BY:", fontB(15)), Colspan = 4, Border = PdfPCell.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, PaddingLeft = 5.0f, PaddingTop = 10.0f });
                            attTable.AddCell(new PdfPCell { Border = PdfPCell.BOTTOM_BORDER, Colspan = 2 });
                            attTable.AddCell(space1);

                            if (isPremium)
                            {
                                attTable.AddCell(new PdfPCell { Phrase = new Phrase("P R E M I U M", FontFactory.GetFont("Arial", 68, Font.BOLD, BaseColor.LIGHT_GRAY)), Colspan = 15, Border = PdfPCell.NO_BORDER, HorizontalAlignment = PdfPCell.ALIGN_CENTER, PaddingTop = 0.0f });
                            }
                            //mainTable.SpacingAfter = 10.0f;
                            //mainTable.AddCell(new Paragraph("Hello World!!!!"));
                            //orderItemTable.AddCell(new PdfPCell() { CellEvent = new RoundRectangle(11.0f, 3.5f, 8.0f, 8.0f, 2.0f), Border = PdfPCell.NO_BORDER, PaddingBottom = 6.0f });
                            //orderItemTable.AddCell(new PdfPCell() { CellEvent = new RoundRectangle(18.0f, 3.5f, 8.0f, 8.0f, 2.0f), Border = PdfPCell.NO_BORDER, PaddingBottom = 6.0f });
                            attTable.CompleteRow();
                            mainTable.AddCell(attTable);
                        }


                        mainTable.CompleteRow();
                        doc.Add(mainTable);

                        //paragraph1.Add("");
                        //doc.Add(paragraph1);
                        //paragraph2.Add(table);
                        //doc.Add(paragraph2);    

                        //writer.Close();
                        //fs.Close();
                        //baos.WriteTo(context.Response.OutputStream);                  

                        doc.Close();

                        int totalPages = GetTotalPages(pdfStream.ToArray());

                        MemoryStream outputStream = UpdatePageNumbers(pdfStream.ToArray(), totalPages);

                        //pdfStream.Position = 0;

                        // ✅ Step 2: Send PDF directly to printer (No Image Conversion)
                        string printerName = GetManualPrinter();
                        if (string.IsNullOrEmpty(printerName))
                        {
                            throw new Exception("No default printer found.");
                        }

                        try
                        {
                            //await File.WriteAllBytesAsync($"C:\\GeneratedPDFs\\print_{pickh.pickno}.pdf", outputStream.ToArray()); // Save for debug
                            //await UpdatePrintInfo(jobParams, pickh.pickno);
                            await RawPrint(outputStream.ToArray(), printerName, jobParams, pickh.pickno);

                        }
                        catch (Exception ex)
                        {
                            _tracker.UpdateJob(jobId, $"Error: {ex.Message}");
                            _logger.LogError($"Error occurred while printing: {ex.Message}");
                        }


                        var counter = string.Format("{0:P0}", ((float)++cnt / (float)total));
                        _tracker.UpdateJob(jobId, $"Printing... {counter}");
                    }

                }
            }
                
        }

        private int GetTotalPages(byte[] pdfBytes)
        {
            using (PdfReader reader = new PdfReader(pdfBytes))
            {
                return reader.NumberOfPages;
            }
        }

        // Function to update "Page X of Y" dynamically
        private MemoryStream UpdatePageNumbers(byte[] pdfBytes, int totalPages)
        {
            using (MemoryStream updatedStream = new MemoryStream())
            {
                PdfReader reader = new PdfReader(pdfBytes);
                using (PdfStamper stamper = new PdfStamper(reader, updatedStream))
                {
                    int pageCount = reader.NumberOfPages;
                    for (int i = 1; i <= pageCount; i++)
                    {
                        PdfContentByte cb = stamper.GetOverContent(i);
                        ColumnText.ShowTextAligned(cb, Element.ALIGN_RIGHT,
                            new Phrase(string.Format("Page {0} of {1}", i, totalPages), FontFactory.GetFont("Arial", 9, Font.NORMAL)), 590, 774, 0);
                    }

                    if (updatedStream.Length == 0)
                    {
                        throw new Exception("PDF generation failed! MemoryStream is empty.");
                    }

                    //updatedStream.Position = 0;
                }

                return updatedStream;
            }
        }                

        private async Task RawPrint(byte[] pdfBytes, string printerName, JobParemeters jobParams, int pickno)
        {
            //byte[] pdfBytes = pdfStream.ToArray();

            IntPtr hPrinter;
            DOC_INFO_1 docInfo = new DOC_INFO_1
            {
                pDocName = "Printing PDF Document",
                pOutputFile = null,
                pDataType = "RAW"
            };

            bool printSuccessful = false;

            if (OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
            {
                try
                {
                    if (StartDocPrinter(hPrinter, 1, docInfo))
                    {
                        if (StartPagePrinter(hPrinter))
                        {
                            IntPtr unmanagedBytes = Marshal.AllocHGlobal(pdfBytes.Length);
                            Marshal.Copy(pdfBytes, 0, unmanagedBytes, pdfBytes.Length);
                            int bytesWritten;
                            bool printResult = WritePrinter(hPrinter, unmanagedBytes, pdfBytes.Length, out bytesWritten);
                            
                            // Check if the correct number of bytes were written
                            if (printResult && bytesWritten == pdfBytes.Length)
                            {
                                printSuccessful = true;
                            }

                            Marshal.FreeHGlobal(unmanagedBytes);
                            EndPagePrinter(hPrinter);
                        }
                        EndDocPrinter(hPrinter);
                    }
                }
                finally
                {
                    ClosePrinter(hPrinter);
                }
            }
            else
            {
                throw new Exception("Failed to open printer.");
            }

            // If printing was successful, update the database
            if (printSuccessful)
            {                
                try
                {
                    await UpdatePrintInfo(jobParams, pickno);
                }
                catch (Exception ex)
                {
                    _tracker.UpdateJob(jobParams.JobId, $"Error: {ex.Message}");
                    _logger.LogError($"Error occurred while printing: {ex.Message}");
                }                
                
            }
            else
            {
                
                throw new Exception("Printing failed or document was not completely written.");
            }
        }

        private async Task UpdatePrintInfo(JobParemeters jobParams, int pickno)
        {
            /*
            var pickhRecord = context.PickHs.SingleOrDefault(p => p.Pickno == pickno);

            if (pickhRecord != null)
            {
                pickhRecord.Printcount = ++pickhRecord.Printcount ?? 0;
                pickhRecord.Lastprintuser = "RTI2";
                pickhRecord.LastPrintDate = DateTime.Now;
                context.SaveChanges();
            }
            else
            {
                throw new Exception("Pickh record not found.");
            }
            */
            try
            {
                string jobId = jobParams.JobId;                
                string userName = jobParams.UserName;

                using(var scope = _scopeFactory.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<AGEntities>();

                    var jobidParam = new SqlParameter("@jobid", jobId);
                    var picknoParam = new SqlParameter("@processid", pickno);
                    var userNameParam = new SqlParameter("@user_name", userName);

                    //await context.AutoJobs.FromSqlRaw("Select Top(1) * From AutoJob", new SqlParameter("@paramName", "RTI2")).ToListAsync();
                    await context.Database.ExecuteSqlRawAsync(
                        "EXEC asp_Create_Auto_Job_By_Type @jobid, @processid, @user_name", jobidParam, picknoParam, userNameParam);

                }

            }
            catch(Exception e)
            {
                throw;
            }
            
        }

        private string GetDefaultPrinter()
        {
            PrinterSettings settings = new PrinterSettings();
            return settings.PrinterName;
        }

        private string GetManualPrinter()
        {
            return "iR-ADV 4535";
        }

        private Font fontN(float size)
        {
            Font f = FontFactory.GetFont("Arial", size, Font.NORMAL);
            return f;
        }

        private Font fontB(float size)
        {
            Font f = FontFactory.GetFont("Arial", size, Font.BOLD);
            return f;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public class DOC_INFO_1
        {
            public string pDocName;
            public string pOutputFile;
            public string pDataType;
        }

        [DllImport("winspool.Drv", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, IntPtr pDefault);

        [DllImport("winspool.Drv", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern bool StartDocPrinter(IntPtr hPrinter, int level, [In] DOC_INFO_1 di);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool StartPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, int dwCount, out int dwWritten);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool EndPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool ClosePrinter(IntPtr hPrinter);
    }

    public class PDFFooter : PdfPageEventHelper
    {        
        private dynamic _pickh;
        private string rootPath;

        public PDFFooter(object pickh, string rootPath)
        {
            this._pickh = pickh as dynamic;
            this.rootPath = rootPath;
        }

        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            base.OnOpenDocument(writer, document);
            /*
            PdfPTable tabFot = new PdfPTable(new float[] { 1.0f });
            tabFot.HorizontalAlignment = 2;
            tabFot.SpacingAfter = 10.0f;

            tabFot.TotalWidth = 300.0f;
            PdfPCell cell = new PdfPCell(new Phrase("Header"));
            tabFot.AddCell(cell);
            tabFot.WriteSelectedRows(0, -1, 350, document.Top , writer.DirectContent);
            */
        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document document)
        {
            base.OnStartPage(writer, document);
            
            PdfContentByte cb = writer.DirectContent;

            var path = Path.Combine(rootPath, "Images", "august_logo.jpg");
            if (File.Exists(path))
            {
                //string imgpath = HttpContext.Current.Server.MapPath("~/DLIB/");
                iTextSharp.text.Image logoImg = iTextSharp.text.Image.GetInstance(path);

                // add a image         
                PdfPCell logoImgCell = new PdfPCell(logoImg, true);
                //logoImgCell.Colspan = 1;
                logoImgCell.FixedHeight = 72.0f;
                logoImgCell.HorizontalAlignment = 0;
                logoImgCell.PaddingBottom = 5.0f;

                logoImgCell.Border = PdfPCell.NO_BORDER;
                //Logo Image...
                //topTable.AddCell(logoImgCell);
                logoImg.ScaleAbsoluteWidth(120.0f);
                logoImg.ScaleAbsoluteHeight(70.0f);
                logoImg.SetAbsolutePosition(14, 712);

                cb.AddImage(logoImg);
            }

            Barcode128 barcodeImg = new Barcode128();
            barcodeImg.CodeType = Barcode128.CODE128;
            barcodeImg.Font = null;
            barcodeImg.Code = _pickh.pickno.ToString();

            Image image128 = barcodeImg.CreateImageWithBarcode(cb, null, null);
            image128.ScaleAbsoluteWidth(80.0f);
            image128.ScaleAbsoluteHeight(30.0f);
            image128.SetAbsolutePosition(364, 744);
            cb.AddImage(image128);

            //var baseFont = FontFactory.GetFont("Arial", 10, Font.NORMAL);
            ColumnText.ShowTextAligned(cb, Element.ALIGN_RIGHT, new Phrase(DateTime.Now.ToLocalTime().ToString("yyyy-M-dd H:mm:ss tt"), FontFactory.GetFont("Arial", 8, Font.NORMAL)), 590, 764, 0);

            if (_pickh.printcount > 0)
            {
                ColumnText.ShowTextAligned(cb, Element.ALIGN_RIGHT, new Phrase(string.Format("{0}", _pickh.printcount), FontFactory.GetFont("Arial", 12, Font.NORMAL)), 370, 730, 0);
                ColumnText.ShowTextAligned(cb, Element.ALIGN_RIGHT, new Phrase("Duplicate", FontFactory.GetFont("Arial", 12, Font.BOLD, BaseColor.LIGHT_GRAY)), 454, 730, 0);
            }            
        }

        // write on end of each page
        public override void OnEndPage(PdfWriter writer, Document document)
        {
            base.OnEndPage(writer, document);

            PdfContentByte cb = writer.DirectContent;
            /*
            PdfPTable footerTable = new PdfPTable(new float[] { 1.1f, 1.0f });
            footerTable.TotalWidth = document.GetRight(0) - 20.0f;
            footerTable.WidthPercentage = 100.0f;
            footerTable.LockedWidth = true;
            footerTable.HorizontalAlignment = Element.ALIGN_CENTER;

            footerTable.DefaultCell.Border = PdfPCell.NO_BORDER;
            footerTable.DefaultCell.BorderWidth = 1.0f;

            //document.Add(footerTable);
            footerTable.WriteSelectedRows(0, -1, document.LeftMargin, document.Bottom + 250.0f, writer.DirectContent);
            */

            //ColumnText.ShowTextAligned(cb, Element.ALIGN_RIGHT, phrase, 580, 774, 0);
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            base.OnCloseDocument(writer, document);
        }
    }
}
