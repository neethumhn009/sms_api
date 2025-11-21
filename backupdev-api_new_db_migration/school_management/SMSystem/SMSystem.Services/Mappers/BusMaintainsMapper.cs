using SMSystem.Entity.ModelDTO.BusMaintainsDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers;

public static class BusMaintainceMapper
{
    public static BusMaintains ToCreateMaintaince(this CreateBusMaintainsDto modelDto)
    {

        return new BusMaintains
        {
            BusId = modelDto.BusId,
            ServiceTitle = modelDto.ServiceTitle,
            ServiceDate = modelDto.ServiceDate,
            ServiceTime = modelDto.ServiceTime,
            Location = modelDto.Location,   
            Category = modelDto.Category,
            Price = modelDto.Price,
            AcademicYearId = modelDto.AcademicYearId,
        };
    }
    public static BusMaintains ToUpdateMaintaince(this UpdateBusMaintainsDto modelDto)
    {

        return new BusMaintains
        {
            BusId = modelDto.BusId,
            ServiceTitle = modelDto.ServiceTitle,
            ServiceDate = modelDto.ServiceDate,
            ServiceTime = modelDto.ServiceTime,
            Location = modelDto.Location,
            Category = modelDto.Category,
            Price = modelDto.Price,
            AcademicYearId = modelDto.AcademicYearId,
        };
    }
}
