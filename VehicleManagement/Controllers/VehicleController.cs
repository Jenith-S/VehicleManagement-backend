using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleManagement.Applications.DTOs;
using VehicleManagement.Controllers.Domain.Enities;
using VehicleManagement.Infrastructure;

namespace VehicleManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleController : ControllerBase
    {
        private readonly AppDbContext dbcontext;

        public VehicleController(AppDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var vehicles = await dbcontext.Vehicles
                    .Include(v => v.Insurance)
                    .Select(v => new VehicleResponseDto
                    {
                        Id = v.Id,
                        VehicleName = v.VehicleName,
                        Model = v.Model,
                        RegistrationNumber = v.RegistrationNumber,
                        Color = v.Color,
                        InsuranceId = v.Insurance.Id,
                        InsuranceCompany = v.Insurance.InsuranceCompany,
                        PolicyNumber = v.Insurance.PolicyNumber,
                        StartDate = v.Insurance.StartDate,
                        EndDate = v.Insurance.EndDate
                    })
                    .ToListAsync();

                return Ok(vehicles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // 2. GET VEHICLE BY ID

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var vehicle = await dbcontext.Vehicles
                    .Include(v => v.Insurance)
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (vehicle == null)
                {
                    return NotFound("Vehicle not found");
                }

                var result = new VehicleResponseDto
                {
                    Id = vehicle.Id,
                    VehicleName = vehicle.VehicleName,
                    Model = vehicle.Model,
                    RegistrationNumber = vehicle.RegistrationNumber,
                    Color = vehicle.Color,
                    InsuranceId = vehicle.Insurance.Id,
                    InsuranceCompany = vehicle.Insurance.InsuranceCompany,
                    PolicyNumber = vehicle.Insurance.PolicyNumber,
                    StartDate = vehicle.Insurance.StartDate,
                    EndDate = vehicle.Insurance.EndDate
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // 3. CREATE VEHICLE

        [HttpPost]
        public async Task<IActionResult> Create(VehicleCreateDto dto)
        {
            try
            {
                var vehicle = new Vehicle
                {
                    VehicleName = dto.VehicleName,
                    Model = dto.Model,
                    RegistrationNumber = dto.RegistrationNumber,
                    Color = dto.Color,

                    Insurance = new VehicleInsurance
                    {
                        InsuranceCompany = dto.InsuranceCompany,
                        PolicyNumber = dto.PolicyNumber,
                        StartDate = dto.StartDate,
                        EndDate = dto.EndDate
                    }
                };

                dbcontext.Vehicles.Add(vehicle);

                await dbcontext.SaveChangesAsync();

                return Ok(new
                {
                    message = "Vehicle created successfully",
                    vehicleId = vehicle.Id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // 4. UPDATE VEHICLE

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            VehicleCreateDto dto)
        {
            try
            {
                var vehicle = await dbcontext.Vehicles
                    .Include(v => v.Insurance)
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (vehicle == null)
                {
                    return NotFound("Vehicle not found");
                }

                // Update Parent
                vehicle.VehicleName = dto.VehicleName;
                vehicle.Model = dto.Model;
                vehicle.RegistrationNumber = dto.RegistrationNumber;
                vehicle.Color = dto.Color;

                // Update Child
                vehicle.Insurance.InsuranceCompany =
                    dto.InsuranceCompany;

                vehicle.Insurance.PolicyNumber =
                    dto.PolicyNumber;

                vehicle.Insurance.StartDate =
                    dto.StartDate;

                vehicle.Insurance.EndDate =
                    dto.EndDate;

                await dbcontext.SaveChangesAsync();

                return Ok("Vehicle updated successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // 5. DELETE VEHICLE

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var vehicle = await dbcontext.Vehicles
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (vehicle == null)
                {
                    return NotFound("Vehicle not found");
                }

                dbcontext.Vehicles.Remove(vehicle);

                await dbcontext.SaveChangesAsync();

                return Ok("Vehicle deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
