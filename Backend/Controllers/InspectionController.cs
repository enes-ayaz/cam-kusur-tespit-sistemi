using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CamKontrol.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InspectionController : ControllerBase
    {
        private readonly string _dbFilePath = Path.Combine(Path.GetTempPath(), "camkontrol_veritabani.json");
        private static readonly object _kilit = new object();

        public class AnalizSonucu
        {
            public int Id { get; set; }
            public string Tarih { get; set; }
            public bool KusurluMu { get; set; }
            public int ToplamKusurSayisi { get; set; }
        }

        public class VeriTabaniIstegi
        {
            public int KusurSayisi { get; set; }
            public string Detaylar { get; set; }
        }

        private List<AnalizSonucu> VerileriOku()
        {
            lock (_kilit)
            {
                if (!System.IO.File.Exists(_dbFilePath)) return new List<AnalizSonucu>();
                var json = System.IO.File.ReadAllText(_dbFilePath);
                return JsonSerializer.Deserialize<List<AnalizSonucu>>(json) ?? new List<AnalizSonucu>();
            }
        }

        private void VerileriYaz(List<AnalizSonucu> veriler)
        {
            lock (_kilit)
            {
                var json = JsonSerializer.Serialize(veriler, new JsonSerializerOptions { WriteIndented = true });
                System.IO.File.WriteAllText(_dbFilePath, json);
            }
        }

        [HttpPost("kaydet")]
        public IActionResult Kaydet([FromBody] VeriTabaniIstegi istek)
        {
            try
            {
                if (istek == null) return BadRequest();
                var veriler = VerileriOku();
                int yeniId = veriler.Any() ? veriler.Max(v => v.Id) + 1 : 1;

                var yeniKayit = new AnalizSonucu
                {
                    Id = yeniId,
                    Tarih = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"),
                    KusurluMu = istek.KusurSayisi > 0,
                    ToplamKusurSayisi = istek.KusurSayisi
                };

                veriler.Add(yeniKayit);
                VerileriYaz(veriler);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // Arayüzdeki tablo için sadece son 5 kaydı veren kanal
        [HttpGet("gecmis")]
        public IActionResult GecmisiGetir()
        {
            try
            {
                var veriler = VerileriOku();
                var gecmis = veriler.OrderByDescending(v => v.Id).Take(5).ToList();
                return Ok(gecmis);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // YENİ: PDF Raporu için tüm geçmişi eksiksiz veren kanal
        [HttpGet("tum-gecmis")]
        public IActionResult TumGecmisiGetir()
        {
            try
            {
                var veriler = VerileriOku();
                var tumGecmis = veriler.OrderByDescending(v => v.Id).ToList();
                return Ok(tumGecmis);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}