using FnafhsSchoolNews.Api.SeasonalEvents.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FnafhsSchoolNews.Api.SeasonalEvents.Interfaces.REST;

[ApiController, Route("api/v1/specials")]
public sealed class SpecialsController(ISeasonalGalleryCatalog catalog, SeasonalAccessPolicy access) : ControllerBase
{
    [HttpGet("christmas/status"), AllowAnonymous] public IActionResult Status() => Ok(access.Christmas());
    [HttpGet("christmas"), AllowAnonymous] public IActionResult Christmas() => access.CanShowChristmas
        ? Ok(catalog.Christmas)
        : Problem(statusCode: StatusCodes.Status423Locked, title: "El especial de Navidad está bloqueado.");
}
