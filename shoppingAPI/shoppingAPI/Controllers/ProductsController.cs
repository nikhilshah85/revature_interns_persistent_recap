using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using shoppingAPI.Models;
using System.Net;
namespace shoppingAPI.Controllers
{

    
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors]
    public class ProductsController : ControllerBase
    {

        Products pObj;

        public ProductsController(Products pObjRef)
        {
            pObj = pObjRef;
        }

        [HttpGet]
        [Route("product")]
        public IActionResult GetProducts()
        {         
            var data = pObj.GetAllProducts();
            return Ok(data); // methods here will always return a value and status Code
        }

        [HttpGet]//this is by default, it is ok if you skip this
        [Route("product/{pid}")]
        public IActionResult GetProductById(int pid)
        {
            try
            {
              
                var data = pObj.GetProductById(pid);
                return Ok(data);
            }
            catch (Exception ex) 
            {
                return NotFound(ex.Message);
            }
        }
        
        [HttpPost]
        [Route("product/add")]
        public IActionResult AddProduct(Products p)
        {
            try
            {
             
                var addResult = pObj.AddProduct(p);
                return Created("", addResult);
            }
            catch (Exception ex) 
            {
                    return BadRequest(ex.Message);
            }        
           
        }


        [Authorize]
        [Route("product/delete/{pid}")]
        [HttpDelete]
        public IActionResult DeleteProduct(int pid)
        {
            try
            {
            
                var deleteResult = pObj.DeleteProduct(pid);
                return Ok(deleteResult);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut]
        public IActionResult PutProduct(int id,Products p) 
        {
            try
            {
              
                var updateResult = pObj.UpdateProduct(id, p);
                return Ok(updateResult);
            }
            catch (Exception ex) 
            {
                return BadRequest(ex.Message);
            }
           
        
        }
    
    }
}
