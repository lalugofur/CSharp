using Microsoft.AspNetCore.Mvc;

namespace BelajarASPNET.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SahamController : ControllerBase
{
    // GET: api/saham
    [HttpGet]
    public IActionResult GetAll()
    {
        var data = new List<object>
        {
            new { Kode = "BBCA", Nama = "BCA", Harga = 9500 },
            new { Kode = "BBRI", Nama = "BRI", Harga = 4500 },
            new { Kode = "TLKM", Nama = "Telkom", Harga = 3200 },
            new { Kode = "ASII", Nama = "Astra", Harga = 5800 },
        };
        return Ok(data);
    }

    // GET: api/saham/BBCA
    [HttpGet("{kode}")]
    public IActionResult GetByKode(string kode)
    {
        var data = new { Kode = kode.ToUpper(), Nama = "BCA", Harga = 9500 };
        return Ok(data);
    }

    // POST: api/saham
    [HttpPost]
    public IActionResult Create([FromBody] SahamRequest request)
    {
        return Ok(new {
            Message = "Saham berhasil ditambahkan",
            Data = request
        });
    }

    // PUT: api/saham/BBCA
    [HttpPut("{kode}")]
    public IActionResult Update(string kode, [FromBody] SahamRequest request)
    {
        return Ok(new {
            Message = $"Saham {kode.ToUpper()} berhasil diupdate",
            Data = request
        });
    }

    // DELETE: api/saham/BBCA
    [HttpDelete("{kode}")]
    public IActionResult Delete(string kode)
    {
        return Ok(new {
            Message = $"Saham {kode.ToUpper()} berhasil dihapus"
        });
    }
}

public class SahamRequest
{
    public string Kode { get; set; }
    public string Nama { get; set; }
    public double Harga { get; set; }
}