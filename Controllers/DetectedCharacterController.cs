using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class DetectedCharacterController : ControllerBase
{
    private readonly IDetectedService _detectedService;
    public DetectedCharacterController(IDetectedService detectedService) => _detectedService = detectedService;

    [HttpGet]
    public ActionResult<List<DetectedCharacterDto>> GetAll() => Ok(_detectedService.GetAll());

    [HttpGet("high-confidence")]
    public ActionResult GetHighConfidence([FromQuery] double min = 80.0) => Ok(_detectedService.GetHighConfidence(min));

    [HttpGet("image/{imageId}")]
    public ActionResult GetByImage(int imageId) => Ok(_detectedService.GetByImage(imageId));
}