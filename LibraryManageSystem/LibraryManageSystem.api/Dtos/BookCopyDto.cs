using LibraryManageSystem.api.Domain.Enums;

namespace LibraryManageSystem.api.Dtos;

public record BookCopyDto(
    long Id,
    string Barcode,
    string SerialNumber,
    BookCopyStatus Status
);
