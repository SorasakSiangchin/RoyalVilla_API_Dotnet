using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Data;
using RoyalVilla_API.Models;
using RoyalVilla.DTO;

namespace RoyalVilla_API.Controllers
{
    [Route("api/villa")]
    // [ApiController] เป็น attribute ใน ASP.NET Core ที่ช่วยให้การสร้าง REST API
    [ApiController]
    //[Authorize(Roles = "customer,admin")]
    public class VillaController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public VillaController(ApplicationDbContext db , IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        [HttpGet]
        //[Authorize(Roles = "admin")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaDTO>>) , StatusCodes.Status200OK)] // บอก Swagger/OpenAPI ว่า API นี้ return response แบบไหน
        //[Route("/villas")]
        public async Task<ActionResult<ApiResponse<IEnumerable<VillaDTO>>>> GetVillas()
        {
            var villas = await _db.Villa.ToListAsync();
            var dtoResponseVilla = _mapper.Map<List<VillaDTO>>(villas);
            var response = ApiResponse<IEnumerable<VillaDTO>>.Ok(
                dtoResponseVilla ,
                "Villas retrieved successfully");

            return Ok(response); 
        }

        [HttpGet("{id:int}")]
        //[AllowAnonymous] // มาทำความเข้าใจ
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> GetVillaById(int id)
        {
            try
            {
                if(id <= 0)
                {
                    return NotFound(ApiResponse<object>.NotFound("Villa ID must be greater than 0"));
                    //return new ApiResponse<VillaDTO>()
                    //{
                    //    StatusCode = 400,
                    //    Errors = "Villa ID must be greater than 0",
                    //    Success = false,
                    //    Message = "BadRequest"
                    //};
                }

                var villa = await _db.Villa.FirstOrDefaultAsync(u => u.Id == id);

                if(villa == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa with ID {id} was not found."));
                    //return NotFound($"Villa with ID {id} was not found.");
                }

                return Ok(ApiResponse<VillaDTO>.Ok(_mapper.Map<VillaDTO>(villa) , "Records retrieved successfully"));

                //return Ok(new ApiResponse<VillaDTO>()
                //{
                //    StatusCode = 200,
                //    Success = true,
                //    Message = "Records retrieved successfully" ,
                //    Data = _mapper.Map<VillaDTO>(villa)
                //});

                //return Ok(_mapper.Map<VillaDTO>(villa));

            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error(500, 
                    $"An error occurred while retrieving villa with ID {id}: {ex.Message}");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<VillaCreateDTO>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VillaCreateDTO>> CreateVilla (VillaCreateDTO villaDTO)
        {
            try
            {
                if (villaDTO == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa data is required."));
                }

                var duplicateVilla = await _db.Villa.FirstOrDefaultAsync(u => u.Name.ToLower() == villaDTO.Name.ToLower());
                if (duplicateVilla != null)
                {
                    return Conflict(ApiResponse<object>.Conflict($"A Villa with the name '{villaDTO.Name}' already exists."));
                }

                Villa villa = _mapper.Map<Villa>(villaDTO);

                await _db.AddAsync(villa);
                await _db.SaveChangesAsync();

                //CreatedAtAction = ส่ง response "สร้างสำเร็จ" พร้อมที่อยู่ของ resource 
                // "Response ตัวอย่าง" 
                // Status: 201 Created
                // Location: https://api.example.com/api/villa/5
                // Body: { "id": 5, "name": "Beach Villa", ... }
                var response = ApiResponse<VillaCreateDTO>.CreatesAt(
                    _mapper.Map<VillaCreateDTO>(villa),
                    "Villa created successfully");
                return CreatedAtAction(nameof(CreateVilla) , new {id= villa.Id} , response);
                    //Ok(villaDTO
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error(500 , $"An error occurred while creating the villa : {ex.Message}");
                return StatusCode(500 , errorResponse);
            }
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Villa>> UpdateVilla(int id , VillaUpdateDTO villaDTO)
        {
            try
            {
                if (villaDTO == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa data is required."));
                    //return BadRequest("Villa data is required.");
                }

                if(id != villaDTO.Id)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa ID in URL does not match Vill ID in request body."));
                    //return BadRequest("Villa ID in URL does not match Vill ID in request body.");
                }

                var existingVilla = await _db.Villa.FirstOrDefaultAsync(u => u.Id == id);

                if (existingVilla == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa with ID {id} was not found."));

                    //return NotFound($"Villa with ID {id} was not found.");
                }

                var duplicateVilla = await _db.Villa.FirstOrDefaultAsync(u => u.Name.ToLower() == villaDTO.Name.ToLower() 
                && u.Id != id);

                if(duplicateVilla != null)
                {
                    return Conflict(ApiResponse<object>.Conflict($"A Villa with the name '{villaDTO.Name}' already exists."));
                    //return Conflict($"A Villa with the name '{villaDTO.Name}' already exists.");
                }

                _mapper.Map(villaDTO, existingVilla);

                existingVilla.UpdatedDate = DateTime.Now;

                await _db.SaveChangesAsync();

                var response = ApiResponse<VillaDTO>.Ok(
                    _mapper.Map<VillaDTO>(villaDTO),
                    "Villa updated successfully");

                return Ok(response);
                //Ok(villaDTO
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error(500, $"An error occurred while updating the villa : {ex.Message}");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<object>>> DeleteVilla(int id)
        {
            try
            {
                var existingVilla = await _db.Villa.FirstOrDefaultAsync(u => u.Id == id);

                if (existingVilla == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa with ID {id} was not found."));
                    //return NotFound($"Villa with ID {id} was not found.");
                }

                _db.Remove(existingVilla);
                await _db.SaveChangesAsync();

                var response = ApiResponse<object>.NoContent("Villa deleted successfully");
                return Ok(response);
                //Ok(villaDTO
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error(500, $"An error occurred while deleting the villa : {ex.Message}");
                return StatusCode(500, errorResponse);
       
            }
        }

        //[HttpGet]
        //public string GetVillaByIdAndName([FromQuery] int id , [FromHeader] string name)
        //{
        //    return "Get Villa: " + id + " : " + name;
        //}


    }
}
