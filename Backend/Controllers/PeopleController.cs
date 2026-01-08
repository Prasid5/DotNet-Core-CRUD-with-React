using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        public PeopleController(ApplicationDBContext context)//It will inject ApplicationDBContext class into this controller.
        //ApplicationDBContext context it is called setter injection
        {
            _context = context;

        }

        [HttpPost] //Post /api/people. It should be people not person as the API is like a collection
        public async Task<IActionResult> AddPerson(Person person)//Also called AddPerson End Point.
        {
            try
            {
                _context.People.Add(person);//Add this point of time data is saved to the context(Like saved in cache), not in database.
                await _context.SaveChangesAsync();//It translate into database query.
                return CreatedAtRoute("GetPerson",new{id=person.Id},person);//201 Created status code + location of the resource (http://localhost:300/api/people/{id}) + person object in the response body
            }
            catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message); // 500 internal server error + message in the response body
            }
        }

        [HttpGet] //Get /api/people
        public async Task<IActionResult> GetPeople()
        {
            try
            {
                var person = await _context.People.ToListAsync();
                return Ok(person);
            }
            catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("{id:int}",Name = "GetPerson")] //Get /api/people/1
        public async Task<IActionResult> GetPeople(int id)
        {
            try
            {
                var person = await _context.People.FindAsync(id);

                if(person is null)
                {
                    return NotFound();//404 not found status code
                }
                return Ok(person);
            }
            catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        [HttpPut("{id:int}")] //Post /api/people/1
        public async Task<IActionResult> UpdatePerson(int id, [FromBody] Person person)// id will come from URL and person obj will come from body
        {
            try
            {
                if(id != person.Id)//If URL id is not equal to body id then respond with bad request.
                {
                    return BadRequest("Id in url and body mismatches");//400 + message in body
                }
                if(!await _context.People.AnyAsync(p => p.Id == id))//If the user enters the wrong ID.
                {
                    return NotFound();//404
                }
                _context.People.Update(person);
                await _context.SaveChangesAsync();
                return NoContent(); //204 status code
            }
            catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message); // 500 internal server error + message in the response body
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePerson(int id)
        {
            try
            {
                var person = await _context.People.FindAsync(id);
                if(person is null)
                {
                    return NotFound();
                }

                _context.People.Remove(person);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,ex.Message);
            }
        }
    }