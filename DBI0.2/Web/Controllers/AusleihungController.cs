using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;
using DBI0_2_Web.Models;

namespace DBI0_2_Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AusleihungController : ControllerBase
    {
        private readonly MongoContext _mongo;

        public AusleihungController(MongoContext mongo)
        {
            _mongo = mongo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mongo.Ausleihungen.FindAsync(_ => true);
            var list = await result.ToListAsync();
            return Ok(list);
        }

        [HttpGet("{benutzerId}")]
        public async Task<IActionResult> GetByBenutzer(string benutzerId)
        {
            var result = await _mongo.Ausleihungen.FindAsync(x => x.BenutzerId == benutzerId);
            var list = await result.ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Ausleihe ausleihe)
        {
            await _mongo.Ausleihungen.InsertOneAsync(ausleihe);
            return Created("", ausleihe);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _mongo.Ausleihungen.DeleteOneAsync(x => x.Id == id);
            return Ok(new { deletedCount = result.DeletedCount });
        }
    }
}