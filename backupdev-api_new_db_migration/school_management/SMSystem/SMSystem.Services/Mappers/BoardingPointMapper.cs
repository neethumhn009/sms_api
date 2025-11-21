using SMSystem.Entity.ModelDTO.BoardingDTO;
using SMSystem.Entity.ModelDTO.PickupPointDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class BoardingPointMapper
    {
        public static GetBoardingPointDTO ToGetBoardingDTO(this BoardingPoint boardingModel)
        {
            return new GetBoardingPointDTO
            {
                BoardingPointId = boardingModel.BoardingPointId,
                SchoolId = boardingModel.SchoolId,
                BoardingPointName = boardingModel.BoardingPointName,
                LocationDescription = boardingModel.LocationDescription,
                State = boardingModel.State,
                District = boardingModel.District,
                Pincode = boardingModel.Pincode,
                GeoMethod = boardingModel.GeoMethod,
                Coordinates = boardingModel.Coordinates
            };
        }

        public static BoardingPoint ToCreateBoardingDTO(this CreateBoardingPointDTO dto)
        {
            return new BoardingPoint
            {
                SchoolId = dto.SchoolId,
                BoardingPointName = dto.BoardingPointName,
                LocationDescription = dto.LocationDescription,
                State = dto.State,
                District = dto.District,
                Pincode = dto.Pincode,
                GeoMethod = dto.GeoMethod,
                Coordinates = dto.Coordinates
            };
        }
    }
}
