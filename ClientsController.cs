using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace TELE3.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly DbService _db;
        public ClientsController(DbService db) => _db = db;

        [HttpGet]
        public IActionResult GetAll()
        {
            var dt = _db.Select("SELECT k.ID_klienta, k.Familiya, k.Imya, k.Nomer_telefona, t.Nazvanie FROM TEL_Klienty k JOIN TEL_Tarify t ON k.ID_tarifa=t.ID_tarifa");
            var list = dt.Rows.Cast<DataRow>().Select(r => new ClientDto
            {
                Id = (int)r["ID_klienta"],
                Familiya = r["Familiya"].ToString(),
                Imya = r["Imya"].ToString(),
                Phone = r["Nomer_telefona"].ToString(),
                Tarif = r["Nazvanie"].ToString()
            }).ToList();
            return Ok(list);
        }

        [HttpPost]
        public IActionResult Create([FromBody] ClientDto dto)
        {
           
            if (string.IsNullOrWhiteSpace(dto.Familiya) || string.IsNullOrWhiteSpace(dto.Pasport))
            {
                return BadRequest(new { error = "Фамилия и Паспорт обязательны для заполнения!" });
            }

            _db.Execute(@"INSERT INTO TEL_Klienty (Familiya, Imya, Otchestvo, Pasport, Adres, Nomer_telefona, ID_tarifa) 
                  VALUES (@f, @i, @o, @p, @a, @ph, @t)",
                new SqlParameter("@f", dto.Familiya),
                new SqlParameter("@i", dto.Imya ?? ""),
                new SqlParameter("@o", dto.Otchestvo ?? ""),
                new SqlParameter("@p", dto.Pasport),
                new SqlParameter("@a", dto.Adres ?? ""),
                new SqlParameter("@ph", dto.Phone ?? ""),
                new SqlParameter("@t", dto.TariffId)); 

            return Ok(new { message = "Клиент добавлен" });
        }
    }
}