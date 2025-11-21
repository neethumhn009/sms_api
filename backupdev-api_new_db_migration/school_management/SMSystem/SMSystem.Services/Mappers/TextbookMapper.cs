using NuGet.DependencyResolver;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.ModelDTO.TextbookDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class TextbookMapper
    {
        public static GetTextbookDTO ToGetTextbook(this Textbook textbook)
        {
            return new GetTextbookDTO
            {
                TextbookId = textbook.TextbookId,
                TextbookName = textbook.TextbookName,
                Author=textbook.Author,
                ClassId=textbook.ClassId,
                ClassName = textbook.Class?.Name ?? string.Empty,
                DivisionId =textbook.DivisionId,
                DivisionName = textbook.Division?.Name ?? string.Empty,
                SchoolId =textbook.SchoolId,
                Thumbnail=textbook.Thumbnail,
                File=textbook.File,



            };
        }

        public static Textbook ToCreateTextbook(this CreateTextbookDTO textbookDto)
        {
            return new Textbook
            {
                TextbookName = textbookDto.TextbookName,
                Author = textbookDto.Author,
                ClassId = textbookDto.ClassId,
                DivisionId = textbookDto.DivisionId,
                SchoolId = textbookDto.SchoolId,



            };

        }
        public static Textbook ToupdateTextbook(this updatetextbookdto textbookDto)
        {
            return new Textbook
            {
                TextbookName = textbookDto.TextbookName,
                Author = textbookDto.Author,
                ClassId = textbookDto.ClassId,
                DivisionId = textbookDto.DivisionId,
                SchoolId = textbookDto.SchoolId,



            };

        }
    }
}
