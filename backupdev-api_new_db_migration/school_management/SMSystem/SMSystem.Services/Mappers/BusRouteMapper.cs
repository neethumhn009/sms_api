using SMSystem.Entity.ModelDTO.BusRouteDTO;
using SMSystem.Entity.ModelDTO.vehicleDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class BusRouteMapper
    {

        public static BusRouteGetDTO ToGetBusRouteDTO(this BusRoutes route)
        {


            return new BusRouteGetDTO
            {
                RouteId = route.RouteId,
                RouteNo = route.RouteNo,
                RouteName = route.RouteName,
                DriverId = route.DriverId,
                VehicleId = route.VehicleId,
                CaretakerId = route.CaretakerId,
                CaretakerName = $"{route.Caretaker?.FirstName} {(string.IsNullOrEmpty(route.Caretaker?.MiddleName) ? "" : route.Caretaker.MiddleName + " ")}{route.Caretaker?.LastName}".Trim(),
                RemainingCapacity = route.RemainingCapacity,
                TotalAssignedStudents=route.TotalAssignedStudents,
                DriverName = $"{route.Driver?.FirstName} {(string.IsNullOrEmpty(route.Driver?.MiddleName) ? "" : route.Driver.MiddleName + " ")}{route.Driver?.LastName}".Trim(),
                BusNo = route.VehicleManagement?.vehicleNumber,
                RouteTimings = route.RouteTimings,
                SchoolId = route.schoolId,
                SchoolName = route.School?.SchoolName
            };
        }



    public static BusRoutes ToCreateBusRouteDTO(this BusRouteCreateDTO busRouteDTO)
            {
                return new BusRoutes
                {
                    RouteNo = busRouteDTO.RouteNo,
                    RouteName = busRouteDTO.RouteName,
                    DriverId = busRouteDTO.DriverId,
                    VehicleId = busRouteDTO.VehicleId,
                    RouteTimings = busRouteDTO.RouteTimings,
                    CaretakerId = busRouteDTO.CaretakerId,
                    TotalAssignedStudents = busRouteDTO.TotalAssignedStudents,
                    RemainingCapacity = busRouteDTO.RemainingCapacity,
                    schoolId = busRouteDTO.SchoolId
                };
            }

            public static BusRoutes ToUpdateBusRouteDTO(this BusRouteCreateDTO busRouteDTO, int routeId)
            {
                return new BusRoutes
                {

                    RouteNo = busRouteDTO.RouteNo,
                    RouteName = busRouteDTO.RouteName,
                    DriverId = busRouteDTO.DriverId,
                    VehicleId = busRouteDTO.VehicleId,
                    CaretakerId = busRouteDTO.CaretakerId,
                    RouteTimings = busRouteDTO.RouteTimings,
                    schoolId = busRouteDTO.SchoolId,
                    TotalAssignedStudents = busRouteDTO.TotalAssignedStudents,
                    RemainingCapacity = busRouteDTO.RemainingCapacity
                };
            }
        }
    }

