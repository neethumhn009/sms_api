using System;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.DeviceRFIDDTO;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Common.Exceptions;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Interfaces.IGenericClient;

namespace SMSystem.Services.Repository
{
    public class DeviceAuthorizationRepository : IDeviceAuthorizationRepository
    {
        private readonly IPythonClientRepository _client;
        private readonly ApplicationDbContext _context;

        public DeviceAuthorizationRepository(IPythonClientRepository client, ApplicationDbContext context)
        {
            _client = client;
            _context = context;
        }

        public async Task<DeviceAuthorizationResponse> DeviceAuthorizationAsync(
        DeviceAuthorizatioRequest request,
        CancellationToken cancellationToken)
        {
            // Input validation
            if (request == null)
            return new DeviceAuthorizationResponse { Errors = "Request cannot be null." };

            if (request.vehicleId <= 0)
            return new DeviceAuthorizationResponse { Errors = "VehicleId is required." };

            if (string.IsNullOrWhiteSpace(request.Action))
            return new DeviceAuthorizationResponse { Errors = "Action is required." };

            if (request.RFIDs == null || !request.RFIDs.Any())
            return new DeviceAuthorizationResponse { Errors = "At least one RFID must be provided." };

            // Fetch device assigned to vehicle
            var deviceId = await _context.DeviceManagement
            .AsNoTracking()
            .Where(d => d.VehicleId == request.vehicleId)
            .Select(d => d.IMEI)
            .FirstOrDefaultAsync(cancellationToken);

            if (string.IsNullOrEmpty(deviceId))
            return new DeviceAuthorizationResponse { Errors = "Selected vehicle has no device assigned." };

            try
            {
            // Command definitions
            var tcpStopCmd = new { action = "stop", service = "tcp.service" };
            var tcpSendStartCmd = new { action = "start", service = "tcp_send.service" };
            var tcpSendStopCmd = new { action = "stop", service = "tcp_send.service" };
            var tcpStartCmd = new { action = "start", service = "tcp.service" };

            // Step 1: Send authorization command
            var apiRequest = new
            {
                vehicleId = request.vehicleId,
                deviceId = deviceId,
                RFIDs = request.RFIDs,
                Action = request.Action
            };

            var result = await _client.PostDataAsync<bool>(ApiConstants.SendCommand, apiRequest);
            if (!result.Success) return new DeviceAuthorizationResponse { Errors = result.Message };

            // Step 2: Stop TCP service
            var tcpStop = await _client.PostDataAsync<bool>(ApiConstants.TCPService, tcpStopCmd);
            if (tcpStop.StatusCode != "OK") return new DeviceAuthorizationResponse { Errors = tcpStop.Message };

            // Step 3: Start TCP_SEND service
            var tcpSendStart = await _client.PostDataAsync<bool>(ApiConstants.TCPService, tcpSendStartCmd);
            if (tcpSendStart.StatusCode != "OK") return new DeviceAuthorizationResponse { Errors = tcpSendStart.Message };

            // Step 4: Stop TCP_SEND
            var tcpSendStop = await _client.PostDataAsync<bool>(ApiConstants.TCPService, tcpSendStopCmd);
            if (tcpSendStop.StatusCode != "OK") return new DeviceAuthorizationResponse { Errors = tcpSendStop.Message };

            // Step 5: Restart TCP
            var tcpStart = await _client.PostDataAsync<bool>(ApiConstants.TCPService, tcpStartCmd);
            if (tcpStart.StatusCode != "OK") return new DeviceAuthorizationResponse { Errors = tcpStart.Message };

            // Update RFID statuses in the database
            var rfidsToUpdate = await _context.DeviceAssignedRFID
                .Where(r => request.RFIDs.Contains(r.StudentRFID.StudentRFIDNumber))
                .ToListAsync(cancellationToken);

            if (rfidsToUpdate.Any())
            {
                foreach (var rfid in rfidsToUpdate)
                {
                rfid.DeviceRFIDStatus = request.Action.Equals("Authorize", StringComparison.OrdinalIgnoreCase) ? DeviceRFIDStatus.Authorize : DeviceRFIDStatus.UnAuthorize;
                }

                _context.DeviceAssignedRFID.UpdateRange(rfidsToUpdate);
                await _context.SaveChangesAsync(cancellationToken);
            }
            return new DeviceAuthorizationResponse
            {
                Message = "Device authorization was successful. Awaiting confirmation from the device."
            };
            }
            catch (OperationCanceledException)
            {
            return new DeviceAuthorizationResponse { Errors = "Operation was cancelled." };
            }
            catch (Exception ex)
            {
            // Ideally log exception
            return new DeviceAuthorizationResponse { Errors = $"Unexpected error: {ex.Message}" };
            }
        }

    }
}