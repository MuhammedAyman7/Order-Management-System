using MediatR;
using OMS_Application.Common;
using OMS_Application.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Products.Commands.UpdateProduct
{
    public class UpdateProductCommand : IRequest<ResultResponse<ProductDto>>
    {
        [JsonIgnore]
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public required string Name { get; set; }
        public string? Description { get; set; }
        [Range(typeof(decimal), "0.01", "999999.99")]
        public required decimal Price { get; set; }
        [Range(0, int.MaxValue)]
        public required int StockQuantity { get; set; }
    }
}
