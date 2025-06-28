using Microsoft.AspNetCore.Mvc;
using SugarStatistic.Models.DTO;

namespace SugarStatisticWeb.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SugarMeasurementController 
{
    public Task<IActionResult> Create(SugarMeasurementDto sugarMeasurementDto)
    {
        throw new NotImplementedException();
    }
}