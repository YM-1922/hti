using InstituteManagement.Application.DTOs;

namespace InstituteManagement.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardOverviewDto> GetOverviewAsync(CancellationToken ct = default);
}

public interface IStudentService
{
    Task<PagedResult<StudentListDto>> GetStudentsAsync(StudentFilterQuery query, CancellationToken ct = default);
    Task<StudentDetailDto?> GetStudentDetailAsync(int studentId, CancellationToken ct = default);
    Task<StudentDetailDto?> GetStudentByUserIdAsync(string userId, CancellationToken ct = default);
    Task<int> CreateStudentAsync(StudentSaveDto dto, string? actorUserId = null, string? actorName = null, CancellationToken ct = default);
    Task UpdateStudentAsync(StudentSaveDto dto, string? actorUserId = null, string? actorName = null, CancellationToken ct = default);
    Task ArchiveStudentAsync(int studentId, string? actorUserId = null, string? actorName = null, CancellationToken ct = default);
    Task AddDocumentAsync(int studentId, string documentType, string fileName, string filePath, CancellationToken ct = default);
    Task DeleteDocumentAsync(int documentId, CancellationToken ct = default);
    Task SaveGuardianAsync(StudentGuardianDto dto, CancellationToken ct = default);
    Task DeleteGuardianAsync(int guardianId, CancellationToken ct = default);
    Task AddTransferAsync(StudentTransferDto dto, CancellationToken ct = default);
    Task AddDisciplinaryRecordAsync(StudentDisciplinaryDto dto, CancellationToken ct = default);
    Task<int> ImportStudentsFromExcelAsync(Stream excelStream, CancellationToken ct = default);
    Task<StudentImportPreviewDto> PreviewStudentsFromExcelAsync(Stream excelStream, CancellationToken ct = default);
    Task<int> CommitStudentImportAsync(IReadOnlyCollection<StudentImportRowDto> rows, string? actorUserId = null, string? actorName = null, CancellationToken ct = default);
}

public interface IAcademicService
{
    Task<List<DepartmentDto>> GetDepartmentsAsync(CancellationToken ct = default);
    Task<int> SaveDepartmentAsync(DepartmentDto dto, CancellationToken ct = default);
    Task ArchiveDepartmentAsync(int deptId, CancellationToken ct = default);

    Task<List<CourseDto>> GetCoursesAsync(int? deptId = null, string? search = null, CancellationToken ct = default);
    Task<int> SaveCourseAsync(CourseDto dto, CancellationToken ct = default);
    Task ArchiveCourseAsync(int courseId, CancellationToken ct = default);

    Task<List<AcademicTermDto>> GetTermsAsync(CancellationToken ct = default);
    Task<int> SaveTermAsync(AcademicTermDto dto, CancellationToken ct = default);
    Task DeleteTermAsync(int termId, CancellationToken ct = default);

    Task<List<RoomDto>> GetRoomsAsync(CancellationToken ct = default);
    Task<int> SaveRoomAsync(RoomDto dto, CancellationToken ct = default);
    Task DeleteRoomAsync(int roomId, CancellationToken ct = default);

    Task<List<AcademicStaffDto>> GetAcademicStaffAsync(int? deptId = null, string? search = null, CancellationToken ct = default);
    Task<AcademicStaffDto?> GetAcademicStaffByUserIdAsync(string userId, CancellationToken ct = default);
    Task<int> SaveAcademicStaffAsync(AcademicStaffDto dto, CancellationToken ct = default);
    Task ArchiveAcademicStaffAsync(int staffId, CancellationToken ct = default);

    Task<List<CourseSectionDto>> GetSectionsAsync(int? termId = null, int? staffId = null, CancellationToken ct = default);
    Task<int> SaveSectionAsync(CourseSectionDto dto, CancellationToken ct = default);
    Task DeleteSectionAsync(int sectionId, CancellationToken ct = default);

    Task<List<EnrollmentDto>> GetEnrollmentsAsync(int? sectionId = null, int? studentId = null, CancellationToken ct = default);
    Task<int> EnrollStudentAsync(int studentId, int sectionId, CancellationToken ct = default);
    Task UpdateEnrollmentStatusAsync(int enrollmentId, string status, CancellationToken ct = default);

    Task<List<AttendanceRecordDto>> GetAttendanceAsync(int? sectionId = null, DateOnly? date = null, CancellationToken ct = default);
    Task SaveAttendanceAsync(int enrollmentId, DateOnly date, string status, string? notes, CancellationToken ct = default);

    Task<List<TimetableDto>> GetTimetablesAsync(int? sectionId = null, CancellationToken ct = default, int? staffId = null);
    Task<int> SaveTimetableAsync(TimetableDto dto, CancellationToken ct = default);
    Task DeleteTimetableAsync(int timetableId, CancellationToken ct = default);

    Task<List<TrainingDto>> GetTrainingsAsync(CancellationToken ct = default, int? supervisorId = null);
    Task SaveAttendanceForStaffAsync(int enrollmentId, DateOnly date, string status, string? notes, string userId, CancellationToken ct = default);
    Task<List<AttendanceRecordDto>> GetAttendanceForStaffAsync(string userId, int? sectionId = null, DateOnly? date = null, CancellationToken ct = default);
    Task<int> SaveTrainingAsync(TrainingDto dto, CancellationToken ct = default);
    Task DeleteTrainingAsync(int trainingId, CancellationToken ct = default);
}

public interface IFinanceService
{
    Task<FinancialSummaryDto> GetSummaryAsync(CancellationToken ct = default);
    Task<List<StudentFeeDto>> GetFeesAsync(string? studentSearch = null, CancellationToken ct = default);
    Task<int> CreateFeeAsync(StudentFeeDto dto, CancellationToken ct = default);
    Task CreateInstallmentsAsync(int studentId, int? termId, string titlePrefix, decimal totalAmount, int installmentsCount, DateOnly firstDueDate, CancellationToken ct = default);
    Task DeleteFeeAsync(int feeId, CancellationToken ct = default);
    Task<PagedResult<StudentPaymentDto>> GetPaymentsAsync(PagedQuery query, string? statusFilter = null, DateOnly? fromDate = null, DateOnly? toDate = null, CancellationToken ct = default, int? departmentId = null, byte? academicYear = null, string? paymentMethod = null, string? paymentType = null);
    Task<int> RecordPaymentAsync(StudentPaymentDto dto, string? actorUserId = null, string? actorName = null, CancellationToken ct = default);
    Task RefundPaymentAsync(int paymentId, string? reason, string? actorUserId = null, string? actorName = null, CancellationToken ct = default);
    Task<StudentPaymentDto?> GetPaymentByIdAsync(int paymentId, CancellationToken ct = default);
    Task<List<ExpenseCategoryDto>> GetExpenseCategoriesAsync(CancellationToken ct = default);
    Task<int> SaveExpenseCategoryAsync(ExpenseCategoryDto dto, string? actorUserId = null, string? actorName = null, CancellationToken ct = default);
    Task<List<InstituteExpenseDto>> GetExpensesAsync(string? search = null, int? categoryId = null, DateOnly? fromDate = null, DateOnly? toDate = null, CancellationToken ct = default);
    Task<ExpenseSummaryDto> GetExpenseSummaryAsync(CancellationToken ct = default);
    Task<int> SaveExpenseAsync(InstituteExpenseDto dto, string? actorUserId, string? actorName, CancellationToken ct = default);
    Task CancelExpenseAsync(int expenseId, string? actorUserId, string? actorName, CancellationToken ct = default);
    Task<List<OtherRevenueCategoryDto>> GetOtherRevenueCategoriesAsync(CancellationToken ct = default);
    Task<int> SaveOtherRevenueCategoryAsync(OtherRevenueCategoryDto dto, string? actorUserId, string? actorName, CancellationToken ct = default);
    Task<List<OtherRevenueTransactionDto>> GetOtherRevenueAsync(string? search = null, int? categoryId = null, DateOnly? fromDate = null, DateOnly? toDate = null, CancellationToken ct = default);
    Task<int> SaveOtherRevenueAsync(OtherRevenueTransactionDto dto, string? actorUserId, string? actorName, CancellationToken ct = default);
    Task CancelOtherRevenueAsync(int transactionId, string? actorUserId, string? actorName, CancellationToken ct = default);
    Task<FinancialReportDto> GetFinancialReportAsync(FinancialReportRequest request, CancellationToken ct = default);
}

public interface IExamControlService
{
    Task<List<ExamCommitteeDto>> GetCommitteesAsync(CancellationToken ct = default);
    Task<int> SaveCommitteeAsync(ExamCommitteeDto dto, CancellationToken ct = default);
    Task DeleteCommitteeAsync(int committeeId, CancellationToken ct = default);
    Task<List<ExamDto>> GetExamsAsync(int? sectionId = null, CancellationToken ct = default);
    Task<int> SaveExamAsync(ExamDto dto, CancellationToken ct = default);
    Task DeleteExamAsync(int examId, CancellationToken ct = default);
    Task<List<ExamScheduleDto>> GetSchedulesAsync(CancellationToken ct = default);
    Task<int> SaveScheduleAsync(ExamScheduleDto dto, CancellationToken ct = default);
    Task DeleteScheduleAsync(int scheduleId, CancellationToken ct = default);
    Task<List<ExamResultEntryDto>> GetResultsAsync(int? examId = null, string? studentCodeSearch = null, bool publishedOnly = false, CancellationToken ct = default);
    Task SaveStudentResultAsync(ExamResultEntryDto dto, string? actorUserId = null, string? actorName = null, CancellationToken ct = default);
    byte[] CreateGradeImportTemplate(int examId);
    Task<GradeImportPreviewDto> PreviewGradeImportAsync(int examId, Stream workbook, CancellationToken ct = default);
    Task<GradeImportBatchDto> CommitGradeImportAsync(int examId, string fileName, IReadOnlyCollection<GradeImportRowDto> rows, bool overwriteExisting, string? actorUserId = null, string? actorName = null, CancellationToken ct = default);
    Task<List<GradeImportBatchDto>> GetGradeImportBatchesAsync(string? search = null, int? examId = null, DateOnly? fromDate = null, DateOnly? toDate = null, CancellationToken ct = default);
    Task<List<GradeImportBatchRowDto>> GetGradeImportBatchRowsAsync(int batchId, CancellationToken ct = default);
    Task PublishExamAsync(int examId, bool publish, string? actorUserId = null, string? actorName = null, CancellationToken ct = default);
    Task<ExamAnalyticsDto> GetExamAnalyticsAsync(int? examId = null, CancellationToken ct = default);
}

public interface ILibraryService
{
    Task<List<BookDto>> GetBooksAsync(string? search = null, CancellationToken ct = default);
    Task<int> SaveBookAsync(BookDto dto, int initialCopies = 1, CancellationToken ct = default);
    Task ArchiveBookAsync(int bookId, CancellationToken ct = default);
    Task<List<BookCopyDto>> GetCopiesAsync(int? bookId = null, CancellationToken ct = default);
    Task<int> AddCopyAsync(int bookId, string shelfNumber, string? barcode, CancellationToken ct = default);
    Task<List<BorrowingDto>> GetBorrowingsAsync(bool overdueOnly = false, CancellationToken ct = default);
    Task<int> BorrowBookAsync(int studentId, int copyId, DateOnly dueDate, CancellationToken ct = default);
    Task ReturnBookAsync(int borrowId, CancellationToken ct = default);
}

public interface ILaboratoryService
{
    Task<List<LaboratoryDto>> GetLaboratoriesAsync(CancellationToken ct = default);
    Task<int> SaveLaboratoryAsync(LaboratoryDto dto, CancellationToken ct = default);
    Task DeleteLaboratoryAsync(int labId, CancellationToken ct = default);
    Task<List<EquipmentDto>> GetEquipmentAsync(int? labId = null, CancellationToken ct = default);
    Task<int> SaveEquipmentAsync(EquipmentDto dto, CancellationToken ct = default);
    Task DeleteEquipmentAsync(int equipmentId, CancellationToken ct = default);
    Task<List<MaintenanceRequestDto>> GetMaintenanceRequestsAsync(CancellationToken ct = default);
    Task<int> SaveMaintenanceRequestAsync(MaintenanceRequestDto dto, CancellationToken ct = default);
    Task DeleteMaintenanceRequestAsync(int requestId, CancellationToken ct = default);
}

public interface ISecurityService
{
    Task<List<SecurityStaffDto>> GetSecurityStaffAsync(CancellationToken ct = default);
    Task<int> SaveSecurityStaffAsync(SecurityStaffDto dto, CancellationToken ct = default);
    Task DeleteSecurityStaffAsync(int securityId, CancellationToken ct = default);
    Task<List<SecurityIncidentDto>> GetIncidentsAsync(CancellationToken ct = default);
    Task<int> SaveIncidentAsync(SecurityIncidentDto dto, CancellationToken ct = default);
    Task DeleteIncidentAsync(int incidentId, CancellationToken ct = default);
    Task<List<VisitorLogDto>> GetVisitorLogsAsync(CancellationToken ct = default);
    Task<int> CheckInVisitorAsync(VisitorLogDto dto, CancellationToken ct = default);
    Task CheckOutVisitorAsync(int visitorId, CancellationToken ct = default);
}

public interface ICampusOperationsService
{
    Task<List<PublicAnnouncementDto>> GetAnnouncementsAsync(CancellationToken ct = default);
    Task<int> SaveAnnouncementAsync(PublicAnnouncementDto dto, CancellationToken ct = default);
    Task DeleteAnnouncementAsync(int announcementId, CancellationToken ct = default);

    Task<List<MarketingCampaignDto>> GetCampaignsAsync(CancellationToken ct = default);
    Task<int> SaveCampaignAsync(MarketingCampaignDto dto, CancellationToken ct = default);
    Task DeleteCampaignAsync(int campaignId, CancellationToken ct = default);

    Task<List<YouthActivityDto>> GetYouthActivitiesAsync(CancellationToken ct = default);
    Task<int> SaveYouthActivityAsync(YouthActivityDto dto, CancellationToken ct = default);
    Task DeleteYouthActivityAsync(int activityId, CancellationToken ct = default);
    Task<List<ActivityRegistrationDto>> GetActivityRegistrationsAsync(int? activityId = null, CancellationToken ct = default);
    Task RegisterStudentForActivityAsync(int activityId, int studentId, string? notes, CancellationToken ct = default);

    Task<List<SupportTicketDto>> GetSupportTicketsAsync(CancellationToken ct = default);
    Task<int> SaveSupportTicketAsync(SupportTicketDto dto, CancellationToken ct = default);
    Task DeleteSupportTicketAsync(int ticketId, CancellationToken ct = default);
    Task<List<ItAssetDto>> GetItAssetsAsync(CancellationToken ct = default);
    Task<int> SaveItAssetAsync(ItAssetDto dto, CancellationToken ct = default);
    Task DeleteItAssetAsync(int assetId, CancellationToken ct = default);

    Task<List<CafeteriaDto>> GetCafeteriasAsync(CancellationToken ct = default);
    Task<int> SaveCafeteriaAsync(CafeteriaDto dto, CancellationToken ct = default);
    Task<List<ProductDto>> GetProductsAsync(int? cafeteriaId = null, CancellationToken ct = default);
    Task<int> SaveProductAsync(ProductDto dto, CancellationToken ct = default);
    Task DeleteProductAsync(int productId, CancellationToken ct = default);

    Task<List<AdministrationUnitDto>> GetAdministrationsAsync(CancellationToken ct = default);
    Task<List<DepartmentEmployeeDto>> GetDepartmentEmployeesAsync(int? administrationId = null, CancellationToken ct = default);
    Task<int> SaveDepartmentEmployeeAsync(DepartmentEmployeeDto dto, CancellationToken ct = default);
    Task DeleteDepartmentEmployeeAsync(int employeeId, CancellationToken ct = default);

    Task<List<CleaningStaffDto>> GetCleaningStaffAsync(CancellationToken ct = default);
    Task<int> SaveCleaningStaffAsync(CleaningStaffDto dto, CancellationToken ct = default);
    Task DeleteCleaningStaffAsync(int cleaningId, CancellationToken ct = default);

    Task<List<AlumniAffairsDto>> GetAlumniAffairsAsync(CancellationToken ct = default);
    Task<int> SaveAlumniAffairsAsync(AlumniAffairsDto dto, CancellationToken ct = default);
    Task DeleteAlumniAffairsAsync(int alumniId, CancellationToken ct = default);
}

public interface IAdminGovernanceService
{
    Task<List<UserAccountDto>> GetUsersAsync(CancellationToken ct = default);
    Task<(bool Succeeded, string? Error)> CreateUserAsync(CreateUserAccountDto dto, string? actorUserId = null, string? actorName = null, CancellationToken ct = default);
    Task<(bool Succeeded, string? Error)> ResetPasswordAsync(string userId, string newPassword, string? actorUserId = null, string? actorName = null, CancellationToken ct = default);
    Task<(bool Succeeded, string? Error)> DeleteUserAsync(string userId, string? actorUserId = null, string? actorName = null, CancellationToken ct = default);
    Task ToggleUserStatusAsync(string userId, bool isActive, CancellationToken ct = default);
    Task UpdateUserRoleAsync(string userId, string newRole, string? departmentScope, CancellationToken ct = default);
    Task<List<AuditLogDto>> GetAuditLogsAsync(int take = 100, string? entityFilter = null, CancellationToken ct = default);
    Task LogAuditAsync(string? userId, string? userName, string action, string entityName, string? entityId, string? details, CancellationToken ct = default);
    Task<List<NotificationDto>> GetNotificationsAsync(string? role = null, int take = 30, CancellationToken ct = default);
    Task CreateNotificationAsync(string title, string message, string type = "Info", string? targetRole = null, CancellationToken ct = default);
    Task MarkNotificationReadAsync(int notificationId, CancellationToken ct = default);
    Task<Dictionary<string, string>> GetSettingsAsync(CancellationToken ct = default);
    Task SaveSettingAsync(string key, string value, string? description = null, CancellationToken ct = default);
    Task<string?> GetInstituteLogoPathAsync(CancellationToken ct = default);
    Task UpdateInstituteLogoPathAsync(string logoPath, CancellationToken ct = default);
}

public interface IExportService
{
    byte[] ExportStudentsToExcel(IEnumerable<StudentListDto> students);
    byte[] ExportPaymentsToExcel(IEnumerable<StudentPaymentDto> payments);
    byte[] ExportExpensesToExcel(IEnumerable<InstituteExpenseDto> expenses);
    byte[] ExportGradeImportBatchToExcel(IEnumerable<GradeImportBatchRowDto> rows);
    byte[] ExportExamResultsToExcel(IEnumerable<ExamResultEntryDto> results);
    byte[] ExportBooksToExcel(IEnumerable<BookDto> books);
    byte[] ExportEquipmentToExcel(IEnumerable<EquipmentDto> equipment);
    byte[] ExportAttendanceToExcel(IEnumerable<AttendanceRecordDto> records);

    byte[] GenerateStudentsPdf(IEnumerable<StudentListDto> students, string instituteName, string? logoFullPath = null);
    byte[] GenerateStudentProfilePdf(StudentDetailDto student, string instituteName, string? logoFullPath = null);
    byte[] GeneratePaymentReceiptPdf(StudentPaymentDto payment, string instituteName, string? logoFullPath = null);
    byte[] GeneratePaymentsReportPdf(IEnumerable<StudentPaymentDto> payments, string instituteName, string? logoFullPath = null);
    byte[] GenerateExamResultsPdf(IEnumerable<ExamResultEntryDto> results, string instituteName, string title, string? logoFullPath = null);
    byte[] GenerateLibraryPdf(IEnumerable<BookDto> books, IEnumerable<BorrowingDto> borrowings, string instituteName, string? logoFullPath = null);
    byte[] GenerateLaboratoriesPdf(IEnumerable<EquipmentDto> equipment, string instituteName, string? logoFullPath = null);
    byte[] GenerateAttendancePdf(IEnumerable<AttendanceRecordDto> records, string instituteName, string? logoFullPath = null);
}

public interface IFileStorageService
{
    Task<string> SaveFileAsync(Stream fileStream, string fileName, string subfolder, CancellationToken ct = default);
}

public interface IPrivateFileStorageService
{
    Task<PrivateFileWriteResult> SaveAsync(Stream source, string originalFileName, string category, long maxSizeBytes, CancellationToken ct = default);
    void Delete(string storagePath);
    string ResolvePath(string storagePath);
    bool TryResolveStudentPath(string? storedPath, string expectedFolder, string legacyWebRootPath, out string fullPath);
}

public interface IManagedFileService
{
    Task<List<ManagedFileDto>> ListAsync(string userId, bool includeAll, string? search = null, string? category = null, CancellationToken ct = default);
    Task<Guid> CreateAsync(Stream content, string fileName, string category, string userId, string userName, CancellationToken ct = default);
    Task AddVersionAsync(Guid id, Stream content, string fileName, string userId, bool isAdmin, CancellationToken ct = default);
    Task<List<ManagedFileVersionDto>> GetVersionsAsync(Guid id, string userId, bool isAdmin, CancellationToken ct = default);
    Task<ManagedFileDownload?> GetForDownloadAsync(Guid id, string userId, bool isAdmin, CancellationToken ct = default);
    Task SoftDeleteAsync(Guid id, string userId, bool isAdmin, CancellationToken ct = default);
}

public interface INotificationBroadcaster
{
    event Action<string, string, string, string?>? OnNotification;
    Task BroadcastAsync(string title, string message, string type = "Info", string? targetRole = null);
}
