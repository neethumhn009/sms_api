using Azure;
using DocumentFormat.OpenXml.Presentation;
using Humanizer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Utilities.Collections;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ParentStudentDTO;
using SMSystem.Entity.ModelDTO.StudentDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class ParentStudentRepository : IParentStudent
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;

        public ParentStudentRepository(ApplicationDbContext context, UserManager<Applicationuser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public async Task<Parent> GetParent(int Id)
        {

            var parent = await _context.ParentStudents.FirstOrDefaultAsync(p => p.StudentId == Id);
            if (parent == null) return null;
            var parentUser = await _userManager.FindByIdAsync(parent.ParentId) as Parent;
            if (parentUser == null) return null;
            return parentUser;
        }

        public async Task<Parent> GetLoginParent(int Id)
        {
            var parentStudent = await _context.ParentStudents
                .Where(ps => ps.StudentId == Id)
                .Select(ps => ps.ParentId)
                .ToListAsync();

            foreach (var parentId in parentStudent)
            {
                var parentUser = await _userManager.FindByIdAsync(parentId) as Parent;
                if (parentUser != null && parentUser.isParentLoginRequired == true)
                {
                    return parentUser;
                }
            }

            return null;
        }

        public async Task<List<GetStudentParentDto>> GetParents(int studentId)
        {

            var parentEntries = await _context.ParentStudents
            .Where(ps => ps.StudentId == studentId)
            .Select(ps => ps.Parent)
            .ToListAsync();

            var results = new List<GetStudentParentDto>();

            foreach (var parent in parentEntries)
            {
                // Always add as parent if relationship is Father or Mother
                if (parent.Relationship == RelationShip.Father || parent.Relationship == RelationShip.Mother)
                {
                    results.Add(new GetStudentParentDto
                    {
                        Id = parent.Id,
                        FirstName = parent.FirstName,
                        LastName = parent.LastName,
                        PhoneNumber = parent.PhoneNumber,
                        Email = parent.Email,
                        Qualification = parent.Qualification,
                        Profession = parent.Profession,
                        isParentLoginRequired = parent.isParentLoginRequired,
                        RelationShip = parent.Relationship,
                        Adharcard=parent.AadhaarCard,
                        annualincome=parent. AnnualIncome,
                        GuardianType = null,    
                        GuardianRelation = null
                    });
                }

                // Add guardian entry if GuardianType is set
                if (parent.GuardianType != null)
                {
                    // For Father/Mother as guardian, add second entry
                    results.Add(new GetStudentParentDto
                    {
                        Id = parent.Id,
                        FirstName = parent.FirstName,
                        LastName = parent.LastName,
                        PhoneNumber = parent.PhoneNumber,
                        Email = parent.Email,
                        Qualification = parent.Qualification,
                        Profession = parent.Profession,
                        isParentLoginRequired = false,
                        RelationShip = null,
                        Adharcard=parent.AadhaarCard,
                        GuardianType = parent.GuardianType,
                        GuardianRelation = parent.relation
                    });
                }

                // Other guardians (Uncle, Aunt, etc.) already handled by GuardianType != null
                // They will appear only once
            }

            return results;
        }




        public async Task<ParentDetailsResponse> PrefetchParentDetailsAsync(string email, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(email))
                return new ParentDetailsResponse();

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return new ParentDetailsResponse();

            var parentStudents = await _context.ParentStudents
                .Include(ps => ps.Student)
                    .ThenInclude(s => s.EmergencyContacts)
                .Include(ps => ps.Student)
                    .ThenInclude(s => s.ParentStudents)
                        .ThenInclude(ps2 => ps2.Parent)
                .Where(ps => ps.ParentId == user.Id)
                .ToListAsync(cancellationToken);

            var parentStudent = parentStudents.FirstOrDefault();
            var student = parentStudent?.Student;
            if (student == null)
                return new ParentDetailsResponse();

            var parentUsers = student.ParentStudents?
                .Where(ps => ps.Parent != null)
                .Select(ps => ps.Parent)
                .ToList() ?? new List<Parent>();

            // Get father and mother by Relationship
            Parent father = parentUsers.FirstOrDefault(p => p.Relationship == RelationShip.Father);
            Parent mother = parentUsers.FirstOrDefault(p => p.Relationship == RelationShip.Mother);

            // Determine guardian:
            // 1. If father/mother has GuardianType same as their role → guardian = that parent
            // 2. Otherwise, pick a separate guardian if exists
            Parent guardian = null;
            if (father != null && father.GuardianType == GuardianType.Father)
                guardian = father;
            else if (mother != null && mother.GuardianType == GuardianType.Mother)
                guardian = mother;
            else
                guardian = parentUsers.FirstOrDefault(p => p.Relationship == RelationShip.Guardian);

            // Build DTO
            var dto = new ParentDetailsResponse
            {
                ParentsInformation = new List<ParentInfoDto>
        {
            new ParentInfoDto
            {
                FatherFirstName = father?.FirstName ?? string.Empty,
                FatherLastName = father?.LastName ?? string.Empty,
                FatherPhoneNumber = father?.PhoneNumber ?? string.Empty,
                FatherEmail = father?.Email ?? string.Empty,
                FatherQualification = father?.Qualification ?? string.Empty,
                FatherProfession = father?.Profession ?? string.Empty,
                FatherAadhaarCardNumber = father?.AadhaarCard ?? string.Empty,
                fatherAnnualincome=father?.AnnualIncome??string.Empty,

                MotherFirstName = mother?.FirstName ?? string.Empty,
                MotherLastName = mother?.LastName ?? string.Empty,
                MotherPhoneNumber = mother?.PhoneNumber ?? string.Empty,
                MotherEmail = mother?.Email ?? string.Empty,
                MotherQualification = mother?.Qualification ?? string.Empty,
                MotherProfession = mother?.Profession ?? string.Empty,
                MotherAadhaarCardNumber = mother?.AadhaarCard ?? string.Empty,
                motherAnnualincome=mother?.AnnualIncome??string.Empty,

                GuardianFirstName = guardian?.FirstName ?? string.Empty,
                GuardianLastName = guardian?.LastName ?? string.Empty,
                GuardianPhoneNumber = guardian?.PhoneNumber ?? string.Empty,
                GuardianEmail = guardian?.Email ?? string.Empty,
                GuardianQualification = guardian?.Qualification ?? string.Empty,
                GuardianProfession = guardian?.Profession ?? string.Empty,
                GuardianAadhaarCardNumber = guardian?.AadhaarCard ?? string.Empty,
                GuardianType=guardian?.GuardianType,
                relation=guardian?.relation??string.Empty
            }
        },
                ContactDetails = new ContactDetailsDto
                {
                    Address = student.Address ?? string.Empty,
                    PINCode = student.PinCode.ToString() ?? string.Empty,
                    Landmark = student.Landmark ?? string.Empty,
                    AlternateMobileNumber = user.AlternatePhoneNumber ?? string.Empty
                },
                EmergencyContact = (student.EmergencyContacts ?? new List<EmergencyContact>())
                    .Where(ec => ec != null)
                    .Select(ec => new EmergencyContactDto
                    {
                        Name = ec.Name ?? string.Empty,
                        Relationship = ec.Relationship ?? string.Empty,
                        Address = ec.Address ?? string.Empty,
                        PhoneNumber = ec.Mobile ?? string.Empty,
                        Email = ec.Email ?? string.Empty
                    })
                    .ToList()
            };

            return dto;
        }

    }
}
