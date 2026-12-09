using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace PortalPanel.Api.Controllers;

[ApiController]
[Route("api/roles")]
public class RolesController : BaseController<Role> { }
