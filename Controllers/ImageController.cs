using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class ImageController : ControllerBase
{
    private readonly IImageService _imageService;
    public ImageController(IImageService imageService) => _imageService = imageService;

    [HttpGet]
    public ActionResult<List<ImageDto>> GetAll() => Ok(_imageService.GetAll());

    [HttpGet("{id}")]
    public ActionResult<ImageDto> Get(int id) => Ok(_imageService.Get(id));

    [HttpPost]
    public ActionResult<ImageDto> Post([FromBody] ImageDto image) => Ok(_imageService.AddItem(image));

    [HttpGet("gallery/{galleryId}")]
    public ActionResult<List<ImageDto>> GetByGallery(int galleryId) => Ok(_imageService.GetByGallery(galleryId));
}