using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Data;
using RoyalVilla_API.Models;
using RoyalVilla.DTO;

namespace RoyalVilla_API.Controllers
{
    [Route("api/villa-amenities")]
    // [ApiController] เป็น attribute ใน ASP.NET Core ที่ช่วยให้การสร้าง REST API
    [ApiController]
    //[Authorize(Roles = "customer,admin")]
    public class VillaAmenitiesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public VillaAmenitiesController(ApplicationDbContext db , IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        [HttpGet]
        //[Authorize(Roles = "admin")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaAmenitiesDTO>>) , StatusCodes.Status200OK)] // บอก Swagger/OpenAPI ว่า API นี้ return response แบบไหน
        //[Route("/villas")]
        public async Task<ActionResult<ApiResponse<IEnumerable<VillaAmenitiesDTO>>>> GetVillaAmenities()
        {
            var villas = await _db.VillaAmenities.ToListAsync();
            var dtoResponseVillaAmenities = _mapper.Map<List<VillaAmenitiesDTO>>(villas);
            var response = ApiResponse<IEnumerable<VillaAmenitiesDTO>>.Ok(
                dtoResponseVillaAmenities,
                "Villa Amenities retrieved successfully");

            return Ok(response); 
        }

        [HttpGet("{id:int}")]
        //[AllowAnonymous] // มาทำความเข้าใจ
        [ProducesResponseType(typeof(ApiResponse<VillaAmenitiesDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VillaAmenitiesDTO>>> GetVillaAmenitiesById(int id)
        {
            try
            {
                if(id <= 0)
                {
                    return NotFound(ApiResponse<object>.NotFound("VillaAmenities ID must be greater than 0"));
                    //return new ApiResponse<VillaAmenitiesDTO>()
                    //{
                    //    StatusCode = 400,
                    //    Errors = "VillaAmenities ID must be greater than 0",
                    //    Success = false,
                    //    Message = "BadRequest"
                    //};
                }

                var villaAmenities = await _db.VillaAmenities.FirstOrDefaultAsync(u => u.Id == id);

                if(villaAmenities == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa Amenities with ID {id} was not found."));
                    //return NotFound($"VillaAmenities with ID {id} was not found.");
                }

                return Ok(ApiResponse<VillaAmenitiesDTO>.Ok(_mapper.Map<VillaAmenitiesDTO>(villaAmenities) , "Records retrieved successfully"));

                //return Ok(new ApiResponse<VillaAmenitiesDTO>()
                //{
                //    StatusCode = 200,
                //    Success = true,
                //    Message = "Records retrieved successfully" ,
                //    Data = _mapper.Map<VillaAmenitiesDTO>(villa)
                //});

                //return Ok(_mapper.Map<VillaAmenitiesDTO>(villa));

            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error(500, 
                    $"An error occurred while retrieving Villa Amenities with ID {id}: {ex.Message}");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<VillaAmenitiesCreateDTO>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VillaAmenitiesCreateDTO>> CreateVillaAmenities(VillaAmenitiesCreateDTO villaAmenitiesDTO)
        {
            try
            {
                if (villaAmenitiesDTO == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa Amenities data is required."));
                }

                var villaExists = await _db.Villa.FirstOrDefaultAsync(u => u.Id == villaAmenitiesDTO.VillaId);
                if (villaExists == null)
                {
                    return Conflict(ApiResponse<object>.Conflict($"Villa with the ID '{villaAmenitiesDTO.VillaId}'does not exist."));
                }

                VillaAmenities villaAmenities = _mapper.Map<VillaAmenities>(villaAmenitiesDTO);
                villaAmenities.CreatedDate = DateTime.Now;

                await _db.AddAsync(villaAmenities);
                await _db.SaveChangesAsync();

                //CreatedAtAction = ส่ง response "สร้างสำเร็จ" พร้อมที่อยู่ของ resource 
                // "Response ตัวอย่าง" 
                // Status: 201 Created
                // Location: https://api.example.com/api/villa/5
                // Body: { "id": 5, "name": "Beach VillaAmenities", ... }
                var response = ApiResponse<VillaAmenitiesCreateDTO>.CreatesAt(
                    _mapper.Map<VillaAmenitiesCreateDTO>(villaAmenities),
                    "Villa Amenities created successfully");
                return CreatedAtAction(nameof(CreateVillaAmenities) , new {id= villaAmenities.Id} , response);
                    //Ok(villaAmenitiesDTO
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error(500 , $"An error occurred while creating the villa amenities: {ex.Message}");
                return StatusCode(500 , errorResponse);
            }
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VillaAmenitiesDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VillaAmenities>> UpdateVillaAmenities(int id , VillaAmenitiesUpdateDTO villaAmenitiesDTO)
        {
            try
            {
                if (villaAmenitiesDTO == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa Amenities data is required."));
                    //return BadRequest("VillaAmenities data is required.");
                }

                if(id != villaAmenitiesDTO.Id)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa Amenities ID in URL does not match Vill ID in request body."));
                    //return BadRequest("VillaAmenities ID in URL does not match Vill ID in request body.");
                }

                var villaExists = await _db.Villa.FirstOrDefaultAsync(u => u.Id == villaAmenitiesDTO.VillaId);
                if (villaExists == null)
                {
                    return Conflict(ApiResponse<object>.Conflict($"Villa with the ID '{villaAmenitiesDTO.VillaId}'does not exist."));
                }

                var existingVillaAmenitiesDTO = await _db.VillaAmenities.FirstOrDefaultAsync(u => u.Id == id);

                if (existingVillaAmenitiesDTO == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa Amenities with ID {id} was not found."));

                    //return NotFound($"VillaAmenities with ID {id} was not found.");
                }

              

                _mapper.Map(villaAmenitiesDTO, existingVillaAmenitiesDTO);

                existingVillaAmenitiesDTO.UpdatedDate = DateTime.Now;

                await _db.SaveChangesAsync();

                var response = ApiResponse<VillaAmenitiesDTO>.Ok(
                    _mapper.Map<VillaAmenitiesDTO>(existingVillaAmenitiesDTO),
                    "Villa Amenities updated successfully");

                return Ok(response);
                //Ok(villaAmenitiesDTO
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error(500, $"An error occurred while updating the villa amenities: {ex.Message}");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<object>>> DeleteVillaAmenities(int id)
        {
            try
            {
                var existingVillaAmenities = await _db.VillaAmenities.FirstOrDefaultAsync(u => u.Id == id);

                if (existingVillaAmenities == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa Amenities with ID {id} was not found."));
                    //return NotFound($"VillaAmenities with ID {id} was not found.");
                }

                _db.Remove(existingVillaAmenities);
                await _db.SaveChangesAsync();

                var response = ApiResponse<object>.NoContent("Villa Amenities deleted successfully");
                return Ok(response);
                //Ok(villaAmenitiesDTO
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error(500, $"An error occurred while deleting the villa amenities : {ex.Message}");
                return StatusCode(500, errorResponse);
       
            }
        }

        //[HttpGet]
        //public string GetVillaByIdAndName([FromQuery] int id , [FromHeader] string name)
        //{
        //    return "Get VillaAmenities: " + id + " : " + name;
        //}


    }
}
