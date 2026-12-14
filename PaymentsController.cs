using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace TELE3.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly DbService _db;
        public PaymentsController(DbService db) => _db = db;

        [HttpPost]
        public IActionResult Create(int clientId, decimal sum)
        {
            _db.Execute("INSERT INTO TEL_Plategi (ID_klienta, Data_platezha, Summa) VALUES (@id, GETDATE(), @sum)",
                new SqlParameter("@id", clientId), new SqlParameter("@sum", sum));
            return Ok(new { message = "Платеж принят" });
        }
    }
}