using BracketSmasherBackend.Data;
using BracketSmasherBackend.DTOs;
using BracketSmasherBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BracketSmasherBackend.Controllers;

[ApiController]
[Route("api/device")]
public class DeviceController : ControllerBase
{
    private readonly AppDbContext _db;

    public DeviceController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(DeviceRegisterDTO request)
    {
        if (request.PlayerId <= 0)
            return BadRequest("Invalid PlayerId.");

        if (string.IsNullOrWhiteSpace(request.PushToken))
            return BadRequest("Invalid PushToken.");

        var device = await _db.Devices
            .FirstOrDefaultAsync(x => x.PlayerId == request.PlayerId);

        if (device == null)
        {
            device = new Device
            {
                PlayerId = request.PlayerId,
                PushToken = request.PushToken,
                LastNotifiedSetId = null
            };

            _db.Devices.Add(device);
        }
        else
        {
            if (device.PushToken != request.PushToken)
            {
                device.PushToken = request.PushToken;

                // Permite volver a notificar si el usuario cambió de dispositivo
                device.LastNotifiedSetId = null;
            }
        }

        await _db.SaveChangesAsync();

        return Ok();
    }
}