using System;
using System.Collections.Generic;
using System.Text;

namespace EF_H5.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        public int? OrderId { get; set; }
        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Price: {Price}, OrderId: {OrderId}";
        }
    }
}
