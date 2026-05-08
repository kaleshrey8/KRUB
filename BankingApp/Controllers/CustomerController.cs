using BankingApp.DTOs;
using BankingApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace BankingApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly BankingDbContext _context;

        public CustomerController(BankingDbContext context)
        {
            _context = context;
        }

        // GET: api/Customers
        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _context.Customers
                //    .OrderByDescending(c => c.CreatedAt)// gets top 5
               // .Take(5) //to show only 5 on the list
                .ToListAsync();

            return Ok(customers);
        }



        // POST: api/Customers
        /* public async Task<IActionResult> CreateCustomer(Customer customer)
          public async Task<IActionResult> CreateCustomer(CustomerDto dto) //DTO used to input customer
          {
          _context.Customers.Add(Customer);
              await _context.SaveChangesAsync();

              return Ok(Customer);
          } */

        [HttpPost]
        public async Task<IActionResult> CreateCustomer(CustomerDto dto)
        {
            // ✅ 1. Validate input
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // ✅ STEP 1: Check duplicate (ONLY identity fields)
            var existing = await _context.Customers.AnyAsync(c =>
                c.FirstName == dto.FirstName &&
                c.LastName == dto.LastName &&
                c.Dob == dto.DOB &&
                c.Phone == dto.Phone &&
                c.Email == dto.Email
            );

            if (existing)
            {
                return BadRequest("Customer already exists.");
            }

            // ✅ STEP 2: Create object (INCLUDING address fields)
            var customer = new Customer
            {
                FirstName = dto.FirstName,
                MiddleName = dto.MiddleName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Dob = dto.DOB,

                // 🔽 Address fields (NOT part of uniqueness)
                AddressLine1 = dto.AddressLine1,
                AddressLine2 = dto.AddressLine2,
                City = dto.City,
                State = dto.State,
                Country = dto.Country,
                PostalCode = dto.PostalCode,

                 CustomerTypeId = dto.CustomerTypeId,

                //CreatedAt = DateTime.UtcNow
            };

            // ✅ STEP 3: Save
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            //return Ok(customer); //❌ returning entity/everything
            return Ok(dto);// returns only dto

        }
    }
}