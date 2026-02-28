using Microsoft.AspNetCore.Mvc;
using Repository.Dtos;
using Repository.Interfaces;
using Repository.Mappers;
using Repository.Models;

namespace Repository.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppController : ControllerBase
    {
        private readonly IAppRepository _repo;
        public AppController(IAppRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var apps=(await _repo.GetAllAsync()).Select(x=>x.toAppRead()).ToList();
            return Ok(apps);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Getbyid(Guid id)
        {
            var app = await _repo.GetById(id);
            if (app == null)
            {
                return NotFound("App Not Found");
            }
            else 
            { 
                return Ok(app.toAppRead());
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateApp(AppCreate created)
        {
            App changed=created.toAppCreate();
            var appchheck = await _repo.GetbyName(created.Name);
            if (appchheck != null)
            {
                return BadRequest("App Already Exist");
            }
            else
            {
                await _repo.AddAsync(changed);
                await _repo.SaveAsync();
                return CreatedAtAction(nameof(Getbyid), new { Id = changed.Id }, changed.toAppRead());
            }
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> EditApp(AppCreate edited,Guid id)
        {
            var willbechanged = await _repo.GetById(id);
            if(willbechanged == null)
            {
                return BadRequest("App Doesn't Exist");
            }
            else
            {
                willbechanged.Name=edited.Name;
                willbechanged.Description=edited.Description;
                willbechanged.Size=edited.Size;
                willbechanged.Category=edited.Category;
                willbechanged.LicenseStartYear=edited.LicenseStartYear;
                willbechanged.LicenseEndYear=edited.LicenseEndYear;
                await _repo.SaveAsync();
                return Ok(willbechanged.toAppRead());
            }
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteApp([FromRoute]Guid id)
        {
            var app=await _repo.Remove(id);
            if (app == null)
            {
                return BadRequest("App Not Found");
            }
            else
            {
                await _repo.SaveAsync();
                return NoContent();
            }
        }

    }
}
