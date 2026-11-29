using Intopet.Api.DTOs;
using Intopet.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Intopet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ModesController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<ModeDto>> List() => Ok(PromptCatalog.List());
}
