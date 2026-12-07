using FnafhsSchoolNews.Api.Kiosk.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FnafhsSchoolNews.Api.Kiosk.Interfaces.REST;

[ApiController, Route("api/v1/kiosk/shops")]
public sealed class KioskController(KioskService service) : ControllerBase
{
    [HttpGet, AllowAnonymous] public IActionResult Shops() => Ok(service.Shops());
    [HttpGet("{slug}"), AllowAnonymous] public IActionResult Catalog(string slug) => Ok(service.Find(slug));
}
