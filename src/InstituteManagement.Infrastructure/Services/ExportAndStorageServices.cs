using ClosedXML.Excel;
using InstituteManagement.Application.DTOs;
using InstituteManagement.Application.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace InstituteManagement.Infrastructure.Services;

public class ExportService : IExportService
{
    static ExportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
        QuestPDF.Settings.UseSystemFonts = true;
        QuestPDF.Settings.ThrowOnMissingFontFamilies = false;
    }

    public byte[] ExportStudentsToExcel(IEnumerable<StudentListDto> students)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Students");
        ws.RightToLeft = true;

        var headers = new[] { "الكود", "الاسم", "الرقم القومي", "القسم", "الفرقة", "المرحلة", "الهاتف", "البريد الإلكتروني", "الحالة", "تاريخ القبول" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#0f4c81");
            ws.Cell(1, i + 1).Style.Font.FontColor = XLColor.White;
        }

        int row = 2;
        foreach (var s in students)
        {
            ws.Cell(row, 1).Value = s.StudentCode;
            ws.Cell(row, 2).Value = s.Name;
            ws.Cell(row, 3).Value = s.NationalId ?? "";
            ws.Cell(row, 4).Value = s.DeptName;
            ws.Cell(row, 5).Value = s.AcademicYear?.ToString() ?? "";
            ws.Cell(row, 6).Value = s.StudyStage ?? "";
            ws.Cell(row, 7).Value = s.Phone ?? "";
            ws.Cell(row, 8).Value = s.Email ?? "";
            ws.Cell(row, 9).Value = s.Status;
            ws.Cell(row, 10).Value = s.AdmissionDate.ToString("yyyy-MM-dd");
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportPaymentsToExcel(IEnumerable<StudentPaymentDto> payments)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Payments");
        ws.RightToLeft = true;

        var headers = new[] { "رقم الإيصال", "كود الطالب", "اسم الطالب", "القسم", "المبلغ", "النوع", "طريقة الدفع", "الحالة", "التاريخ" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#0f766e");
            ws.Cell(1, i + 1).Style.Font.FontColor = XLColor.White;
        }

        int row = 2;
        foreach (var p in payments)
        {
            ws.Cell(row, 1).Value = p.ReceiptNumber ?? "";
            ws.Cell(row, 2).Value = p.StudentCode;
            ws.Cell(row, 3).Value = p.StudentName;
            ws.Cell(row, 4).Value = p.DeptName;
            ws.Cell(row, 5).Value = p.Amount;
            ws.Cell(row, 6).Value = p.PaymentType;
            ws.Cell(row, 7).Value = p.PaymentMethod;
            ws.Cell(row, 8).Value = p.PaymentStatus;
            ws.Cell(row, 9).Value = p.PaymentDate.ToString("yyyy-MM-dd");
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportExpensesToExcel(IEnumerable<InstituteExpenseDto> expenses)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("المصروفات");
        ws.RightToLeft = true;
        var headers = new[] { "رقم المعاملة", "الوصف", "البند", "المبلغ", "التاريخ", "طريقة الدفع", "المسؤول", "المستفيد", "الحالة", "ملاحظات" };
        for (var i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#0f766e");
            ws.Cell(1, i + 1).Style.Font.FontColor = XLColor.White;
        }
        var row = 2;
        foreach (var item in expenses)
        {
            ws.Cell(row, 1).Value = item.TransactionNumber;
            ws.Cell(row, 2).Value = item.Description;
            ws.Cell(row, 3).Value = item.CategoryName;
            ws.Cell(row, 4).Value = item.Amount;
            ws.Cell(row, 5).Value = item.ExpenseDate.ToString("yyyy-MM-dd");
            ws.Cell(row, 6).Value = item.PaymentMethod;
            ws.Cell(row, 7).Value = item.ResponsibleName ?? item.ResponsibleUserId ?? "";
            ws.Cell(row, 8).Value = item.Beneficiary ?? "";
            ws.Cell(row, 9).Value = item.Status;
            ws.Cell(row, 10).Value = item.Notes ?? "";
            row++;
        }
        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportGradeImportBatchToExcel(IEnumerable<GradeImportBatchRowDto> rows)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("نتيجة الاستيراد");
        ws.RightToLeft = true;
        var headers = new[] { "رقم الصف", "كود الطالب", "اسم الطالب", "الدرجة العملية", "الدرجة النظرية", "الحالة", "سبب النتيجة" };
        for (var i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#0f766e");
            ws.Cell(1, i + 1).Style.Font.FontColor = XLColor.White;
        }
        var row = 2;
        foreach (var item in rows)
        {
            ws.Cell(row, 1).Value = item.RowNumber;
            ws.Cell(row, 2).Value = item.StudentCode;
            ws.Cell(row, 3).Value = item.StudentName ?? "";
            if (item.PracticalMark.HasValue) ws.Cell(row, 4).Value = item.PracticalMark.Value;
            if (item.TheoreticalMark.HasValue) ws.Cell(row, 5).Value = item.TheoreticalMark.Value;
            ws.Cell(row, 6).Value = item.Status;
            ws.Cell(row, 7).Value = item.ErrorDetails ?? "";
            row++;
        }
        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportExamResultsToExcel(IEnumerable<ExamResultEntryDto> results)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("ExamResults");
        ws.RightToLeft = true;

        var headers = new[] { "كود الطالب", "اسم الطالب", "المقرر", "الامتحان", "عملي", "نظري", "الإجمالي", "النهاية العظمى", "التقدير", "الحالة" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#1e293b");
            ws.Cell(1, i + 1).Style.Font.FontColor = XLColor.White;
        }

        int row = 2;
        foreach (var r in results)
        {
            ws.Cell(row, 1).Value = r.StudentCode;
            ws.Cell(row, 2).Value = r.StudentName;
            ws.Cell(row, 3).Value = r.CourseName;
            ws.Cell(row, 4).Value = r.ExamType;
            ws.Cell(row, 5).Value = r.PracticalMark;
            ws.Cell(row, 6).Value = r.TheoreticalMark;
            ws.Cell(row, 7).Value = r.Mark;
            ws.Cell(row, 8).Value = r.MaxMark;
            ws.Cell(row, 9).Value = r.Grade ?? "";
            ws.Cell(row, 10).Value = r.ResultStatus;
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    private static byte[] BuildExcelReport<T>(string sheetName, string[] headers, IEnumerable<T> items, Action<IXLWorksheet, int, T> writeRow)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(sheetName);
        ws.RightToLeft = true;

        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#1e293b");
            ws.Cell(1, i + 1).Style.Font.FontColor = XLColor.White;
        }

        int row = 2;
        foreach (var item in items)
        {
            writeRow(ws, row, item);
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportBooksToExcel(IEnumerable<BookDto> books)
    {
        return BuildExcelReport("المكتبة", new[] { "الكود", "ISBN", "عنوان الكتاب", "المؤلف", "التصنيف", "الناشر", "السنة", "إجمالي النسخ", "المتاح" }, books, (ws, r, b) =>
        {
            ws.Cell(r, 1).Value = b.BookId;
            ws.Cell(r, 2).Value = b.Isbn ?? "";
            ws.Cell(r, 3).Value = b.Title;
            ws.Cell(r, 4).Value = b.Author ?? "";
            ws.Cell(r, 5).Value = b.Category ?? "";
            ws.Cell(r, 6).Value = b.Publisher ?? "";
            ws.Cell(r, 7).Value = b.PublicationYear?.ToString() ?? "";
            ws.Cell(r, 8).Value = b.TotalCopies;
            ws.Cell(r, 9).Value = b.AvailableCopies;
        });
    }

    public byte[] ExportEquipmentToExcel(IEnumerable<EquipmentDto> equipment)
    {
        return BuildExcelReport("الأجهزة المعملية", new[] { "المعمل", "اسم الجهاز", "النوع", "الرقم التسلسلي", "الحالة", "تاريخ الشراء", "آخر صيانة" }, equipment, (ws, r, e) =>
        {
            ws.Cell(r, 1).Value = e.LabName;
            ws.Cell(r, 2).Value = e.EquipmentName;
            ws.Cell(r, 3).Value = e.EquipmentType ?? "";
            ws.Cell(r, 4).Value = e.SerialNumber ?? "";
            ws.Cell(r, 5).Value = e.EquipmentCondition;
            ws.Cell(r, 6).Value = e.PurchaseDate?.ToString("yyyy-MM-dd") ?? "";
            ws.Cell(r, 7).Value = e.LastMaintenanceDate?.ToString("yyyy-MM-dd") ?? "";
        });
    }

    public byte[] ExportAttendanceToExcel(IEnumerable<AttendanceRecordDto> attendance)
    {
        return BuildExcelReport("الحضور والغياب", new[] { "التاريخ", "كود الطالب", "اسم الطالب", "المقرر", "الحالة", "ملاحظات" }, attendance, (ws, r, a) =>
        {
            ws.Cell(r, 1).Value = a.AttendanceDate.ToString("yyyy-MM-dd");
            ws.Cell(r, 2).Value = a.StudentCode;
            ws.Cell(r, 3).Value = a.StudentName;
            ws.Cell(r, 4).Value = a.CourseName;
            ws.Cell(r, 5).Value = a.AttendanceStatus;
            ws.Cell(r, 6).Value = a.Notes ?? "";
        });
    }

    private static void AddBrandHeader(ColumnDescriptor col, string instituteName, string subtitle, string? logoPath)
    {
        col.Item().Row(row =>
        {
            if (!string.IsNullOrWhiteSpace(logoPath) && File.Exists(logoPath))
            {
                row.ConstantItem(50).PaddingLeft(10).Image(logoPath).FitArea();
            }
            row.RelativeItem().Column(info =>
            {
                info.Item().Text(instituteName).Bold().FontSize(15).FontColor(Colors.Blue.Darken3);
                info.Item().Text(subtitle).FontSize(10).FontColor(Colors.Grey.Darken2);
            });
        });
        col.Item().PaddingTop(4).PaddingBottom(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
    }

    private static byte[] BuildTablePdf(string instituteName, string subtitle, string? logoPath, bool landscape, Action<TableDescriptor> buildTable)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(landscape ? PageSizes.A4.Landscape() : PageSizes.A4);
                page.Margin(24);
                page.ContentFromRightToLeft();
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(10));

                page.Header().Column(col => AddBrandHeader(col, instituteName, subtitle, logoPath));
                page.Content().Table(buildTable);
                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("صفحة ");
                    x.CurrentPageNumber();
                    x.Span(" من ");
                    x.TotalPages();
                });
            });
        }).GeneratePdf();
    }

    public byte[] GenerateStudentsPdf(IEnumerable<StudentListDto> students, string instituteName, string? logoPath = null)
    {
        var list = students.ToList();
        return BuildTablePdf(instituteName, $"تقرير سجل الطلاب - تاريخ الإصدار: {DateTime.Now:yyyy-MM-dd HH:mm}", logoPath, true, table =>
        {
            table.ColumnsDefinition(c =>
            {
                c.RelativeColumn(1.2f);
                c.RelativeColumn(2.2f);
                c.RelativeColumn(1.5f);
                c.RelativeColumn(1.6f);
                c.RelativeColumn(0.8f);
                c.RelativeColumn(1.2f);
                c.RelativeColumn(1.0f);
            });

            table.Header(h =>
            {
                foreach (var title in new[] { "الكود", "اسم الطالب", "الرقم القومي", "القسم", "الفرقة", "الهاتف", "الحالة" })
                    h.Cell().Background(Colors.Blue.Darken3).Padding(5).Text(title).FontColor(Colors.White).Bold();
            });

            foreach (var s in list)
            {
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(s.StudentCode);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(s.Name);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(s.NationalId ?? "-");
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(s.DeptName);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(s.AcademicYear?.ToString() ?? "-");
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(s.Phone ?? "-");
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(s.Status);
            }
        });
    }

    public byte[] GenerateStudentProfilePdf(StudentDetailDto student, string instituteName, string? logoPath = null)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(24);
                page.ContentFromRightToLeft();
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(10));

                page.Header().Column(col => AddBrandHeader(col, instituteName, $"ملف الطالب التفصيلي - كود: {student.StudentCode}", logoPath));

                page.Content().Column(col =>
                {
                    col.Spacing(10);
                    col.Item().Background(Colors.Grey.Lighten4).Padding(10).Column(info =>
                    {
                        info.Spacing(4);
                        info.Item().Text($"الاسم الكامل: {student.Name}").Bold().FontSize(12);
                        info.Item().Text($"القسم: {student.DeptName} | الفرقة: {student.AcademicYear} | المرحلة: {student.StudyStage}");
                        info.Item().Text($"الرقم القومي: {student.NationalId ?? "-"} | الهاتف: {student.Phone ?? "-"} | البريد: {student.Email ?? "-"}");
                        info.Item().Text($"الحالة الأكاديمية: {student.Status} | تاريخ القيد: {student.AdmissionDate:yyyy-MM-dd}");
                    });

                    col.Item().Text($"الرسوم والمدفوعات ({student.Fees.Count} بند / {student.Payments.Count} دفعة)").Bold().FontSize(11).FontColor(Colors.Blue.Darken3);
                    col.Item().Table(t =>
                    {
                        t.ColumnsDefinition(c => { c.RelativeColumn(2); c.RelativeColumn(1); c.RelativeColumn(1); c.RelativeColumn(1); });
                        t.Header(h =>
                        {
                            foreach (var hdr in new[] { "البند", "الإجمالي", "المدفوع", "الحالة" })
                                h.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(hdr).FontColor(Colors.White).Bold();
                        });
                        foreach (var f in student.Fees)
                        {
                            t.Cell().BorderBottom(0.5f).Padding(4).Text(f.FeeTitle);
                            t.Cell().BorderBottom(0.5f).Padding(4).Text($"{f.TotalAmount:N2}");
                            t.Cell().BorderBottom(0.5f).Padding(4).Text($"{f.PaidAmount:N2}");
                            t.Cell().BorderBottom(0.5f).Padding(4).Text(f.FeeStatus);
                        }
                    });

                    col.Item().Text($"النتائج المعتمدة ({student.ExamResults.Count})").Bold().FontSize(11).FontColor(Colors.Blue.Darken3);
                    col.Item().Table(t =>
                    {
                        t.ColumnsDefinition(c => { c.RelativeColumn(2); c.RelativeColumn(1); c.RelativeColumn(1); c.RelativeColumn(1); c.RelativeColumn(1); });
                        t.Header(h =>
                        {
                            foreach (var hdr in new[] { "المقرر", "النوع", "الدرجة", "التقدير", "الحالة" })
                                h.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(hdr).FontColor(Colors.White).Bold();
                        });
                        foreach (var r in student.ExamResults)
                        {
                            t.Cell().BorderBottom(0.5f).Padding(4).Text(r.CourseName);
                            t.Cell().BorderBottom(0.5f).Padding(4).Text(r.ExamType);
                            t.Cell().BorderBottom(0.5f).Padding(4).Text($"{r.Mark:N1}/{r.MaxMark:N0}");
                            t.Cell().BorderBottom(0.5f).Padding(4).Text(r.Grade ?? "-");
                            t.Cell().BorderBottom(0.5f).Padding(4).Text(r.ResultStatus);
                        }
                    });
                });

                page.Footer().AlignCenter().Text($"تمت الطباعة بتاريخ {DateTime.Now:yyyy-MM-dd HH:mm}");
            });
        }).GeneratePdf();
    }

    public byte[] GeneratePaymentReceiptPdf(StudentPaymentDto payment, string instituteName, string? logoPath = null)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(24);
                page.ContentFromRightToLeft();
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(11));

                page.Content().Border(1.5f).BorderColor(Colors.Blue.Darken3).Padding(18).Column(col =>
                {
                    col.Spacing(8);
                    col.Item().Row(row =>
                    {
                        if (!string.IsNullOrWhiteSpace(logoPath) && File.Exists(logoPath))
                            row.ConstantItem(42).PaddingLeft(8).Image(logoPath).FitArea();
                        row.RelativeItem().AlignCenter().Column(c =>
                        {
                            c.Item().AlignCenter().Text(instituteName).Bold().FontSize(14).FontColor(Colors.Blue.Darken3);
                            c.Item().AlignCenter().Text("إيصال سداد رسوم دراسية").Bold().FontSize(12);
                        });
                    });
                    col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                    col.Item().Row(r =>
                    {
                        r.RelativeItem().Text($"رقم الإيصال: {payment.ReceiptNumber ?? $"#{payment.PaymentId}"}").Bold();
                        r.RelativeItem().AlignLeft().Text($"التاريخ: {payment.PaymentDate:yyyy-MM-dd}");
                    });

                    col.Item().Text($"اسم الطالب: {payment.StudentName}");
                    col.Item().Text($"كود الطالب: {payment.StudentCode}");
                    col.Item().Text($"القسم العلمي: {payment.DeptName}");
                    col.Item().Text($"نوع الرسوم: {payment.PaymentType}");
                    col.Item().Text($"طريقة الدفع: {payment.PaymentMethod}");
                    col.Item().Text($"حالة السداد: {payment.PaymentStatus}");

                    col.Item().PaddingTop(8).Background(Colors.Grey.Lighten4).Padding(10).Row(r =>
                    {
                        r.RelativeItem().Text("المبلغ المدفوع:").Bold();
                        r.RelativeItem().AlignLeft().Text($"{payment.Amount:N2} جنيه مصري").Bold().FontSize(13).FontColor(Colors.Teal.Darken3);
                    });

                    if (!string.IsNullOrWhiteSpace(payment.Notes))
                        col.Item().Text($"ملاحظات: {payment.Notes}").FontSize(10);

                    col.Item().PaddingTop(20).Row(r =>
                    {
                        r.RelativeItem().Text("توقيع الخزينة: ....................");
                        r.RelativeItem().AlignLeft().Text("ختم الشئون المالية: ....................");
                    });
                });
            });
        }).GeneratePdf();
    }

    public byte[] GeneratePaymentsReportPdf(IEnumerable<StudentPaymentDto> payments, string instituteName, string? logoPath = null)
    {
        var list = payments.ToList();
        return BuildTablePdf(instituteName, $"تقرير المتحصلات المالية ({list.Count} عملية | الإجمالي: {list.Where(x => x.PaymentStatus == "Paid").Sum(x => x.Amount):N2} ج.م)", logoPath, true, table =>
        {
            table.ColumnsDefinition(c => { c.RelativeColumn(1.2f); c.RelativeColumn(1.1f); c.RelativeColumn(2f); c.RelativeColumn(1.4f); c.RelativeColumn(1.2f); c.RelativeColumn(1f); c.RelativeColumn(0.9f); c.RelativeColumn(0.9f); });
            table.Header(h =>
            {
                foreach (var head in new[] { "رقم الإيصال", "التاريخ", "الطالب", "القسم", "النوع", "الطريقة", "المبلغ", "الحالة" })
                    h.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(head).FontColor(Colors.White).Bold();
            });
            foreach (var p in list)
            {
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(p.ReceiptNumber ?? $"#{p.PaymentId}");
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(p.PaymentDate.ToString("yyyy-MM-dd"));
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(p.StudentName);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(p.DeptName);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(p.PaymentType);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(p.PaymentMethod);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text($"{p.Amount:N2}");
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(p.PaymentStatus);
            }
        });
    }

    public byte[] GenerateExamResultsPdf(IEnumerable<ExamResultEntryDto> results, string instituteName, string title = "كشف نتائج الامتحانات", string? logoPath = null)
    {
        var list = results.ToList();
        return BuildTablePdf(instituteName, title, logoPath, false, table =>
        {
            table.ColumnsDefinition(c =>
            {
                c.RelativeColumn(1.2f);
                c.RelativeColumn(2.2f);
                c.RelativeColumn(1.8f);
                c.RelativeColumn(0.8f);
                c.RelativeColumn(0.8f);
                c.RelativeColumn(0.9f);
                c.RelativeColumn(1.1f);
                c.RelativeColumn(0.9f);
            });

            table.Header(h =>
            {
                foreach (var head in new[] { "الكود", "الطالب", "المقرر", "عملي", "نظري", "الإجمالي", "التقدير", "النتيجة" })
                    h.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(head).FontColor(Colors.White).Bold();
            });

            foreach (var r in list)
            {
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(r.StudentCode);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(r.StudentName);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(r.CourseName);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(r.PracticalMark.ToString("N1"));
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(r.TheoreticalMark.ToString("N1"));
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text($"{r.Mark:N1}/{r.MaxMark:N0}");
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(r.Grade ?? "-");
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(r.ResultStatus);
            }
        });
    }

    public byte[] GenerateLibraryPdf(IEnumerable<BookDto> books, IEnumerable<BorrowingDto> borrowings, string instituteName, string? logoPath = null)
    {
        var list = books.ToList();
        var activeCount = borrowings.Count(b => b.BorrowStatus == "Borrowed");
        return BuildTablePdf(instituteName, $"تقرير المكتبة وفهرس الكتب ({list.Count} كتاب | {activeCount} استعارة نشطة)", logoPath, true, table =>
        {
            table.ColumnsDefinition(c => { c.RelativeColumn(2.4f); c.RelativeColumn(1.6f); c.RelativeColumn(1.2f); c.RelativeColumn(1.2f); c.RelativeColumn(0.8f); c.RelativeColumn(0.8f); });
            table.Header(h =>
            {
                foreach (var head in new[] { "عنوان الكتاب", "المؤلف", "التصنيف", "ISBN", "النسخ", "المتاح" })
                    h.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(head).FontColor(Colors.White).Bold();
            });
            foreach (var b in list)
            {
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.Title);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.Author ?? "-");
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.Category ?? "-");
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.Isbn ?? "-");
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.TotalCopies.ToString());
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.AvailableCopies.ToString());
            }
        });
    }

    public byte[] GenerateLaboratoriesPdf(IEnumerable<EquipmentDto> equipment, string instituteName, string? logoPath = null)
    {
        var list = equipment.ToList();
        return BuildTablePdf(instituteName, $"تقرير تجهيزات وأجهزة المعامل ({list.Count} جهاز)", logoPath, true, table =>
        {
            table.ColumnsDefinition(c => { c.RelativeColumn(1.6f); c.RelativeColumn(2f); c.RelativeColumn(1.2f); c.RelativeColumn(1.2f); c.RelativeColumn(1f); c.RelativeColumn(1f); });
            table.Header(h =>
            {
                foreach (var head in new[] { "المعمل", "اسم الجهاز", "النوع", "الرقم التسلسلي", "الحالة", "آخر صيانة" })
                    h.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(head).FontColor(Colors.White).Bold();
            });
            foreach (var e in list)
            {
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(e.LabName);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(e.EquipmentName);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(e.EquipmentType ?? "-");
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(e.SerialNumber ?? "-");
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(e.EquipmentCondition);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(e.LastMaintenanceDate?.ToString("yyyy-MM-dd") ?? "-");
            }
        });
    }

    public byte[] GenerateAttendancePdf(IEnumerable<AttendanceRecordDto> attendance, string instituteName, string? logoPath = null)
    {
        var list = attendance.ToList();
        return BuildTablePdf(instituteName, $"تقرير سجل الحضور والغياب ({list.Count} سجل)", logoPath, true, table =>
        {
            table.ColumnsDefinition(c => { c.RelativeColumn(1f); c.RelativeColumn(1f); c.RelativeColumn(2f); c.RelativeColumn(1.8f); c.RelativeColumn(1f); c.RelativeColumn(1.5f); });
            table.Header(h =>
            {
                foreach (var head in new[] { "التاريخ", "الكود", "اسم الطالب", "المقرر", "الحالة", "ملاحظات" })
                    h.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(head).FontColor(Colors.White).Bold();
            });
            foreach (var a in list)
            {
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(a.AttendanceDate.ToString("yyyy-MM-dd"));
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(a.StudentCode);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(a.StudentName);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(a.CourseName);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(a.AttendanceStatus);
                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(a.Notes ?? "-");
            }
        });
    }
}

public class FileStorageService : IFileStorageService
{
    private readonly string _webRootPath;

    public FileStorageService(string webRootPath)
    {
        _webRootPath = webRootPath;
    }

    public async Task<string> SaveFileAsync(Stream fileStream, string fileName, string subfolder, CancellationToken ct = default)
    {
        var safeFolder = Path.Combine(_webRootPath, "uploads", subfolder);
        Directory.CreateDirectory(safeFolder);

        var ext = Path.GetExtension(fileName);
        var uniqueName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(safeFolder, uniqueName);

        await using var fs = new FileStream(fullPath, FileMode.Create);
        await fileStream.CopyToAsync(fs, ct);

        return $"/uploads/{subfolder}/{uniqueName}";
    }
}
