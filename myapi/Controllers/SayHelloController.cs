using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using myapi.Services;

namespace myapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SayHelloController : ControllerBase
    {
        private readonly SayHelloService _service;

        public SayHelloController(SayHelloService service)
        {
            _service = service;
        }

        [HttpGet("{name}")]

        public string Greet(string name)
        {
            return $"Hello, {name}";
        } 
    
    }
}