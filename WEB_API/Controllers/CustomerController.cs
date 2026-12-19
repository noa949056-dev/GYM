using Entities;
using GymBL;
using Microsoft.AspNetCore.Mvc;

namespace WEB_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {


        // GET: api/<UnitController>
        [HttpGet]
        public List<Customer> Get()
        {
            CustomerBL bl = new CustomerBL();
            return bl.GetCustomers();
        }

        // GET api/<UnitController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<UnitController>
        [HttpPost]
        public void Post([FromBody] Customer c)
        {
            CustomerBL bl = new CustomerBL();
            bl.AddCustomer(c);
        }

        // PUT api/<UnitController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<UnitController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
    
}
