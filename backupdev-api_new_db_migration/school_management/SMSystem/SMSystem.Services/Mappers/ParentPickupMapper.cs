using SMSystem.Entity.ModelDTO.ParentPickupDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class ParentPickupMapper
    {
        public static GetParentPickupDTO ToGetParentPickupDTO(this ParentPickup pickDTO)
        {
            return new GetParentPickupDTO
            {
                ParentPickupId = pickDTO.ParentPickupId,
                Address = pickDTO.Address,
                RouteId = pickDTO.RouteId,
                PickupId = pickDTO.PickupId,
                RouteName = pickDTO.BusRoutes != null ? pickDTO.BusRoutes.RouteName : null,
                PickupPointName = pickDTO.PickupPoint != null ? pickDTO.PickupPoint.BoardingPointName : null,
            };
        }
        public static ParentPickup ToCreateParentPickupDTO(this CreateParentPickup pickup)
        {
            return new ParentPickup
            {
                Address = pickup.Address,
                RouteId = pickup.RouteId,
                PickupId = pickup.PickupId,
            };
        }
    }
}
