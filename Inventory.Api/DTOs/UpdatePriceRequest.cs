using System.ComponentModel.DataAnnotations;

namespace Inventory.Api.DTOs;

public class UpdatePriceRequest
{
    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }
}
