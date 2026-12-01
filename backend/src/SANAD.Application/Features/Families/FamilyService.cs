using SANAD.Application.Common;
using SANAD.Domain.Entities;

namespace SANAD.Application.Features.Families;

public sealed class FamilyService(
    IFamilyRepository familyRepository,
    SANAD.Application.Features.Cases.ICaseService caseService,
    IEncryptionService encryptionService) : IFamilyService
{
    public async Task<ApiResponse<FamilyDto>> GetMyFamilyAsync(string userId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ApiResponse<FamilyDto>.Fail("User identifier is required.");
        }

        var family = await familyRepository.GetByBeneficiaryUserIdAsync(userId, includeMembers: true, cancellationToken);
        if (family is null)
        {
            return ApiResponse<FamilyDto>.Fail("No family profile found for this account.");
        }

        return ApiResponse<FamilyDto>.Ok(MapFamilyToDto(family));
    }

    public async Task<ApiResponse<FamilyDto>> GetFamilyByIdAsync(Guid familyId, string userId, bool isStaff, CancellationToken cancellationToken = default)
    {
        var family = await familyRepository.GetByIdAsync(familyId, includeMembers: true, cancellationToken);
        if (family is null)
        {
            return ApiResponse<FamilyDto>.Fail("Family not found.");
        }

        // Beneficiaries can only access their own family profile
        if (!isStaff && family.PrimaryBeneficiaryUserId != userId)
        {
            return ApiResponse<FamilyDto>.Fail("You are not authorized to view this family profile.");
        }

        return ApiResponse<FamilyDto>.Ok(MapFamilyToDto(family));
    }

    public async Task<ApiResponse<FamilyDto>> RegisterFamilyAsync(string userId, CreateFamilyRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ApiResponse<FamilyDto>.Fail("User identifier is required.");
        }

        // Rule DR-14a: Each Beneficiary account owns at most one family
        var alreadyExists = await familyRepository.ExistsByBeneficiaryUserIdAsync(userId, cancellationToken);
        if (alreadyExists)
        {
            return ApiResponse<FamilyDto>.Fail("This account already has a registered family profile.");
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // Check for duplicate National IDs within the request itself
        var requestNationalIds = request.Members.Select(m => m.NationalId.Trim()).ToList();
        if (requestNationalIds.Distinct(StringComparer.OrdinalIgnoreCase).Count() != requestNationalIds.Count)
        {
            return ApiResponse<FamilyDto>.Fail("Duplicate National ID values detected within the submitted members list.");
        }

        // Validate each member against future birth dates and database uniqueness
        var memberEntities = new List<FamilyMember>();
        foreach (var memberReq in request.Members)
        {
            if (memberReq.BirthDate > today)
            {
                return ApiResponse<FamilyDto>.Fail("Member birth date cannot be in the future.");
            }

            var nationalIdHash = encryptionService.HashNationalId(memberReq.NationalId.Trim());
            var isUnique = await familyRepository.IsNationalIdHashUniqueAsync(nationalIdHash, null, cancellationToken);
            if (!isUnique)
            {
                return ApiResponse<FamilyDto>.Fail($"A family member with National ID '{memberReq.NationalId}' is already registered.");
            }

            memberEntities.Add(new FamilyMember
            {
                Id = Guid.NewGuid(),
                FullNameEnc = encryptionService.Encrypt(memberReq.FullName.Trim()),
                NationalIdEnc = encryptionService.Encrypt(memberReq.NationalId.Trim()),
                NationalIdHash = nationalIdHash,
                BirthDate = memberReq.BirthDate,
                Gender = memberReq.Gender.Trim(),
                Relation = memberReq.Relation.Trim(),
                IsProvider = memberReq.IsProvider,
                IsDeleted = false
            });
        }

        var family = new Family
        {
            Id = Guid.NewGuid(),
            PrimaryBeneficiaryUserId = userId,
            HeadFullNameEnc = encryptionService.Encrypt(request.HeadFullName.Trim()),
            AddressEnc = encryptionService.Encrypt(request.Address.Trim()),
            PhoneEnc = encryptionService.Encrypt(request.Phone.Trim()),
            Governorate = request.Governorate.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        foreach (var member in memberEntities)
        {
            member.FamilyId = family.Id;
            family.Members.Add(member);
        }

        await familyRepository.AddAsync(family, cancellationToken);
        await familyRepository.SaveChangesAsync(cancellationToken);

        return ApiResponse<FamilyDto>.Ok(MapFamilyToDto(family));
    }

    public async Task<ApiResponse<FamilyMemberDto>> AddMemberAsync(string userId, AddFamilyMemberRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ApiResponse<FamilyMemberDto>.Fail("User identifier is required.");
        }

        var family = await familyRepository.GetByBeneficiaryUserIdAsync(userId, includeMembers: true, cancellationToken);
        if (family is null)
        {
            return ApiResponse<FamilyMemberDto>.Fail("No family profile found for this account. Register a family first.");
        }

        if (request.BirthDate > DateOnly.FromDateTime(DateTime.UtcNow))
        {
            return ApiResponse<FamilyMemberDto>.Fail("Member birth date cannot be in the future.");
        }

        var nationalIdHash = encryptionService.HashNationalId(request.NationalId.Trim());
        var isUnique = await familyRepository.IsNationalIdHashUniqueAsync(nationalIdHash, null, cancellationToken);
        if (!isUnique)
        {
            return ApiResponse<FamilyMemberDto>.Fail("A family member with this National ID is already registered.");
        }

        var member = new FamilyMember
        {
            Id = Guid.NewGuid(),
            FamilyId = family.Id,
            FullNameEnc = encryptionService.Encrypt(request.FullName.Trim()),
            NationalIdEnc = encryptionService.Encrypt(request.NationalId.Trim()),
            NationalIdHash = nationalIdHash,
            BirthDate = request.BirthDate,
            Gender = request.Gender.Trim(),
            Relation = request.Relation.Trim(),
            IsProvider = request.IsProvider,
            IsDeleted = false
        };

        family.Members.Add(member);
        familyRepository.Update(family);
        await familyRepository.SaveChangesAsync(cancellationToken);

        return ApiResponse<FamilyMemberDto>.Ok(MapMemberToDto(member));
    }

    public async Task<ApiResponse<IReadOnlyList<FamilySummaryDto>>> GetAllFamiliesAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var families = await familyRepository.GetAllActiveAsync(page, pageSize, cancellationToken);

        // Map to lightweight summary — no decryption needed (no PII fields included)
        var summaries = families
            .Select(f => new FamilySummaryDto(
                f.Id,
                f.Governorate,
                f.CreatedAt,
                f.Members.Count,
                IsActive: true))
            .ToList();

        return ApiResponse<IReadOnlyList<FamilySummaryDto>>.Ok(summaries);
    }

    public async Task<ApiResponse<FamilyDto>> DeactivateFamilyAsync(
        Guid familyId,
        string managerUserId,
        DeactivateFamilyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(managerUserId))
        {
            return ApiResponse<FamilyDto>.Fail("Manager user identifier is required.");
        }

        var reason = request.Reason?.Trim();
        if (string.IsNullOrWhiteSpace(reason))
        {
            return ApiResponse<FamilyDto>.Fail("A deactivation reason is required.");
        }

        // Normal query — the global filter already excludes soft-deleted rows,
        // so if this returns null it means the family either never existed or is already inactive.
        var family = await familyRepository.GetByIdAsync(familyId, includeMembers: true, cancellationToken);
        if (family is null)
        {
            return ApiResponse<FamilyDto>.Fail("Family not found or is already deactivated.");
        }

        family.IsDeleted = true;
        family.DeletedAt = DateTime.UtcNow;
        family.DeletedById = managerUserId;
        family.DeactivationReason = reason;

        await caseService.PauseActiveCaseForFamilyAsync(family.Id, managerUserId, reason, cancellationToken);
        familyRepository.Update(family);
        await familyRepository.SaveChangesAsync(cancellationToken);

        return ApiResponse<FamilyDto>.Ok(MapFamilyToDto(family));
    }

    public async Task<ApiResponse<FamilyDto>> ReactivateFamilyAsync(
        Guid familyId,
        string managerUserId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(managerUserId))
        {
            return ApiResponse<FamilyDto>.Fail("Manager user identifier is required.");
        }

        // Must bypass global query filter to find a soft-deleted family
        var family = await familyRepository.GetByIdIncludingDeletedAsync(familyId, includeMembers: true, cancellationToken);
        if (family is null)
        {
            return ApiResponse<FamilyDto>.Fail("Family not found.");
        }

        if (!family.IsDeleted)
        {
            return ApiResponse<FamilyDto>.Fail("This family profile is already active.");
        }

        family.IsDeleted = false;
        family.DeletedAt = null;
        family.DeletedById = null;
        family.DeactivationReason = null;

        await caseService.ResumePausedCaseForFamilyAsync(family.Id, managerUserId, cancellationToken);
        familyRepository.Update(family);
        await familyRepository.SaveChangesAsync(cancellationToken);

        return ApiResponse<FamilyDto>.Ok(MapFamilyToDto(family));
    }

    private FamilyDto MapFamilyToDto(Family family)
    {
        var membersDto = family.Members
            .Select(MapMemberToDto)
            .ToList();

        return new FamilyDto(
            family.Id,
            encryptionService.Decrypt(family.HeadFullNameEnc),
            encryptionService.Decrypt(family.AddressEnc),
            encryptionService.Decrypt(family.PhoneEnc),
            family.Governorate,
            family.CreatedAt,
            membersDto);
    }

    private FamilyMemberDto MapMemberToDto(FamilyMember member)
    {
        return new FamilyMemberDto(
            member.Id,
            member.FamilyId,
            encryptionService.Decrypt(member.FullNameEnc),
            encryptionService.Decrypt(member.NationalIdEnc),
            member.BirthDate,
            member.Gender,
            member.Relation,
            member.IsProvider);
    }
}
