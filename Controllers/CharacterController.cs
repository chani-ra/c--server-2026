using Microsoft.AspNetCore.Mvc;
using c__repository_2026.c__service_2026.Dto;
using c__repository_2026.c__service_2026.Interfaces;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CharacterController : ControllerBase
    {
        private readonly ICharacterService _characterService;

        public CharacterController(ICharacterService characterService)
        {
            _characterService = characterService;
        }

        // לקבלת כל הדמויות: GET /api/character
        [HttpGet]
        public ActionResult<List<CharacterDto>> GetAll()
        {
            return Ok(_characterService.GetAll());
        }

        // לקבלת דמות לפי ID: GET /api/character/5
        [HttpGet("{id}")]
        public ActionResult<CharacterDto> Get(int id)
        {
            var character = _characterService.Get(id);
            if (character == null) return NotFound("הדמות לא נמצאה");
            return Ok(character);
        }

        // להוספת דמות חדשה: POST /api/character
        [HttpPost]
        public ActionResult<CharacterDto> Post([FromBody] CharacterDto character)
        {
            try
            {
                var result = _characterService.AddItem(character);
                return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}