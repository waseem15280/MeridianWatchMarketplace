using MyWatchMarketplace.UserManagement.Domain.Enums;

namespace MyWatchMarketplace.UserManagement.Application.DTOs;

public record UserLoginDto(
    int Id,
    string Username,
    string Email,
    bool IsActive,
    DateTimeOffset Created,
    DateTimeOffset? LastLoginAt,
    List<UserAccountDto>? Accounts = null
);

public record UserAccountDto(
    int Id,
    int UserLoginId,
    string Name,
    string Email,
    string Role,
    string Avatar,
    string Location,
    string MemberSince,
    bool VerifiedDealer,
    string Bio,
    double Rating,
    int ReviewCount,
    int TotalSalesCount,
    string ResponseRate,
    string AvgShipTime,
    string? Phone,
    bool IsDefault,
    List<string>? Permissions = null,
    bool IsKycDone = false
);

public record LoginRequest(
    string UsernameOrEmail,
    string Password,
    bool IsMobileApp = false
);

public record LoginResponse(
    string Token,
    UserLoginDto Login,
    List<UserAccountDto> Accounts,
    int ActiveAccountId
);

public record RegisterRequest(
    string Username,
    string Email,
    string Password,
    string AccountName,
    UserRole Role,
    string? Location,
    string? Bio
);

public record AdminCreateUserRequest(
    string Username,
    string Email,
    string Password,
    string DisplayName,
    List<UserRole> Roles,
    string? Location = null,
    string? Bio = null
);

public record CreateUserAccountRequest(
    int UserLoginId,
    string Name,
    string Email,
    UserRole Role,
    string? Avatar,
    string? Location,
    string? Bio,
    string? Phone,
    bool? IsDefault
);

public record UpdateUserAccountRequest(
    string? Name,
    string? Email,
    UserRole? Role,
    string? Bio,
    string? Location,
    string? Avatar,
    string? Phone,
    bool? VerifiedDealer,
    bool? IsKycDone = null
);

public record UpdateUserStatusRequest(
    bool IsActive
);

public record AdminResetPasswordRequest(
    string NewPassword
);

public record UpdateUserLoginRequest(
    string? Username,
    string? Email,
    bool? IsActive
);

public record ChangePasswordRequest(
    string? UsernameOrEmail,
    int? LoginId,
    string CurrentPassword,
    string NewPassword
);

public record ChangePasswordResponse(
    bool Success,
    string Message
);

public record SellerOnboardingRequestDto(
    int Id,
    string Type,
    int? UserLoginId,
    string Username,
    string Email,
    string DisplayName,
    string? Location,
    string? Bio,
    string Status,
    DateTimeOffset SubmittedAt,
    DateTimeOffset? ReviewedAt = null,
    string? ReviewedBy = null,
    string? AdminNotes = null,
    string? RejectionReason = null,
    bool UserNotified = false
);

public record CreateSellerOnboardingRequest(
    string Type,
    int? UserLoginId,
    string Username,
    string Email,
    string? Password,
    string DisplayName,
    string? Location = null,
    string? Bio = null
);

public record ApproveSellerRequest(
    string? AdminUsername = null,
    string? Note = null
);

public record RejectSellerRequest(
    string Reason,
    string? AdminUsername = null
);

public record SellerDecisionNotificationDto(
    int Id,
    int RequestId,
    int? UserLoginId,
    string Username,
    string Email,
    string Status,
    string DisplayName,
    string Message,
    string? RejectionReason,
    DateTimeOffset Timestamp,
    bool Acknowledged
);
