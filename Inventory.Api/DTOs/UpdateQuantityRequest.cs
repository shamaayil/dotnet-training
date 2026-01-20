using System.ComponentModel.DataAnnotations;

namespace Inventory.Api.DTOs;

public class UpdateQuantityRequest
{
    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }
}
