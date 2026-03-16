using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class GalleryController : ControllerBase
{
    private readonly IGalleryService _galleryService;
    public GalleryController(IGalleryService galleryService) => _galleryService = galleryService;

    [HttpGet]
    public ActionResult<List<GalleryDto>> GetAll() => Ok(_galleryService.GetAll());

    [HttpGet("{id}")]
    public ActionResult<GalleryDto> Get(int id) => Ok(_galleryService.Get(id));

    [HttpPost]
    public ActionResult<GalleryDto> Post([FromBody] GalleryDto gallery) => Ok(_galleryService.AddItem(gallery));

    [HttpGet("{id}/statistics")]
    public ActionResult GetStats(int id) => Ok(_galleryService.GetGalleryStatistics(id));
}