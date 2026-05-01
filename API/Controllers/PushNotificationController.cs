using API.Application.DTOs;
using API.Application.Services;
using API.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class PushNotificationController : ControllerBase
	{
		private readonly DeviceRegistrationService _deviceService;
		private readonly IPushNotificationService _notificationService;

		public PushNotificationController(
			DeviceRegistrationService deviceService,
			IPushNotificationService notificationService)
		{
			_deviceService = deviceService;
			_notificationService = notificationService;
		}

		[HttpPost("register")]
		public async Task<IActionResult> RegisterDevice([FromBody] RegisterDeviceRequest request)
		{
			try
			{
				await _deviceService.RegisterDeviceAsync(request.Email, request.Token);
				return Ok(new { message = "Device registered successfully" });
			}
			catch (ArgumentException ex)
			{
				return BadRequest(new { error = ex.Message });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { error = "Internal server error", details = ex.Message });
			}
		}

		[HttpPost("send")]
		public async Task<IActionResult> SendNotification([FromBody] SendNotificationRequest request)
		{
			try
			{
				await _notificationService.SendNotificationByEmailAsync(
					request.Email, 
					request.Title, 
					request.Body);
				
				return Ok(new { message = "Notification sent successfully" });
			}
			catch (InvalidOperationException ex)
			{
				return NotFound(new { error = ex.Message });
			}
			catch (ArgumentException ex)
			{
				return BadRequest(new { error = ex.Message });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { error = "Internal server error", details = ex.Message });
			}
		}

		[HttpGet("registrations")]
		public async Task<IActionResult> GetRegistrations()
		{
			try
			{
				var registrations = await _deviceService.GetTokenByEmailAsync("");
				return Ok(registrations);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { error = "Internal server error", details = ex.Message });
			}
		}

		// Mantener compatibilidad con el endpoint anterior (deprecated)
		[HttpPost]
		[Obsolete("Use /send endpoint instead")]
		public async Task<IActionResult> Post([FromBody] FirebaseRequest request)
		{
			try
			{
				await _notificationService.SendNotificationAsync(
					request.Token, 
					$"Prueba Push Notification {Guid.NewGuid()}", 
					"Esta es una prueba de push notification");
				
				return Ok(new { message = "Notification sent successfully" });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { error = "Internal server error", details = ex.Message });
			}
		}
	}
}
