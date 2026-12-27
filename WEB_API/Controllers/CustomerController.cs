using Entities;
using GymBL;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace WEB_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerBL _customerBL;

        // הזרקת תלות של ה-BL דרך הבנאי
        public CustomerController(ICustomerBL customerBL)
        {
            _customerBL = customerBL;
        }

        // GET: api/Customer
        [HttpGet]
        public ActionResult<List<Customer>> Get()
        {
            List<Customer> customers = _customerBL.GetCustomers();
            return Ok(customers);
        }

        // GET: api/Customer/5
        [HttpGet("{id}")]
        public ActionResult<Customer> Get(int id)
        {
            if (id <= 0)
            {
                return BadRequest("מזהה לקוח לא תקין");
            }

            Customer customer = _customerBL.GetCustomerById(id);

            if (customer == null)
            {
                return NotFound($"לקוח עם מזהה {id} לא נמצא");
            }

            return Ok(customer);
        }

        // POST: api/Customer
        [HttpPost]
        public IActionResult Post([FromBody] Customer c)
        {
            if (c == null)
            {
                return BadRequest("נתוני הלקוח חסרים");
            }

            _customerBL.AddCustomer(c);
            return CreatedAtAction(nameof(Get), new { id = c.Id }, c);
        }

        // PUT: api/Customer/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Customer updatedCustomer)
        {
            if (updatedCustomer == null || id != updatedCustomer.Id)
            {
                return BadRequest("המזהה בכתובת אינו תואם למזהה בגוף הבקשה");
            }

            bool isUpdated = _customerBL.UpdateCustomer(updatedCustomer);

            if (!isUpdated)
            {
                return NotFound($"לקוח עם מזהה {id} לא נמצא לעדכון");
            }

            return NoContent();
        }

        // DELETE: api/Customer/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest("מזהה לקוח לא תקין");
            }

            bool isDeleted = _customerBL.DeleteCustomer(id);

            if (!isDeleted)
            {
                return NotFound($"לקוח עם מזהה {id} לא נמצא למחיקה");
            }

            return NoContent();
        }
    }
}