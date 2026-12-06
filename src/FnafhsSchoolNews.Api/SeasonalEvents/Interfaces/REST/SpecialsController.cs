using FnafhsSchoolNews.Api.SeasonalEvents.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FnafhsSchoolNews.Api.SeasonalEvents.Interfaces.REST;

[ApiController, Route("api/v1/specials")]
public sealed class SpecialsController(ISeasonalGalleryCatalog catalog) : ControllerBase
{
    [HttpGet("christmas"), AllowAnonymous] public IActionResult Christmas() => Ok(catalog.Christmas);
}
