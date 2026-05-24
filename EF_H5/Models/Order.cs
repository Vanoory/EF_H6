using System;
using System.Collections.Generic;
using System.Text;

namespace EF_H5.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string? CustomerName { get; set; }
        public DateTime? OrderDate { get; set; }
        public List<Product>? Products { get; set; } = [];
        public override string ToString()
        {
            return $"Id: {Id}, CustomerName: {CustomerName}, OrderDate: {OrderDate}";
        }
    }
}
