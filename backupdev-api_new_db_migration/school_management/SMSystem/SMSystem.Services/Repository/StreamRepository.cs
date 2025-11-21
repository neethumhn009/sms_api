using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.DepartmentDTO;
using SMSystem.Entity.ModelDTO.stageDTO;
using SMSystem.Entity.ModelDTO.StreamDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class StreamRepository:SchoolstreamInterface
    {
        private readonly ApplicationDbContext _context;

        public StreamRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<GetStreamDTO> AddstreamAsync(CreatestreamDTO dto)
        {
            var existingstage = await _context.streamschool
                .FirstOrDefaultAsync(d => d.streamName.ToLower() == dto.streamname.ToLower()
                                       && d.schoolId == dto.SchoolId);

            if (existingstage != null)
            {
                throw new KeyNotFoundException($" {dto.streamname} already exists for this school.");
            }
            var existingstageId = await _context.streamschool
               .FirstOrDefaultAsync(d => d.streamId.ToLower() == dto.streamId.ToLower()
                                      && d.schoolId == dto.SchoolId);

            if (existingstageId != null)
            {
                throw new KeyNotFoundException($" {dto.streamId} StreamId already exists for this school.");
            }
            // Create and save stage
            var st = new StreamSchool
            {
                schoolId = dto.SchoolId,
                streamId = dto.streamId,
                streamName = dto.streamname,
                levelId=dto.AcademicstageId,
            };

            await _context.streamschool.AddAsync(st);
            await _context.SaveChangesAsync();

            // Add academic classes
            // Prepare response
            var result = new GetStreamDTO
            {   Id=st.Id,
                SchoolId = dto.SchoolId,
                StreamId = dto.streamId,
                StreamName = dto.streamname,
                AcademicstageId=dto.AcademicstageId,
                
                  
            };

            return result;
        }
       public async Task<List<GetStreamresponseDTO>> GetAllStreamsAsync(int schoolId)
        {
            var streams = await _context.streamschool
                .Include(s => s.AcademicsStage)
                    .Where(a => a.schoolId == schoolId)
                .Select(streams => new GetStreamresponseDTO
                {
                    Id = streams.Id,
                    StreamCode = streams.streamId,
                    StreamName= streams.streamName,
                    AcademicstageId = streams.levelId,
                    AcademicstageName=streams.AcademicsStage.levelName,
                    SchoolId=streams.schoolId,
                })
                .ToListAsync();

            return streams;
     

    }
        public async Task<GetStreamresponseDTO> GetStreambyId(int Id)
        {
            var stream = await _context.streamschool
               .Include(s => s.AcademicsStage)
               
               .Where(s => s.Id == Id)
               .Select(stream => new GetStreamresponseDTO
               {
                   Id=stream.Id,
                   StreamCode = stream.streamId,

                   StreamName = stream.streamName,
                   AcademicstageId=stream.levelId,
                   AcademicstageName=stream.AcademicsStage.levelName,
                   SchoolId=stream.schoolId
                   
               })
               .FirstOrDefaultAsync(); // You need FirstOrDefaultAsync, not ToListAsync

            return stream;
        }
        public async Task<bool> DeleteStageAsync(int Id)
        {
            var stream = await _context.streamschool
                .Include(s => s.AcademicsStage)
                .FirstOrDefaultAsync(s => s.Id == Id);

            if (stream == null)
                return false;

        
            _context.streamschool.Remove(stream);

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<GetStreamDTO> UpdateStreamAsync(int schoolId, int Id, UpdateStreamDTO dto)
        {
            var stream = await _context.streamschool
                .Include(s => s.AcademicsStage)
                .FirstOrDefaultAsync(s => s.schoolId == schoolId && s.Id == Id);

            if (stream == null)
                throw new KeyNotFoundException("Stream not found.");

            // Duplicate check (excluding current stage)
            var duplicate = await _context.streamschool.FirstOrDefaultAsync(s =>
                s.schoolId == schoolId &&
                s.Id != stream.Id &&
                (s.streamName.ToLower() == dto.streamname.ToLower() || s.streamName.ToLower() == dto.streamname.ToLower())
            );

            if (duplicate != null)
                throw new KeyNotFoundException($" {dto.streamname} already exists for this school.");
            var duplicateCode = await _context.streamschool.FirstOrDefaultAsync(s =>
    s.schoolId == schoolId &&
    s.Id != stream.Id &&
    s.streamId.ToLower() == dto.streamCode.ToLower()
);

            if (duplicateCode != null)
                throw new KeyNotFoundException($" {dto.streamCode} already exists for this school.");

           
            // Update basic properties
            stream.streamName = dto.streamname;
            stream.levelId = dto.academicstageId;
            stream.streamId = dto.streamCode;

            // Save all changes
            await _context.SaveChangesAsync();
            // Re-fetch stage with class details
            var updatedStream = await _context.streamschool
                .Include(s => s.AcademicsStage)
                    
                .FirstOrDefaultAsync(s => s.Id == stream.Id);

            return new GetStreamDTO
            {  Id=updatedStream.Id,
                SchoolId = updatedStream.schoolId,
                StreamId = updatedStream.streamId,
                StreamName = updatedStream.streamName,
                AcademicstageId=updatedStream.levelId
            };
        }
        public async Task<byte[]> GeneratestreamExcelAsync(int schoolId)
        {
            var deplist = await _context.streamschool.
                Where(s => s.schoolId == schoolId).Select(a => new exportstreamDTO
                {
                    streamcode = a.streamId,
                   streamname = a.streamName,
                   Academicstage=a.AcademicsStage.levelName,

                }).ToListAsync();

            return streamExcelHelper.ExportstreamExcel(deplist);
        }
        public static class streamExcelHelper
        {
            public static byte[] ExportstreamExcel(List<exportstreamDTO> streamList)
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Stream Details");

                    // Add headers
                    worksheet.Cells[1, 1].Value = "S.No";
                    worksheet.Cells[1, 2].Value = "Stream Code";
                    worksheet.Cells[1, 3].Value = "Stream Name";
                    worksheet.Cells[1, 4].Value = "Academic Stage";



                    int row = 2;
                    int serial = 1;

                    foreach (var st in streamList)
                    {
                        worksheet.Cells[row, 1].Value = serial; // Serial number
                        worksheet.Cells[row, 2].Value = st.streamcode;
                        worksheet.Cells[row, 3].Value = st.streamname;
                        worksheet.Cells[row, 4].Value = st.Academicstage;
                        using (var headerRange = worksheet.Cells[1, 1, 1, 4]) // Row 1, Col 1 to Row 1, Col 3
                        {
                            headerRange.Style.Font.Bold = true;

                            // optional background
                        }

                        row++;
                        serial++;
                    }

                    // Autofit all columns
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    return package.GetAsByteArray();
                }
            }

        }

        public async Task<List<GetStreamresponseDTO>> GetStreamsByAcademicStageAsync(int academicStageId, int schoolId)
        {
            var streams = await _context.streamschool
                .Include(s => s.AcademicsStage)
                .Where(s => s.levelId == academicStageId && s.schoolId == schoolId)
                .Select(s => new GetStreamresponseDTO
                {
                    Id = s.Id,
                    StreamCode = s.streamId,
                    StreamName = s.streamName,
                    AcademicstageId = s.levelId,
                    AcademicstageName = s.AcademicsStage.levelName,
                    SchoolId = s.schoolId
                })
                .ToListAsync();

            return streams;
        }


    }
}
