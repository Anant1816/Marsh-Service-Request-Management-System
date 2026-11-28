using System.Security.Claims;
using MarshServiceRequest.Api.DTOs;
using MarshServiceRequest.DAL.Models;
using MarshServiceRequest.Api.Security;
using MarshServiceRequest.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarshServiceRequest.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ITSRPAPIController : ControllerBase
{
    private readonly IHelpDeskService _service;
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;

    public ITSRPAPIController(IHelpDeskService service, ITokenService tokenService, IConfiguration configuration)
    {
        _service = service;
        _tokenService = tokenService;
        _configuration = configuration;
    }

    // Assessment-required GET endpoint. A POST variant is also provided for the React UI to avoid
    // putting passwords in browser history, proxy logs, and URL query strings.
    [AllowAnonymous]
    [HttpGet("Authenticate")]
    public IActionResult Authenticate([FromQuery] string userName, [FromQuery] string password)
        => Login(userName, password);

    [AllowAnonymous]
    [HttpPost("Authenticate")]
    public IActionResult AuthenticatePost([FromBody] LoginRequest request)
        => Login(request.UserName, request.Password);

    private IActionResult Login(string userName, string password)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            return BadRequest(new { message = "Username and password are required." });
        var user = _service.Authenticate(new User { UserName = userName.Trim().ToLowerInvariant(), Password = password });
        if (user is null) return NotFound(new { message = "Invalid username or password." });
        var token = _tokenService.CreateToken(user, _configuration);
        return Ok(new
        {
            token,
            user = new { user.UserName, role = user.Role?.RoleName ?? "User", user.CreatedOn }
        });
    }

    [HttpGet("GetAllRequest")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAllRequest()
    {
        var requests = _service.GetAllRequests();
        if (requests.Count == 0) return NotFound(new { message = "No service requests found." });
        return Ok(requests);
    }

    [HttpGet("GetRequestByuserName")]
    public IActionResult GetRequestByUN([FromQuery] string userName)
    {
        if (string.IsNullOrWhiteSpace(userName)) return BadRequest(new { message = "Username is required." });
        if (!IsAdmin() && !string.Equals(CurrentUserName(), userName, StringComparison.OrdinalIgnoreCase))
            return Forbid();
        return Ok(_service.GetRequestsByUser(userName.Trim().ToLowerInvariant()));
    }

    [HttpPost("reopen")]
    public IActionResult ReOpenRequest([FromBody] ServiceRequest request)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var success = _service.ReopenRequest(request, CurrentUserName(), IsAdmin());
        if (!success) return NotFound(new { message = "Request could not be reopened. Check the request and required justification." });
        return Ok(_service.GetRequestById(request.RequestId));
    }

    [HttpPost("CreateNewServiceRequest")]
    public IActionResult Post([FromBody] ServiceRequest newRequest)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        if (string.IsNullOrWhiteSpace(newRequest.Description) || string.IsNullOrWhiteSpace(newRequest.Details))
            return BadRequest(new { message = "Description and details are required." });
        var requestId = _service.CreateRequest(newRequest, CurrentUserName());
        return CreatedAtAction(nameof(GetRequestById), new { reqId = requestId },
            new { requestId, message = $"Request Added Successfully. Your request Id is {requestId}" });
    }

    [HttpPut("UpdateRequest")]
    public IActionResult UpdateRequest([FromBody] ServiceRequest request)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        if (!_service.UpdateRequest(request, CurrentUserName(), IsAdmin()))
            return NotFound(new { message = "Request could not be updated. It may be closed or you may not own it." });
        return Ok(_service.GetRequestById(request.RequestId));
    }

    [HttpGet("GetRequestById")]
    public IActionResult GetRequestById([FromQuery] int reqId)
    {
        var request = _service.GetRequestById(reqId);
        if (request is null) return NotFound(new { message = "Service request not found." });
        if (!IsAdmin() && request.RaisedBy != CurrentUserName()) return Forbid();
        return Ok(request);
    }

    [HttpGet("GetUser")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetUser([FromQuery] string userName)
    {
        if (string.IsNullOrWhiteSpace(userName)) return BadRequest(new { message = "Username is required." });
        var user = _service.GetUser(userName.Trim().ToLowerInvariant());
        if (user is null) return NotFound(new { message = "User does not exist." });
        return Ok(new { user.UserName, role = user.Role?.RoleName, user.CreatedOn });
    }

    [HttpGet("CloseRequest")]
    [Authorize(Roles = "Admin")]
    public IActionResult CloseRequest([FromQuery] int id)
    {
        if (!_service.CloseRequest(id)) return NotFound(new { message = "Request not found." });
        return Ok(_service.GetRequestById(id));
    }

    [HttpGet("Delete")]
    public IActionResult Delete([FromQuery] int id)
    {
        if (!_service.DeleteRequest(id, CurrentUserName(), IsAdmin()))
            return NotFound(new { message = "Request not found or you are not allowed to delete it." });
        return Ok(new { message = "Service request deleted successfully." });
    }

    [HttpGet("GetSummary")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetSummary([FromQuery] string userName)
    {
        if (string.IsNullOrWhiteSpace(userName)) return BadRequest(new { message = "Username is required." });
        if (_service.GetUser(userName.Trim().ToLowerInvariant()) is null) return NotFound(new { message = "User does not exist." });
        try
        {
            var summary = await _service.GetSummaryAsync(userName.Trim().ToLowerInvariant());
            return Ok(summary);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { message = "Unable to generate summary.", detail = ex.Message });
        }
    }

    private string CurrentUserName() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.Identity?.Name ?? string.Empty;
    private bool IsAdmin() => User.IsInRole("Admin");
}
