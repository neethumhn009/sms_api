using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.Kestrel.Https;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.StaffDTO;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.FileServices;
using System.Drawing;


using OfficeOpenXml;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Charts;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using SMSystem.Entity.Models.Shared;
using System.Text;

namespace SMSystem.Services.Repository
{
    public class StaffRepository : StaffInterface
    {
        private readonly ApplicationDbContext _context;

        private readonly DesignationInterface _designation;
        private readonly IFileService _fileService;


        public StaffRepository(ApplicationDbContext context, DesignationInterface designation, IFileService fileInterface)
        {
            _context = context;

            _designation = designation;
            _fileService = fileInterface;

        }
        public async Task<Staff> CreateStaffAsync(Staff staff)
        {
            var sta = await _designation.GetDesignationByIdAsync(staff.StaffDesignationId);
            if (sta is null)
            {
                return null;
            }
            var emailexist = await _context.Staffs.AnyAsync(c => c.Email == staff.Email && c.SchoolId == staff.SchoolId);
            if (emailexist)
            {

                throw new KeyNotFoundException($" Email already exists .");
            }
            var phoneexist = await _context.Staffs.AnyAsync(c => c.PhoneNumber == staff.PhoneNumber && c.SchoolId == staff.SchoolId);
            if (phoneexist)
            {

                throw new KeyNotFoundException($" PhoneNumber already exists .");
            }
            if (staff.PhoneNumber == staff.AlternatePhoneNumber)
            {

                throw new KeyNotFoundException($" Provided PhoneNumber and AlternatePhoneNumber are same .");
            }
            await _context.Staffs.AddAsync(staff);
            await _context.SaveChangesAsync();
            return staff;
        }
        public async Task<Staff?> GetStaffByIdAsync(int id)
        {
            var staff = await _context.Staffs
                .FirstOrDefaultAsync(c => c.Id == id);

            if (staff == null) return null;

            return staff;

        }
        public async Task<List<Staff>> GetAllStaffsAsync(int schoolId)
        {
            return await _context.Staffs.Where(s => s.SchoolId == schoolId).ToListAsync();
        }

        public async Task<Staff?> UpdateStaffByIdAsync(int id, Staff staff)
        {
            var existingStaff = await _context.Staffs.FirstOrDefaultAsync(s => s.Id == id);
            if (existingStaff is null) return null;
            existingStaff.FirstName = staff.FirstName;
            existingStaff.MiddleName = staff.MiddleName;
            existingStaff.LastName = staff.LastName;
            existingStaff.Email = staff.Email;
            existingStaff.PhoneNumber = staff.PhoneNumber.ToString();
            existingStaff.Address = staff.Address;
            existingStaff.AlternatePhoneNumber = staff.AlternatePhoneNumber;
            existingStaff.DOB = staff.DOB;
            existingStaff.StaffDesignationId = staff.StaffDesignationId;
            existingStaff.State = staff.State;
            existingStaff.City = staff.City;
            existingStaff.ZipCode = staff.ZipCode;
            existingStaff.Gender = staff.Gender;
            existingStaff.JobType = staff.JobType;
            if (!string.IsNullOrWhiteSpace(staff.ProfileImageName))
            {
                existingStaff.ProfileImageName = staff.ProfileImageName;
            }
            if (!string.IsNullOrWhiteSpace(staff.ResumeFileName))
            {
                existingStaff.ResumeFileName = staff.ResumeFileName;
            }
            existingStaff.MaritalStatus = staff.MaritalStatus;
            existingStaff.HighestQualification = staff.HighestQualification;
            existingStaff.DateOfJoin = staff.DateOfJoin;
            await _context.SaveChangesAsync();
            return existingStaff;
        }
        public async Task<Staff?> DeleteStaffByIdAsync(int id)
        {
            var sta = await _context.Staffs.FirstOrDefaultAsync(c => c.Id == id);
            if (sta == null) return null;
            _context.Staffs.Remove(sta);
            await _context.SaveChangesAsync();
            return sta;

        }
        public async Task<int> GetTotalStaffCountAsync(int schoolId)
        {
            return await _context.Staffs
                .Where(s => s.SchoolId == schoolId)
                .CountAsync();
        }
        public async Task<int> GetTotalTeacherCountAsync(int schoolId)
        {
            return await _context.Teacher
                .Where(s => s.SchoolId == schoolId)
                .CountAsync();
        }

        public async Task<(int TotalStaffCount, int TotalTeacherCount)> GetTotalStaffAndTeacherCountAsync(int schoolId)
        {
            // Teaching staff: users with TEACHER_ACADEMIC_ADMIN role
            var teachingStaffQuery =
                from userRole in _context.UserRoles
                join role in _context.Roles on userRole.RoleId equals role.Id
                join user in _context.Users on userRole.UserId equals user.Id
                where role.NormalizedName == "TEACHER_ACADEMIC_ADMIN"
                      && user.SchoolId == schoolId
                      && !user.IsDeleted
                      && user.Status == UserStatus.Active
                select user.Id;

            // Non-teaching staff: active users without teacher/parent roles
            var nonTeachingStaffQuery =
                from user in _context.Users
                where user.SchoolId == schoolId
                      && !user.IsDeleted
                      && user.Status == UserStatus.Active
                      && !_context.UserRoles
                          .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.NormalizedName })
                          .Where(x => x.UserId == user.Id &&
                                     (x.NormalizedName == "TEACHER_ACADEMIC_ADMIN" || x.NormalizedName == "PARENT"))
                          .Any()
                select user.Id;

            var teacherCount = await teachingStaffQuery.CountAsync();
            var nonTeachingCount = await nonTeachingStaffQuery.CountAsync();

            // Return correctly labeled values
            return (TotalStaffCount: nonTeachingCount, TotalTeacherCount: teacherCount);
        }
        public async Task<IEnumerable<Staff>> SearchStaffsAsync(StaffSearchDto searchDto)
        {
            var query = _context.Staffs.AsQueryable();

            if (!string.IsNullOrEmpty(searchDto.Name))
            {
                query = query.Where(t => t.FirstName.Contains(searchDto.Name));
            }

            if (!string.IsNullOrEmpty(searchDto.Name))
            {
                query = query.Where(t => t.LastName.Contains(searchDto.Name));
            }

            if (!string.IsNullOrEmpty(searchDto.Designation))
            {
                query = query.Where(t => t.StaffDesignation.Name.Contains(searchDto.Designation));
            }

            if (searchDto.StaffId.HasValue)
            {
                query = query.Where(t => t.StaffDesignationId == searchDto.StaffId.Value);
            }


            if (!string.IsNullOrEmpty(searchDto.MobileNo))
            {
                query = query.Where(t => t.PhoneNumber.Contains(searchDto.MobileNo));
            }

            if (!string.IsNullOrEmpty(searchDto.Email))
            {
                query = query.Where(t => t.Email.Contains(searchDto.Email));
            }

            return await query.ToListAsync();
        }

        private async Task<string> SaveFileWithRetryAsync(IFormFile file, string[] allowedExtensions, string folder, int maxRetries = 3)
        {
            int attempt = 0;
            while (attempt < maxRetries)
            {
                try
                {
                    // Attempt to save the file
                    return await _fileService.SaveFileAsync(file, allowedExtensions, folder);
                }
                catch (IOException ex) when (attempt < maxRetries - 1)
                {
                    // Retry if the file is locked
                    attempt++;
                    await Task.Delay(500); // Wait before retrying
                }
                catch (Exception ex)
                {
                    // Log and rethrow unexpected errors
                    Console.WriteLine($"Error occurred while saving the file: {ex.Message}");
                    throw;
                }
            }

            throw new IOException("File could not be saved after multiple attempts.");
        }

        public async Task<string> HandleworkExpericeneSave(IFormFile file, Staff staff)
        {

            var allowedExtensions = new Dictionary<string[], string>
            {
                { new[] { ".pdf", ".doc", ".docx" }, "Resume" }
            };

            string experienceFolder = $"experience/{staff.FirstName + staff.LastName}";
            var resumeTask = file != null
                ? SaveFileWithRetryAsync(file, allowedExtensions.Keys.Last(), experienceFolder)
                : Task.FromResult<string>(null);

            var resumeTaskResult = await resumeTask;
            return resumeTaskResult;
        }
        public async Task<List<StaffWorkexperience>> GetStaffWorkExperienceByStaffIdAsync(int staffId)
        {
            return await _context.StaffWorkexperiences
                .Include(s => s.Staff)
                  .ThenInclude(staff => staff.StaffDesignation)
                .Where(s => s.UserId == staffId)
                .OrderByDescending(s => s.StartDate) // Order by StartDate (latest first)
                .ToListAsync();
        }

        public async Task<Staffworkhistory> CreateStaffwork(Staffworkhistory staff)
        {
            await _context.Staffworkhistory.AddAsync(staff);
            await _context.SaveChangesAsync();
            return staff;
        }
        public static class ExcelHelper
        {
            private static readonly Dictionary<int, string> JobTypeMap = new()
    {
        {0, "FullTime"},
        {1, "PartTime"},
        {2, "Guest"},
        {3, "Substitute"},
        {4, "Adjunct"},
        {5, "Contract"},
        {6, "Temporary"},
        {7, "Online"}
    };

            public static byte[] ExportToExcel(List<StaffExportDto> staffList)
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Staff Details");

                    // Add headers
                    worksheet.Cells[1, 1].Value = "S.No";
                    worksheet.Cells[1, 2].Value = "First Name";
                    worksheet.Cells[1, 3].Value = "Middle Name";
                    worksheet.Cells[1, 4].Value = "Last Name";
                    worksheet.Cells[1, 5].Value = "Email";
                    worksheet.Cells[1, 6].Value = "Phone Number";
                    worksheet.Cells[1, 7].Value = "Gender";
                    worksheet.Cells[1, 8].Value = "DOB";
                    worksheet.Cells[1, 9].Value = "Date Of Join";
                    worksheet.Cells[1, 10].Value = "Job Type";
                    worksheet.Cells[1, 11].Value = "Address";
                    worksheet.Cells[1, 12].Value = "State";
                    worksheet.Cells[1, 13].Value = "City";
                    worksheet.Cells[1, 14].Value = "Pin Code";
                    worksheet.Cells[1, 15].Value = "MartialStatus";
                    worksheet.Cells[1, 16].Value = "Designation";
                    
                    worksheet.Cells[1, 17].Value = "Work Experience";
                    using (var headerRange = worksheet.Cells[1, 1, 1, 18])
                    {
                        headerRange.Style.Font.Bold = true;
                        //headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        //headerRange.Style.Fill.BackgroundColor.SetColor(Color.LightGray); // optional
                    }

                    int row = 2;
                    int serial = 1;

                    foreach (var staff in staffList)
                    {
                        worksheet.Cells[row, 1].Value = serial; // Serial number
                        worksheet.Cells[row, 2].Value = staff.FirstName;
                        worksheet.Cells[row, 3].Value = staff.MiddleName;
                        worksheet.Cells[row, 4].Value = staff.LastName;
                        worksheet.Cells[row, 5].Value = staff.Email;
                        worksheet.Cells[row, 6].Value = staff.PhoneNumber;
                        worksheet.Cells[row, 7].Value = staff.Gender;
                        worksheet.Cells[row, 8].Value = staff.DOB?.ToString("yyyy-MM-dd");
                        worksheet.Cells[row, 9].Value = staff.DateOfJoin?.ToString("yyyy-MM-dd");
                        //worksheet.Cells[row, 10].Value = staff.JobType != null
                        //    ? System.Text.RegularExpressions.Regex.Replace(staff.JobType.ToString(), "(\\B[A-Z])", " $1")
                        //    : "";
                        if (int.TryParse(staff.JobType, out int jobTypeInt) && JobTypeMap.ContainsKey(jobTypeInt))
                        {
                            worksheet.Cells[row, 10].Value = JobTypeMap[jobTypeInt];
                        }
                        else
                        {
                            worksheet.Cells[row, 10].Value = staff.JobType; // fallback
                        }
                        worksheet.Cells[row, 11].Value = staff.Address;
                        worksheet.Cells[row, 12].Value = staff.State;
                        worksheet.Cells[row, 13].Value = staff.City;
                        worksheet.Cells[row, 14].Value = staff.ZipCode;
                        worksheet.Cells[row, 15].Value = staff.MaritalStatus;
                        worksheet.Cells[row, 16].Value = staff.DesignationName;
                        //worksheet.Cells[row, 17].Value = staff.HighestQualification;
                        worksheet.Cells[row, 17].Value = string.Join("; ", staff.WorkExperiences.Select(w =>
                            $"{w.Organization} ({w.FromDate?.ToString("yyyy-MM-dd")} to {w.ToDate?.ToString("yyyy-MM-dd")})"));


                        row++;
                        serial++;
                    }

                    // Autofit all columns
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    return package.GetAsByteArray();
                }
            }
        }
      

        public async Task<byte[]> GenerateStaffExcelAsync(int schoolId)
        {
            var staffList = await _context.Staffs
                .Include(s => s.StaffDesignation)
                .Include(s => s.StaffWorkexperiences)
                .Where(s => s.SchoolId == schoolId)
                .Select(s => new StaffExportDto
                {
                    FirstName = s.FirstName,
                    MiddleName = s.MiddleName,
                    LastName = s.LastName,
                    Email = s.Email,
                    PhoneNumber = s.PhoneNumber,
                    Gender = s.Gender.HasValue ? s.Gender.Value.ToString() : null,
                    DOB = s.DOB,
                    Address = s.Address,
                    City = s.City,
                    State = s.State,
                    ZipCode = s.ZipCode,
                    AlternatePhoneNumber = s.AlternatePhoneNumber,
                    JobType = s.JobType,
                    DateOfJoin = s.DateOfJoin,
                   
                    PreviousWorkAddress = s.PreviousWorkAddress,
                    MaritalStatus = s.MaritalStatus.HasValue ? s.MaritalStatus.Value.ToString() : null,
                    DesignationName = s.StaffDesignation.Name,



                    WorkExperiences = s.StaffWorkexperiences.Select(w => new WorkExperienceDto
                    {
                        Organization = w.Institute,
                        FromDate = w.StartDate,
                        ToDate = w.EndDate,
                    }).ToList()
                }).ToListAsync();

            return ExcelHelper.ExportToExcel(staffList);
        }




        public async Task<byte[]> GenerateStaffImportTemplateAsync(int schoolId)
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("StaffImportTemplate");
            var requiredFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "FirstName", "LastName", "Gender", "DateOfBirth(DD-MM-YYYY)", "JobType",
        "Email", "Mobile", 
        "DateOfJoin(DD-MM-YYYY)", "Designation", "ResumeFile", "ProfileImageName", "MartialStatus","HighestQualification"
    };

            var headers = new List<string>
    {
        "FirstName", "MiddleName", "LastName", "Gender", "DateOfBirth(DD-MM-YYYY)", "JobType",
        "Email", "Mobile", "AlternativeMobile", "Address", "State", "City", "Zipcode",
        "DateOfJoin(DD-MM-YYYY)", "Designation", "ResumeFile(document.pdf)", "ProfileImageName(image.jpeg)", "MartialStatus","Highest Qualification"
    };

            for (int i = 1; i <= 3; i++)
            {
                headers.Add($"WorkExperience{i}_Institute");
                headers.Add($"WorkExperience{i}_FromDate");
                headers.Add($"WorkExperience{i}_ToDate");
                headers.Add($"WorkExperience{i}_ExperienceCertificates");
            }

            for (int i = 0; i < headers.Count; i++)
            {
                var cell = worksheet.Cells[1, i + 1];
                cell.Style.Font.Bold = true;

                if (requiredFields.Contains(headers[i]))
                {
                    cell.RichText.Add(headers[i]);
                    var redStar = cell.RichText.Add(" *");
                    redStar.Color = Color.Red;
                }
                else
                {
                    cell.Value = headers[i];
                }

                worksheet.Column(i + 1).AutoFit();
            }

            // Add sample data
            //worksheet.Cells[2, 1].Value = "John";
            //worksheet.Cells[2, 4].Value = "Male";
            //worksheet.Cells[2, 5].Value = "DD-MM-YYYY;
            //worksheet.Cells[2, 14].Value = DateTime.Today.ToString("yyyy-MM-dd");
            //worksheet.Cells[2, 16].Value = "doc.pdf";
            //worksheet.Cells[2, 17].Value = "image.jpeg";
            //worksheet.Cells[2, 18].Value = "Married";

            int startRow = 2;
            int endRow = 100;

            // ---- Add JobType dropdown (column 6: F) ----
            var jobTypes = Enum.GetNames(typeof(JobType));
            var jobTypeValidation = worksheet.DataValidations.AddListValidation($"F{startRow}:F{endRow}");
            foreach (var jobType in jobTypes)
                jobTypeValidation.Formula.Values.Add(jobType);

            // ---- Add Gender dropdown (column 4: D) ----
            var genders = Enum.GetNames(typeof(Gender));
            var genderValidation = worksheet.DataValidations.AddListValidation($"D{startRow}:D{endRow}");
            foreach (var gender in genders)
                genderValidation.Formula.Values.Add(gender);

            // ---- Add MaritalStatus dropdown (column 18: R) ----
            var statuses = Enum.GetNames(typeof(MaritalStatus));
            var statusValidation = worksheet.DataValidations.AddListValidation($"R{startRow}:R{endRow}");
            foreach (var status in statuses)
                statusValidation.Formula.Values.Add(status);


            // ---- Add Designation dropdown (column 15: O) ----
            //  Designation Dropdown (filtered by schoolId)
           

            var designationList = await _context.Designations
                .Where(d => d.schoolid == schoolId)
                .Select(d => d.Name)
                .Distinct()
                .ToListAsync();
           

            var lookupstaffSheet = package.Workbook.Worksheets.Add("Lookupstaff");
            for (int i = 0; i < designationList.Count; i++)
            {
                lookupstaffSheet.Cells[i + 1, 1].Value = designationList[i];
            }

            var hiddenSheet = package.Workbook.Worksheets.Add("Lookups");
            for (int i = 0; i < designationList.Count; i++)
            {
                hiddenSheet.Cells[i + 1, 1].Value = designationList[i];
            }

            var designationRange = hiddenSheet.Cells[1, 1, designationList.Count, 1];
            var namedRange = package.Workbook.Names.Add("DesignationList", designationRange);
            namedRange.Worksheet.Hidden = eWorkSheetHidden.Hidden;

            var stateCityMap = new Dictionary<string, List<string>>
{
    { "Tamil Nadu", new List<string> {  "Chennai",
    "Coimbatore",
    "Madurai",
    "Tiruchirappalli",
    "Salem",
    "Tirunelveli",
    "Tiruppur",
    "Ranipet",
    "Nagercoil",
    "Thanjavur",
    "Vellore",
    "Kancheepuram",
    "Erode",
    "Tiruvannamalai",
    "Pollachi",
    "Rajapalayam",
    "Sivakasi",
    "Pudukkottai",
    "Neyveli (TS)",
    "Nagapattinam",
    "Viluppuram",
    "Tiruchengode",
    "Vaniyambadi",
    "Theni Allinagaram",
    "Udhagamandalam",
    "Aruppukkottai",
    "Paramakudi",
    "Arakkonam",
    "Virudhachalam",
    "Srivilliputhur",
    "Tindivanam",
    "Virudhunagar",
    "Karur",
    "Valparai",
    "Sankarankovil",
    "Tenkasi",
    "Palani",
    "Pattukkottai",
    "Tirupathur",
    "Ramanathapuram",
    "Udumalaipettai",
    "Gobichettipalayam",
    "Thiruvarur",
    "Thiruvallur",
    "Panruti",
    "Namakkal",
    "Thirumangalam",
    "Vikramasingapuram",
    "Nellikuppam",
    "Rasipuram",
    "Tiruttani",
    "Nandivaram-Guduvancheri",
    "Periyakulam",
    "Pernampattu",
    "Vellakoil",
    "Sivaganga",
    "Vadalur",
    "Rameshwaram",
    "Tiruvethipuram",
    "Perambalur",
    "Usilampatti",
    "Vedaranyam",
    "Sathyamangalam",
    "Puliyankudi",
    "Nanjikottai",
    "Thuraiyur",
    "Sirkali",
    "Tiruchendur",
    "Periyasemur",
    "Sattur",
    "Vandavasi",
    "Tharamangalam",
    "Tirukkoyilur",
    "Oddanchatram",
    "Palladam",
    "Vadakkuvalliyur",
    "Tirukalukundram",
    "Uthamapalayam",
    "Surandai",
    "Sankari",
    "Shenkottai",
    "Vadipatti",
    "Sholingur",
    "Tirupathur",
    "Manachanallur",
    "Viswanatham",
    "Polur",
    "Panagudi",
    "Uthiramerur",
    "Thiruthuraipoondi",
    "Pallapatti",
    "Ponneri",
    "Lalgudi",
    "Natham",
    "Unnamalaikadai",
    "P.N.Patti",
    "Tharangambadi",
    "Tittakudi",
    "Pacode",
    "O' Valley",
    "Suriyampalayam",
    "Sholavandan",
    "Thammampatti",
    "Namagiripettai",
    "Peravurani",
    "Parangipettai",
    "Pudupattinam",
    "Pallikonda",
    "Sivagiri",
    "Punjaipugalur",
    "Padmanabhapuram",
    "Thirupuvanam" } },
    { "Kerala", new List<string> {  "Thiruvananthapuram",
    "Kozhikode",
    "Kochi",
    "Kollam",
    "Thrissur",
    "Kannur",
    "Alappuzha",
    "Kottayam",
    "Palakkad",
    "Manjeri",
    "Thalassery",
    "Thrippunithura",
    "Ponnani",
    "Vatakara",
    "Kanhangad",
    "Payyanur",
    "Koyilandy",
    "Parappanangadi",
    "Kalamassery",
    "Kodungallur",
    "Neyyattinkara",
    "Tanur",
    "Kayamkulam",
    "Malappuram",
    "Guruvayur",
    "Thrikkakkara",
    "Irinjalakuda",
    "Wadakkancherry",
    "Nedumangad",
    "Kondotty",
    "Tirurangadi",
    "Tirur",
    "Panoor",
    "Kasaragod",
    "Feroke",
    "Kunnamkulam",
    "Ottappalam",
    "Thiruvalla",
    "Thodupuzha",
    "Perinthalmanna",
    "Karunagappalli",
    "Chalakudy",
    "Payyoli",
    "Koduvally",
    "Mananthavady",
    "Changanassery",
    "Mattanur",
    "Punalur",
    "Nilambur",
    "Cherthala",
    "Sultan Bathery",
    "Maradu",
    "Kottakkal",
    "Taliparamba",
    "Shornur",
    "Pandalam",
    "Kattappana",
    "Cherpulassery",
    "Mukkam",
    "Iritty",
    "Valanchery",
    "Varkala",
    "Nileshwaram",
    "Chavakkad",
    "Kothamangalam",
    "Pathanamthitta",
    "Attingal",
    "Paravur",
    "Ramanattukara",
    "Mannarkkad",
    "Erattupetta",
    "Sreekandapuram",
    "Angamaly",
    "Chittur-Thathamangalam",
    "Kalpetta",
    "North Paravur",
    "Haripad",
    "Muvattupuzha",
    "Kottarakara",
    "Kuthuparamba",
    "Adoor",
    "Pattambi",
    "Anthoor",
    "Perumbavoor",
    "Piravom",
    "Ettumanoor",
    "Mavelikkara",
    "Eloor",
    "Chengannur",
    "Vaikom",
    "Aluva",
    "Pala",
    "Koothattukulam" } },
    { "Karnataka", new List<string> {
    "Bengaluru",
    "Hubli-Dharwad",
    "Belagavi",
    "Mangaluru",
    "Davanagere",
    "Ballari",
    "Mysore",
    "Tumkur",
    "Shivamogga",
    "Raayachuru",
    "Robertson Pet",
    "Kolar",
    "Mandya",
    "Udupi",
    "Chikkamagaluru",
    "Karwar",
    "Ranebennuru",
    "Ranibennur",
    "Ramanagaram",
    "Gokak",
    "Yadgir",
    "Rabkavi Banhatti",
    "Shahabad",
    "Sirsi",
    "Sindhnur",
    "Tiptur",
    "Arsikere",
    "Nanjangud",
    "Sagara",
    "Sira",
    "Puttur",
    "Athni",
    "Mulbagal",
    "Surapura",
    "Siruguppa",
    "Mudhol",
    "Sidlaghatta",
    "Shahpur",
    "Saundatti-Yellamma",
    "Wadi",
    "Manvi",
    "Nelamangala",
    "Lakshmeshwar",
    "Ramdurg",
    "Nargund",
    "Tarikere",
    "Malavalli",
    "Savanur",
    "Lingsugur",
    "Vijayapura",
    "Sankeshwara",
    "Madikeri",
    "Talikota",
    "Sedam",
    "Shikaripur",
    "Mahalingapura",
    "Mudalagi",
    "Muddebihal",
    "Pavagada",
    "Malur",
    "Sindhagi",
    "Sanduru",
    "Afzalpur",
    "Maddur",
    "Madhugiri",
    "Tekkalakote",
    "Terdal",
    "Mudabidri",
    "Magadi",
    "Navalgund",
    "Shiggaon",
    "Shrirangapattana",
    "Sindagi",
    "Sakaleshapura",
    "Srinivaspur",
    "Ron",
    "Mundargi",
    "Sadalagi",
    "Piriyapatna",
    "Adyar"
  } },
    { "Maharashtra", new List<string> {"Mumbai",
    "Pune",
    "Nagpur",
    "Thane",
    "Nashik",
    "Kalyan-Dombivali",
    "Vasai-Virar",
    "Solapur",
    "Mira-Bhayandar",
    "Bhiwandi",
    "Amravati",
    "Nanded-Waghala",
    "Sangli",
    "Malegaon",
    "Akola",
    "Latur",
    "Dhule",
    "Ahmednagar",
    "Ichalkaranji",
    "Parbhani",
    "Panvel",
    "Yavatmal",
    "Achalpur",
    "Osmanabad",
    "Nandurbar",
    "Satara",
    "Wardha",
    "Udgir",
    "Aurangabad",
    "Amalner",
    "Akot",
    "Pandharpur",
    "Shrirampur",
    "Parli",
    "Washim",
    "Ambejogai",
    "Manmad",
    "Ratnagiri",
    "Uran Islampur",
    "Pusad",
    "Sangamner",
    "Shirpur-Warwade",
    "Malkapur",
    "Wani",
    "Lonavla",
    "Talegaon Dabhade",
    "Anjangaon",
    "Umred",
    "Palghar",
    "Shegaon",
    "Ozar",
    "Phaltan",
    "Yevla",
    "Shahade",
    "Vita",
    "Umarkhed",
    "Warora",
    "Pachora",
    "Tumsar",
    "Manjlegaon",
    "Sillod",
    "Arvi",
    "Nandura",
    "Vaijapur",
    "Wadgaon Road",
    "Sailu",
    "Murtijapur",
    "Tasgaon",
    "Mehkar",
    "Yawal",
    "Pulgaon",
    "Nilanga",
    "Wai",
    "Umarga",
    "Paithan",
    "Rahuri",
    "Nawapur",
    "Tuljapur",
    "Morshi",
    "Purna",
    "Satana",
    "Pathri",
    "Sinnar",
    "Uchgaon",
    "Uran",
    "Pen",
    "Karjat",
    "Manwath",
    "Partur",
    "Sangole",
    "Mangrulpir",
    "Risod",
    "Shirur",
    "Savner",
    "Sasvad",
    "Pandharkaoda",
    "Talode",
    "Shrigonda",
    "Shirdi",
    "Raver",
    "Mukhed",
    "Rajura",
    "Vadgaon Kasba",
    "Tirora",
    "Mahad",
    "Lonar",
    "Sawantwadi",
    "Pathardi",
    "Pauni",
    "Ramtek",
    "Mul",
    "Soyagaon",
    "Mangalvedhe",
    "Narkhed",
    "Shendurjana",
    "Patur",
    "Mhaswad",
    "Loha",
    "Nandgaon",
    "Warud" } },
    { "Delhi", new List<string> { "Delhi", "New Delhi" } },
                {"Goa",new List<string> { "Marmagao", "Panaji", "Margao", "Mapusa" } },
                {  "Andaman and Nicobar Islands",new List<string>{"Port Blair"} },
                {"Haryana" ,new List<string>{ "Faridabad",
    "Gurgaon",
    "Hisar",
    "Rohtak",
    "Panipat",
    "Karnal",
    "Sonipat",
    "Yamunanagar",
    "Panchkula",
    "Bhiwani",
    "Bahadurgarh",
    "Jind",
    "Sirsa",
    "Thanesar",
    "Kaithal",
    "Palwal",
    "Rewari",
    "Hansi",
    "Narnaul",
    "Fatehabad",
    "Gohana",
    "Tohana",
    "Narwana",
    "Mandi Dabwali",
    "Charkhi Dadri",
    "Shahbad",
    "Pehowa",
    "Samalkha",
    "Pinjore",
    "Ladwa",
    "Sohna",
    "Safidon",
    "Taraori",
    "Mahendragarh",
    "Ratia",
    "Rania","Sarsod"}},
                {  "Madhya Pradesh",new List<string>{ "Indore",
    "Bhopal",
    "Jabalpur",
    "Gwalior",
    "Ujjain",
    "Sagar",
    "Ratlam",
    "Satna",
    "Murwara (Katni)",
    "Morena",
    "Singrauli",
    "Rewa",
    "Vidisha",
    "Ganjbasoda",
    "Shivpuri",
    "Mandsaur",
    "Neemuch",
    "Nagda",
    "Itarsi",
    "Sarni",
    "Sehore",
    "Mhow Cantonment",
    "Seoni",
    "Balaghat",
    "Ashok Nagar",
    "Tikamgarh",
    "Shahdol",
    "Pithampur",
    "Alirajpur",
    "Mandla",
    "Sheopur",
    "Shajapur",
    "Panna",
    "Raghogarh-Vijaypur",
    "Sendhwa",
    "Sidhi",
    "Pipariya",
    "Shujalpur",
    "Sironj",
    "Pandhurna",
    "Nowgong",
    "Mandideep",
    "Sihora",
    "Raisen",
    "Lahar",
    "Maihar",
    "Sanawad",
    "Sabalgarh",
    "Umaria",
    "Porsa",
    "Narsinghgarh",
    "Malaj Khand",
    "Sarangpur",
    "Mundi",
    "Nepanagar",
    "Pasan",
    "Mahidpur",
    "Seoni-Malwa",
    "Rehli",
    "Manawar",
    "Rahatgarh",
    "Panagar",
    "Wara Seoni",
    "Tarana",
    "Sausar",
    "Rajgarh",
    "Niwari",
    "Mauganj",
    "Manasa",
    "Nainpur",
    "Prithvipur",
    "Sohagpur",
    "Nowrozabad (Khodargama)",
    "Shamgarh",
    "Maharajpur",
    "Multai",
    "Pali",
    "Pachore",
    "Rau",
    "Mhowgaon",
    "Vijaypur",
    "Narsinghgarh"} },
                {"Jharkhand",new List<string>{"Dhanbad",
    "Ranchi",
    "Jamshedpur",
    "Bokaro Steel City",
    "Deoghar",
    "Phusro",
    "Adityapur",
    "Hazaribag",
    "Giridih",
    "Ramgarh",
    "Jhumri Tilaiya",
    "Saunda",
    "Sahibganj",
    "Medininagar (Daltonganj)",
    "Chaibasa",
    "Chatra",
    "Gumia",
    "Dumka",
    "Madhupur",
    "Chirkunda",
    "Pakaur",
    "Simdega",
    "Musabani",
    "Mihijam",
    "Patratu",
    "Lohardaga",
    "Tenu dam-cum-Kathhara"
} },{"Mizoram",new List<string>{"Aizawl", "Lunglei", "Saiha"}},
                {"Nagaland",new List<string>{"Dimapur",
    "Kohima",
    "Zunheboto",
    "Tuensang",
    "Wokha",
    "Mokokchung"} },
                {"Himachal Pradesh",new List<string>{"Shimla",
    "Mandi",
    "Solan",
    "Nahan",
    "Sundarnagar",
    "Palampur",
    "Kullu"} },
                {  "Tripura",new List<string>{"Agartala",
    "Udaipur",
    "Dharmanagar",
    "Pratapgarh",
    "Kailasahar",
    "Belonia",
    "Khowai"} },
                { "Andhra Pradesh",new List<string>{ "Visakhapatnam",
    "Vijayawada",
    "Guntur",
    "Nellore",
    "Kurnool",
    "Rajahmundry",
    "Kakinada",
    "Tirupati",
    "Anantapur",
    "Kadapa",
    "Vizianagaram",
    "Eluru",
    "Ongole",
    "Nandyal",
    "Machilipatnam",
    "Adoni",
    "Tenali",
    "Chittoor",
    "Hindupur",
    "Proddatur",
    "Bhimavaram",
    "Madanapalle",
    "Guntakal",
    "Dharmavaram",
    "Gudivada",
    "Srikakulam",
    "Narasaraopet",
    "Rajampet",
    "Tadpatri",
    "Tadepalligudem",
    "Chilakaluripet",
    "Yemmiganur",
    "Kadiri",
    "Chirala",
    "Anakapalle",
    "Kavali",
    "Palacole",
    "Sullurpeta",
    "Tanuku",
    "Rayachoti",
    "Srikalahasti",
    "Bapatla",
    "Naidupet",
    "Nagari",
    "Gudur",
    "Vinukonda",
    "Narasapuram",
    "Nuzvid",
    "Markapur",
    "Ponnur",
    "Kandukur",
    "Bobbili",
    "Rayadurg",
    "Samalkot",
    "Jaggaiahpet",
    "Tuni",
    "Amalapuram",
    "Bheemunipatnam",
    "Venkatagiri",
    "Sattenapalle",
    "Pithapuram",
    "Palasa Kasibugga",
    "Parvathipuram",
    "Macherla",
    "Gooty",
    "Salur",
    "Mandapeta",
    "Jammalamadugu",
    "Peddapuram",
    "Punganur",
    "Nidadavole",
    "Repalle",
    "Ramachandrapuram",
    "Kovvur",
    "Tiruvuru",
    "Uravakonda",
    "Narsipatnam",
    "Yerraguntla",
    "Pedana",
    "Puttur",
    "Renigunta",
    "Rajam",
    "Srisailam Project (Right Flank Colony) Township" } },
                { "Punjab",new List<string>{
    "Ludhiana",
    "Patiala",
    "Amritsar",
    "Jalandhar",
    "Bathinda",
    "Pathankot",
    "Hoshiarpur",
    "Batala",
    "Moga",
    "Malerkotla",
    "Khanna",
    "Mohali",
    "Barnala",
    "Firozpur",
    "Phagwara",
    "Kapurthala",
    "Zirakpur",
    "Kot Kapura",
    "Faridkot",
    "Muktsar",
    "Rajpura",
    "Sangrur",
    "Fazilka",
    "Gurdaspur",
    "Kharar",
    "Gobindgarh",
    "Mansa",
    "Malout",
    "Nabha",
    "Tarn Taran",
    "Jagraon",
    "Sunam",
    "Dhuri",
    "Firozpur Cantt.",
    "Sirhind Fatehgarh Sahib",
    "Rupnagar",
    "Jalandhar Cantt.",
    "Samana",
    "Nawanshahr",
    "Rampura Phul",
    "Nangal",
    "Nakodar",
    "Zira",
    "Patti",
    "Raikot",
    "Longowal",
    "Urmar Tanda",
    "Morinda, India",
    "Phillaur",
    "Pattran",
    "Qadian",
    "Sujanpur",
    "Mukerian",
    "Talwara"
 } },{ "Chandigarh",new List<string>{"Chandigarh"}},
                {"Rajasthan",new List<string>{"Jaipur",
    "Jodhpur",
    "Bikaner",
    "Udaipur",
    "Ajmer",
    "Bhilwara",
    "Alwar",
    "Bharatpur",
    "Pali",
    "Barmer",
    "Sikar",
    "Tonk",
    "Sadulpur",
    "Sawai Madhopur",
    "Nagaur",
    "Makrana",
    "Sujangarh",
    "Sardarshahar",
    "Ladnu",
    "Ratangarh",
    "Nokha",
    "Nimbahera",
    "Suratgarh",
    "Rajsamand",
    "Lachhmangarh",
    "Rajgarh (Churu)",
    "Nasirabad",
    "Nohar",
    "Phalodi",
    "Nathdwara",
    "Pilani",
    "Merta City",
    "Sojat",
    "Neem-Ka-Thana",
    "Sirohi",
    "Pratapgarh",
    "Rawatbhata",
    "Sangaria",
    "Lalsot",
    "Pilibanga",
    "Pipar City",
    "Taranagar",
    "Vijainagar, Ajmer",
    "Sumerpur",
    "Sagwara",
    "Ramganj Mandi",
    "Lakheri",
    "Udaipurwati",
    "Losal",
    "Sri Madhopur",
    "Ramngarh",
    "Rawatsar",
    "Rajakhera",
    "Shahpura",
    "Shahpura",
    "Raisinghnagar",
    "Malpura",
    "Nadbai",
    "Sanchore",
    "Nagar",
    "Rajgarh (Alwar)",
    "Sheoganj",
    "Sadri",
    "Todaraisingh",
    "Todabhim",
    "Reengus",
    "Rajaldesar",
    "Sadulshahar",
    "Sambhar",
    "Prantij",
    "Mount Abu",
    "Mangrol",
    "Phulera",
    "Mandawa",
    "Pindwara",
    "Mandalgarh",
    "Takhatgarh"} },
                {"Assam",new List<string>{"Guwahati",
    "Silchar",
    "Dibrugarh",
    "Nagaon",
    "Tinsukia",
    "Jorhat",
    "Bongaigaon City",
    "Dhubri",
    "Diphu",
    "North Lakhimpur",
    "Tezpur",
    "Karimganj",
    "Sibsagar",
    "Goalpara",
    "Barpeta",
    "Lanka",
    "Lumding",
    "Mankachar",
    "Nalbari",
    "Rangia",
    "Margherita",
    "Mangaldoi",
    "Silapathar",
    "Mariani",
    "Marigaon"} },
                {
  "Odisha",new List<string>{"Bhubaneswar",
    "Cuttack",
    "Raurkela",
    "Brahmapur",
    "Sambalpur",
    "Puri",
    "Baleshwar Town",
    "Baripada Town",
    "Bhadrak",
    "Balangir",
    "Jharsuguda",
    "Bargarh",
    "Paradip",
    "Bhawanipatna",
    "Dhenkanal",
    "Barbil",
    "Kendujhar",
    "Sunabeda",
    "Rayagada",
    "Jatani",
    "Byasanagar",
    "Kendrapara",
    "Rajagangapur",
    "Parlakhemundi",
    "Talcher",
    "Sundargarh",
    "Phulabani",
    "Pattamundai",
    "Titlagarh",
    "Nabarangapur",
    "Soro",
    "Malkangiri",
    "Rairangpur",
    "Tarbha"} },
                {"Chhattisgarh",new List<string>{
    "Raipur",
    "Bhilai Nagar",
    "Korba",
    "Bilaspur",
    "Durg",
    "Rajnandgaon",
    "Jagdalpur",
    "Raigarh",
    "Ambikapur",
    "Mahasamund",
    "Dhamtari",
    "Chirmiri",
    "Bhatapara",
    "Dalli-Rajhara",
    "Naila Janjgir",
    "Tilda Newra",
    "Mungeli",
    "Manendragarh",
    "Sakti"
 } },
                {"Jammu and Kashmir",new List<string>{"Srinagar",
    "Jammu",
    "Baramula",
    "Anantnag",
    "Sopore",
    "KathUrban Agglomeration",
    "Rajauri",
    "Punch",
    "Udhampur"} },{"Manipur",new List<string>{"Imphal", "Thoubal", "Lilong", "Mayang Imphal"}},{"Dadra and Nagar Haveli",new List<string>{"Silvassa"}},
                {"Puducherry",new List<string>{ "Pondicherry", "Karaikal", "Yanam", "Mahe" } },
                { "Uttarakhand",new List<string>{"Dehradun",
    "Hardwar",
    "Haldwani-cum-Kathgodam",
    "Srinagar",
    "Kashipur",
    "Roorkee",
    "Rudrapur",
    "Rishikesh",
    "Ramnagar",
    "Pithoragarh",
    "Manglaur",
    "Nainital",
    "Mussoorie",
    "Tehri",
    "Pauri",
    "Nagla",
    "Sitarganj",
    "Bageshwar" } },
                {"Uttar Pradesh",new List<string>{"Lucknow",
    "Kanpur",
    "Firozabad",
    "Agra",
    "Meerut",
    "Varanasi",
    "Allahabad",
    "Amroha",
    "Moradabad",
    "Aligarh",
    "Saharanpur",
    "Noida",
    "Loni",
    "Jhansi",
    "Shahjahanpur",
    "Rampur",
    "Modinagar",
    "Hapur",
    "Etawah",
    "Sambhal",
    "Orai",
    "Bahraich",
    "Unnao",
    "Rae Bareli",
    "Lakhimpur",
    "Sitapur",
    "Lalitpur",
    "Pilibhit",
    "Chandausi",
    "Hardoi ",
    "Azamgarh",
    "Khair",
    "Sultanpur",
    "Tanda",
    "Nagina",
    "Shamli",
    "Najibabad",
    "Shikohabad",
    "Sikandrabad",
    "Shahabad, Hardoi",
    "Pilkhuwa",
    "Renukoot",
    "Vrindavan",
    "Ujhani",
    "Laharpur",
    "Tilhar",
    "Sahaswan",
    "Rath",
    "Sherkot",
    "Kalpi",
    "Tundla",
    "Sandila",
    "Nanpara",
    "Sardhana",
    "Nehtaur",
    "Seohara",
    "Padrauna",
    "Mathura",
    "Thakurdwara",
    "Nawabganj",
    "Siana",
    "Noorpur",
    "Sikandra Rao",
    "Puranpur",
    "Rudauli",
    "Thana Bhawan",
    "Palia Kalan",
    "Zaidpur",
    "Nautanwa",
    "Zamania",
    "Shikarpur, Bulandshahr",
    "Naugawan Sadat",
    "Fatehpur Sikri",
    "Shahabad, Rampur",
    "Robertsganj",
    "Utraula",
    "Sadabad",
    "Rasra",
    "Lar",
    "Lal Gopalganj Nindaura",
    "Sirsaganj",
    "Pihani",
    "Shamsabad, Agra",
    "Rudrapur",
    "Soron",
    "SUrban Agglomerationr",
    "Samdhan",
    "Sahjanwa",
    "Rampur Maniharan",
    "Sumerpur",
    "Shahganj",
    "Tulsipur",
    "Tirwaganj",
    "PurqUrban Agglomerationzi",
    "Shamsabad, Farrukhabad",
    "Warhapur",
    "Powayan",
    "Sandi",
    "Achhnera",
    "Naraura",
    "Nakur",
    "Sahaspur",
    "Safipur",
    "Reoti",
    "Sikanderpur",
    "Saidpur",
    "Sirsi",
    "Purwa",
    "Parasi",
    "Lalganj",
    "Phulpur",
    "Shishgarh",
    "Sahawar",
    "Samthar",
    "Pukhrayan",
    "Obra",
    "Niwai",
    "Mirzapur"
 } },
                { "Bihar",new List<string>{"Patna",
    "Gaya",
    "Bhagalpur",
    "Muzaffarpur",
    "Darbhanga",
    "Arrah",
    "Begusarai",
    "Chhapra",
    "Katihar",
    "Munger",
    "Purnia",
    "Saharsa",
    "Sasaram",
    "Hajipur",
    "Dehri-on-Sone",
    "Bettiah",
    "Motihari",
    "Bagaha",
    "Siwan",
    "Kishanganj",
    "Jamalpur",
    "Buxar",
    "Jehanabad",
    "Aurangabad",
    "Lakhisarai",
    "Nawada",
    "Jamui",
    "Sitamarhi",
    "Araria",
    "Gopalganj",
    "Madhubani",
    "Masaurhi",
    "Samastipur",
    "Mokameh",
    "Supaul",
    "Dumraon",
    "Arwal",
    "Forbesganj",
    "BhabUrban Agglomeration",
    "Narkatiaganj",
    "Naugachhia",
    "Madhepura",
    "Sheikhpura",
    "Sultanganj",
    "Raxaul Bazar",
    "Ramnagar",
    "Mahnar Bazar",
    "Warisaliganj",
    "Revelganj",
    "Rajgir",
    "Sonepur",
    "Sherghati",
    "Sugauli",
    "Makhdumpur",
    "Maner",
    "Rosera",
    "Nokha",
    "Piro",
    "Rafiganj",
    "Marhaura",
    "Mirganj",
    "Lalganj",
    "Murliganj",
    "Motipur",
    "Manihari",
    "Sheohar",
    "Maharajganj",
    "Silao",
    "Barh",
    "Asarganj"} },
                {"Gujarat",new List<string>{"Ahmedabad",
    "Surat",
    "Vadodara",
    "Rajkot",
    "Bhavnagar",
    "Jamnagar",
    "Nadiad",
    "Porbandar",
    "Anand",
    "Morvi",
    "Mahesana",
    "Bharuch",
    "Vapi",
    "Navsari",
    "Veraval",
    "Bhuj",
    "Godhra",
    "Palanpur",
    "Valsad",
    "Patan",
    "Deesa",
    "Amreli",
    "Anjar",
    "Dhoraji",
    "Khambhat",
    "Mahuva",
    "Keshod",
    "Wadhwan",
    "Ankleshwar",
    "Savarkundla",
    "Kadi",
    "Visnagar",
    "Upleta",
    "Una",
    "Sidhpur",
    "Unjha",
    "Mangrol",
    "Viramgam",
    "Modasa",
    "Palitana",
    "Petlad",
    "Kapadvanj",
    "Sihor",
    "Wankaner",
    "Limbdi",
    "Mandvi",
    "Thangadh",
    "Vyara",
    "Padra",
    "Lunawada",
    "Rajpipla",
    "Vapi",
    "Umreth",
    "Sanand",
    "Rajula",
    "Radhanpur",
    "Mahemdabad",
    "Ranavav",
    "Tharad",
    "Mansa",
    "Umbergaon",
    "Talaja",
    "Vadnagar",
    "Manavadar",
    "Salaya",
    "Vijapur",
    "Pardi",
    "Rapar",
    "Songadh",
    "Lathi",
    "Adalaj",
    "Chhapra",
    "Gandhinagar"} },{"Telangana",new List<string>{"Hyderabad",
    "Warangal",
    "Nizamabad",
    "Karimnagar",
    "Ramagundam",
    "Khammam",
    "Mahbubnagar",
    "Mancherial",
    "Adilabad",
    "Suryapet",
    "Jagtial",
    "Miryalaguda",
    "Nirmal",
    "Kamareddy",
    "Kothagudem",
    "Bodhan",
    "Palwancha",
    "Mandamarri",
    "Koratla",
    "Sircilla",
    "Tandur",
    "Siddipet",
    "Wanaparthy",
    "Kagaznagar",
    "Gadwal",
    "Sangareddy",
    "Bellampalle",
    "Bhongir",
    "Vikarabad",
    "Jangaon",
    "Bhadrachalam",
    "Bhainsa",
    "Farooqnagar",
    "Medak",
    "Narayanpet",
    "Sadasivpet",
    "Yellandu",
    "Manuguru",
    "Kyathampalle",
    "Nagarkurnool"}},{"Meghalaya",new List<string>{ "Shillong", "Tura", "Nongstoin" } },
                { "Himachal Praddesh",new List<string>{ "Manali" } },
                {"Arunachal Pradesh",new List<string>{ "Naharlagun", "Pasighat" } },
                {"West Bengal",new List<string>{"Kolkata",
    "Siliguri",
    "Asansol",
    "Raghunathganj",
    "Kharagpur",
    "Naihati",
    "English Bazar",
    "Baharampur",
    "Hugli-Chinsurah",
    "Raiganj",
    "Jalpaiguri",
    "Santipur",
    "Balurghat",
    "Medinipur",
    "Habra",
    "Ranaghat",
    "Bankura",
    "Nabadwip",
    "Darjiling",
    "Purulia",
    "Arambagh",
    "Tamluk",
    "AlipurdUrban Agglomerationr",
    "Suri",
    "Jhargram",
    "Gangarampur",
    "Rampurhat",
    "Kalimpong",
    "Sainthia",
    "Taki",
    "Murshidabad",
    "Memari",
    "Paschim Punropara",
    "Tarakeswar",
    "Sonamukhi",
    "PandUrban Agglomeration",
    "Mainaguri",
    "Malda",
    "Panchla",
    "Raghunathpur",
    "Mathabhanga",
    "Monoharpur",
    "Srirampore",
    "Adra"} },
            };
            int stateCol = 11; // Column B in Lookups
            int cityStartCol = 12; // Start placing city lists from Column C
            int cityCol = cityStartCol;

            // Add States to Lookups sheet
            var states = stateCityMap.Keys.ToList();
            for (int i = 0; i < states.Count; i++)
                lookupstaffSheet.Cells[i + 1, stateCol].Value = states[i];

            // Add named range for states
            package.Workbook.Names.Add("StateList", lookupstaffSheet.Cells[1, stateCol, states.Count, stateCol]);

            // Add City Lists with Named Ranges (one column per state)
            foreach (var kvp in stateCityMap)
            {
                string state = kvp.Key;
                var cities = kvp.Value;
                string validName = MakeValidExcelName(state);

                for (int i = 0; i < cities.Count; i++)
                    lookupstaffSheet.Cells[i + 1, cityCol].Value = cities[i];

                package.Workbook.Names.Add(validName, lookupstaffSheet.Cells[1, cityCol, cities.Count, cityCol]);
                cityCol++;
            }




            //var designationValidation = worksheet.DataValidations.AddListValidation("O2:O100");
            //designationValidation.Formula.ExcelFormula = "DesignationList";
            if (designationList.Any())
            {
                var designationValidation = worksheet.DataValidations.AddListValidation("O2:O100");
                designationValidation.Formula.ExcelFormula = "DesignationList";
            }

            // Apply State dropdown (K= 11)
            var stateValidation = worksheet.DataValidations.AddListValidation($"K{startRow}:K{endRow}");
            stateValidation.Formula.ExcelFormula = "StateList";

            // Apply City dependent dropdown (L = 12)
            for (int row = startRow; row <= endRow; row++)
            {
                var cityValidation = worksheet.DataValidations.AddListValidation($"L{row}");
                cityValidation.Formula.ExcelFormula = $"=INDIRECT(SUBSTITUTE(SUBSTITUTE(K{row},\" \",\"_\"),\"-\",\"_\"))";
            }

            return await Task.FromResult(package.GetAsByteArray());
        }
        private string MakeValidExcelName(string name)
        {
            var sb = new StringBuilder();
            foreach (char c in name)
            {
                if (char.IsLetterOrDigit(c) || c == '_')
                    sb.Append(c);
                else
                    sb.Append('_'); // Replace space or invalid character with underscore
            }

            // Excel names can't start with digits
            if (sb.Length == 0 || char.IsDigit(sb[0]))
                sb.Insert(0, '_');

            return sb.ToString();
        }


        public async Task BulkImportStaffAsync(List<StaffImportDTO> staffList, int schoolId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(); // ✅ Start transaction
            try
            {
                foreach (var dto in staffList)
                {
                    var designation = await _context.Designations
                        .FirstOrDefaultAsync(d => d.Name.ToLower() == dto.DesignationName.ToLower());

                    if (designation == null)
                        throw new Exception($"Designation '{dto.DesignationName}' not found.");
                    //  Convert JobType string to numeric enum value as string
                    string jobTypeString = null;
                    if (!string.IsNullOrWhiteSpace(dto.JobType))
                    {
                        if (Enum.TryParse<JobType>(dto.JobType, true, out var parsedJobType))
                        {
                            jobTypeString = ((int)parsedJobType).ToString(); // convert to "0", "1", etc.
                        }
                        else
                        {
                            throw new Exception($"Invalid JobType '{dto.JobType}'");
                        }
                    }


                    var staff = new Staff
                    {
                        FirstName = dto.FirstName,
                        MiddleName = dto.MiddleName,
                        LastName = dto.LastName,
                        Email = dto.Email,
                        PhoneNumber = dto.PhoneNumber,
                        Gender = Enum.TryParse<Gender>(dto.Gender, true, out var gender) ? gender : null,
                        DOB = dto.DOB,
                        Address = dto.Address,
                        City = dto.City,
                        State = dto.State,
                        ZipCode = dto.ZipCode,
                        AlternatePhoneNumber = dto.AlternatePhoneNumber,
                        JobType = jobTypeString,
                        DateOfJoin = dto.DateOfJoin,
                        MaritalStatus = Enum.TryParse<MaritalStatus>(dto.MaritalStatus, true, out var MaritalStatus) ? MaritalStatus : null,
                        HighestQualification = dto.HighestQualification,
                        SchoolId = schoolId,
                        StaffDesignationId = designation.DesignationId,
                        CreatedDate = DateTime.UtcNow,
                        lastUpdatedDate = DateTime.UtcNow,
                        
                        StaffWorkexperiences = new List<StaffWorkexperience>()
                    };

                    // Save staff first to get the Id
                    _context.Staffs.Add(staff);
                    await _context.SaveChangesAsync(); // Save to get the generated ID

                    // Update Resume path if exists
                    if (!string.IsNullOrEmpty(dto.ResumeFile))
                    {
                        var resumePath = Path.Combine("Uploads", "Resume", dto.FirstName?.Trim(), dto.ResumeFile).Replace("\\", "/");
                        staff.ResumeFileName = resumePath;
                    }
                    if (!string.IsNullOrEmpty(dto.ProfileImageName))
                    {
                        var profilePath = Path.Combine("Uploads", "Profile", dto.FirstName?.Trim(), dto.ProfileImageName).Replace("\\", "/");
                        staff.ProfileImageName = profilePath;
                    }


                    // Work experiences
                    var expFolderName = $"{dto.FirstName?.Trim()}{dto.LastName?.Trim()}".Replace(" ", "");
                    foreach (var we in dto.WorkExperiences)
                    {
                        if (string.IsNullOrWhiteSpace(we.ExperienceFilePath))
                            continue;

                        var expFilePath = Path.Combine("Uploads", "experience", expFolderName, we.ExperienceFilePath).Replace("\\", "/");

                        var work = new StaffWorkexperience
                        {
                            Institute = we.Institute,
                            StartDate = we.StartDate,
                            EndDate = we.EndDate,
                            ExperienceDocumentString = we.ExperienceFilePath,
                            ExperienceFilePath = expFilePath,
                            FileFormat = we.FileFormat,
                            UserId = staff.Id
                        };

                        _context.StaffWorkexperiences.Add(work);
                    }


                    _context.Staffs.Update(staff);
                    await _context.SaveChangesAsync();
                }
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync(); // ❌ Rollback on any failure
                throw; // Rethrow to inform controller
            }
        }
    }
}