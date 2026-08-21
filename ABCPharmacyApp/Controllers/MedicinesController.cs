using ABCPharmacyApp.DataModel;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ABCPharmacyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicinesController : ControllerBase
    {
        private readonly string _filePath = Path.Combine(Directory.GetCurrentDirectory(), "medicines.json");

        private async Task<List<Medicine>> ReadFromJsonAsync()
        {
            // If the file doesn't exist yet, it returns an empty list instantly
            if (!System.IO.File.Exists(_filePath))
            {
                return new List<Medicine>();
            }
            var jsonString = await System.IO.File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<Medicine>>(jsonString) ?? new List<Medicine>();
        }

        private async Task WriteToJsonAsync(List<Medicine> medicines)
        {
            var jsonString = JsonSerializer.Serialize(medicines, new JsonSerializerOptions { WriteIndented = true });
            await System.IO.File.WriteAllTextAsync(_filePath, jsonString);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var medicines = await ReadFromJsonAsync();
            return Ok(medicines);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Medicine newMedicine)
        {
            var medicines = await ReadFromJsonAsync();
            newMedicine.Id = medicines.Count > 0 ? medicines[medicines.Count - 1].Id + 1 : 1;
            medicines.Add(newMedicine);

            // This saves the data directly into your local JSON file
            await WriteToJsonAsync(medicines);
            return Ok(newMedicine);
        }
    }
}