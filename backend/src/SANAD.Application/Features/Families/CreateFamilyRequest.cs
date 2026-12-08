using System.ComponentModel.DataAnnotations;

namespace SANAD.Application.Features.Families;

public sealed class CreateFamilyRequest
{
    [Required(ErrorMessage = "Head of household full name is required.")]
    [StringLength(200, ErrorMessage = "Full name cannot exceed 200 characters.")]
    public required string HeadFullName { get; set; }

    [Required(ErrorMessage = "Address is required.")]
    [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters.")]
    public required string Address { get; set; }

    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Please provide a valid phone number.")]
    [StringLength(50, ErrorMessage = "Phone number cannot exceed 50 characters.")]
    public required string Phone { get; set; }

    [Required(ErrorMessage = "Governorate is required.")]
    [StringLength(100, ErrorMessage = "Governorate cannot exceed 100 characters.")]
    public required string Governorate { get; set; }

    [MinLength(1, ErrorMessage = "At least one family member is required.")]
    public List<CreateFamilyMemberRequest> Members { get; set; } = [];
}
