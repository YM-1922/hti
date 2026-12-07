namespace InstituteManagement.Domain.Entities;

public class Library
{
    public int LibraryId { get; set; }
    public int InstituteId { get; set; }
    public string LibraryName { get; set; } = string.Empty;
    public string? Location { get; set; }

    public Institute? Institute { get; set; }
    public ICollection<Book> Books { get; set; } = new List<Book>();
}

public class Book
{
    public int BookId { get; set; }
    public int LibraryId { get; set; }
    public string? Isbn { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? Publisher { get; set; }
    public short? PublicationYear { get; set; }
    public string? Category { get; set; }
    public bool IsDeleted { get; set; }

    public Library? Library { get; set; }
    public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
}

public class BookCopy
{
    public int CopyId { get; set; }
    public int BookId { get; set; }
    public string? ShelfNumber { get; set; }
    public string? Barcode { get; set; }
    public string CopyStatus { get; set; } = "Available";

    public Book? Book { get; set; }
    public ICollection<StudentBorrowing> Borrowings { get; set; } = new List<StudentBorrowing>();
}

public class StudentBorrowing
{
    public int BorrowId { get; set; }
    public int StudentId { get; set; }
    public int CopyId { get; set; }
    public DateOnly BorrowDate { get; set; }
    public DateOnly DueDate { get; set; }
    public DateOnly? ReturnDate { get; set; }
    public string BorrowStatus { get; set; } = "Borrowed";

    public Student? Student { get; set; }
    public BookCopy? BookCopy { get; set; }
}

public class Laboratory
{
    public int LabId { get; set; }
    public int RoomId { get; set; }
    public int? DeptId { get; set; }
    public string LabName { get; set; } = string.Empty;
    public string? LabType { get; set; }

    public Room? Room { get; set; }
    public Department? Department { get; set; }
    public ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
}

public class Equipment
{
    public int EquipmentId { get; set; }
    public int LabId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public string? EquipmentType { get; set; }
    public string? SerialNumber { get; set; }
    public string EquipmentCondition { get; set; } = "Good";
    public DateOnly? PurchaseDate { get; set; }
    public DateOnly? LastMaintenanceDate { get; set; }

    public Laboratory? Laboratory { get; set; }
    public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
}

public class Cafeteria
{
    public int CafeteriaId { get; set; }
    public int InstituteId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }

    public Institute? Institute { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

public class Product
{
    public int ProductId { get; set; }
    public int CafeteriaId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Category { get; set; }
    public decimal Price { get; set; }
    public string AvailabilityStatus { get; set; } = "Available";

    public Cafeteria? Cafeteria { get; set; }
}
