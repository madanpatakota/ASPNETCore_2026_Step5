using Microsoft.AspNetCore.Mvc;
using Step5.Interfaces;
using Step5.Models;

namespace Step5.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UsersController :ControllerBase
    {

        private readonly IUserService _userService;


        public UsersController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpGet]
        [Route("GetUsers")]
        public IActionResult GetUsers()
        {

            List<User> users = _userService.GetUsers();   // rahul , priya , arjun
            return Ok(users);
        }



        //http://localhost:5186/api/users/getusers
        [HttpGet]
        [Route("GetUsersWithHttp")]
        public IActionResult GetUsersWithHttp()
        {

            //HttpRequest request = HttpContext.Request;

            //if(request.IsHttps  == false)
            //{
            //    string url = "https://localhost:7108/api/users/getusers";

            //    return RedirectPreserveMethod(url);
            //}

            
            List<User> users = _userService.GetUsers();   // rahul , priya , arjun
            return Ok(users);
        }



        //http://localhost:5186/api/users/getusers1
        [HttpGet]
        [Route("GetUsersWithHttp1")]
        public IActionResult GetUsersWithHttp1()
        {

            //HttpRequest request = HttpContext.Request;

            //if (request.IsHttps == false)
            //{
            //    string url = "https://localhost:7108/api/users/getusers";

            //    return RedirectPreserveMethod(url);
            //}


            List<User> users = _userService.GetUsers();   // rahul , priya , arjun
            return Ok(users);
        }



        //1000




    }
}
