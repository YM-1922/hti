using FluentValidation;
using InstituteManagement.Application.DTOs;

namespace InstituteManagement.Application.Validators;

public class StudentSaveValidator : AbstractValidator<StudentSaveDto>
{
    public StudentSaveValidator()
    {
        RuleFor(x => x.StudentCode)
            .NotEmpty().WithMessage("كود الطالب مطلوب / Student Code is required.")
            .MaximumLength(30);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("اسم الطالب مطلوب / Student Name is required.")
            .MaximumLength(150);

        RuleFor(x => x.DeptId)
            .GreaterThan(0).WithMessage("القسم العلمي مطلوب / Department is required.");

        RuleFor(x => x.NationalId)
            .Matches(@"^\d{14}$")
            .When(x => !string.IsNullOrWhiteSpace(x.NationalId))
            .WithMessage("الرقم القومي يجب أن يتكون من 14 رقماً / National ID must be 14 digits.");

        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("البريد الإلكتروني غير صالح / Invalid email address.");

        RuleFor(x => x.AcademicYear)
            .Must(y => y == null || (y >= 1 && y <= 4))
            .WithMessage("الفرقة الدراسية يجب أن تكون بين 1 و 4 / Academic year must be between 1 and 4.");
    }
}

public class StudentFeeValidator : AbstractValidator<StudentFeeDto>
{
    public StudentFeeValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0).WithMessage("يجب اختيار الطالب.");
        RuleFor(x => x.FeeTitle)
            .NotEmpty().WithMessage("بيان الرسوم مطلوب.")
            .MaximumLength(150);
        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("قيمة الرسوم يجب أن تكون أكبر من صفر.");
    }
}

public class StudentPaymentValidator : AbstractValidator<StudentPaymentDto>
{
    public StudentPaymentValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0).WithMessage("يجب اختيار الطالب / Student is required.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("المبلغ يجب أن يكون أكبر من صفر / Amount must be greater than zero.");

        RuleFor(x => x.PaymentType)
            .NotEmpty().WithMessage("نوع السداد مطلوب / Payment type is required.");

        RuleFor(x => x.PaymentMethod)
            .NotEmpty().WithMessage("طريقة الدفع مطلوبة / Payment method is required.");
    }
}

public class ExamResultEntryValidator : AbstractValidator<ExamResultEntryDto>
{
    public ExamResultEntryValidator()
    {
        RuleFor(x => x.ExamId).GreaterThan(0).WithMessage("يجب اختيار الامتحان.");
        RuleFor(x => x.StudentId).GreaterThan(0).WithMessage("يجب اختيار الطالب.");
        RuleFor(x => x.PracticalMark).GreaterThanOrEqualTo(0).WithMessage("الدرجة العملية لا يمكن أن تكون سالبة.");
        RuleFor(x => x.TheoreticalMark).GreaterThanOrEqualTo(0).WithMessage("الدرجة النظرية لا يمكن أن تكون سالبة.");
        RuleFor(x => x.Mark).GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(x => x.MaxMark > 0 ? x.MaxMark : 1000)
            .WithMessage("الدرجة لا يمكن أن تتجاوز النهاية العظمى.");
    }
}

public class CourseValidator : AbstractValidator<CourseDto>
{
    public CourseValidator()
    {
        RuleFor(x => x.DeptId).GreaterThan(0).WithMessage("القسم مطلوب.");
        RuleFor(x => x.CourseCode).NotEmpty().WithMessage("كود المقرر مطلوب.").MaximumLength(30);
        RuleFor(x => x.CourseName).NotEmpty().WithMessage("اسم المقرر مطلوب.").MaximumLength(150);
        RuleFor(x => x.Credits).GreaterThanOrEqualTo(0).WithMessage("الساعات المعتمدة غير صالحة.");
    }
}

public class BookValidator : AbstractValidator<BookDto>
{
    public BookValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("عنوان الكتاب مطلوب.").MaximumLength(200);
    }
}
