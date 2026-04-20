using LKM01_Dzaky.Contexts;
using LKM01_Dzaky.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LKM01_Dzaky.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "admin")]
    public class AdminController
    {
        private string _constr;
        private AdminContext _context;

        public AdminController(IConfiguration configuration)
        {
            _constr = configuration.GetConnectionString("WebApiDatabase");
            _context = new AdminContext(_constr);
        }
    }
}
