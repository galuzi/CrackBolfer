using CrackBolfer.Backend.Services;
using CrackBolfer.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrackBolfer.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RemoteControlController : ControllerBase
    {
        private readonly ClientManagerService _clientManager;

        public RemoteControlController(ClientManagerService clientManager)
        {
            _clientManager = clientManager;
        }

        [HttpPost("connect")]
        public async Task<IActionResult> ConnectToClient([FromBody] ConnectRequest request)
        {
            try
            {
                var success = await _clientManager.ConnectToClientAsync(request.IpAddress, request.Port);
                
                if (success)
                {
                    return Ok(new { success = true, message = $"Conectado com sucesso a {request.IpAddress}:{request.Port}" });
                }
                else
                {
                    return BadRequest(new { success = false, message = "Falha ao conectar com o cliente" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("disconnect")]
        public async Task<IActionResult> DisconnectFromClient([FromBody] DisconnectRequest request)
        {
            try
            {
                var success = await _clientManager.DisconnectFromClientAsync(request.ClientId);
                
                if (success)
                {
                    return Ok(new { success = true, message = "Desconectado com sucesso" });
                }
                else
                {
                    return BadRequest(new { success = false, message = "Cliente não encontrado" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("clients")]
        public IActionResult GetConnectedClients()
        {
            try
            {
                var clients = _clientManager.GetConnectedClients();
                return Ok(new { success = true, clients });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("screen-capture")]
        public async Task<IActionResult> CaptureScreen([FromBody] ScreenCaptureApiRequest request)
        {
            try
            {
                var response = await _clientManager.CaptureScreenAsync(request.ClientId, request.Request);
                
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("remote-control")]
        public async Task<IActionResult> ExecuteRemoteControl([FromBody] RemoteControlApiRequest request)
        {
            try
            {
                var response = await _clientManager.ExecuteRemoteControlAsync(request.ClientId, request.Request);
                
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("system-command")]
        public async Task<IActionResult> ExecuteSystemCommand([FromBody] SystemCommandApiRequest request)
        {
            try
            {
                var response = await _clientManager.ExecuteSystemCommandAsync(request.ClientId, request.Command);
                
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("bypass")]
        public async Task<IActionResult> ExecuteBypass([FromBody] BypassApiRequest request)
        {
            try
            {
                var response = await _clientManager.ExecuteBypassAsync(request.ClientId, request.Operation);
                
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("system-info/{clientId}")]
        public async Task<IActionResult> GetSystemInfo(string clientId)
        {
            try
            {
                var response = await _clientManager.GetSystemInfoAsync(clientId);
                
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }

    public class ConnectRequest
    {
        public string IpAddress { get; set; } = string.Empty;
        public int Port { get; set; } = 8888;
    }

    public class DisconnectRequest
    {
        public string ClientId { get; set; } = string.Empty;
    }

    public class ScreenCaptureApiRequest
    {
        public string ClientId { get; set; } = string.Empty;
        public ScreenCaptureRequest Request { get; set; } = new();
    }

    public class RemoteControlApiRequest
    {
        public string ClientId { get; set; } = string.Empty;
        public RemoteControlRequest Request { get; set; } = new();
    }

    public class SystemCommandApiRequest
    {
        public string ClientId { get; set; } = string.Empty;
        public SystemCommand Command { get; set; } = new();
    }

    public class BypassApiRequest
    {
        public string ClientId { get; set; } = string.Empty;
        public BypassOperation Operation { get; set; } = new();
    }
}
