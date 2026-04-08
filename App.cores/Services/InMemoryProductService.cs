using App.cores.Contracts;
using App.cores.Models;
using App.cores.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.cores.Services
{
    public class InMemoryProductService : IProductService
    {
        private List<Products> _products;
        public InMemoryProductService()
        {
            _products = new List<Products>();
            GenerateFakeProducts();
        }
        public Products Add(Products product)
        {
            throw new NotImplementedException();
        }
        public bool UPdate(Products product)
        {
            return false;
        }
        public bool Delete(String id)
        {
            return false;
        }
        public Products GetById(String id)
        {
            throw new NotImplementedException();
        }
        public List<Products> GetAll()
        {
            return _products.OrderBy(p => p.Name).ToList();
        }
        public List<Products> Search(string text, ProductCategoryEnum? category, ProductStatusEnum? status)
        {
            throw new NotImplementedException();
        }
        private void GenerateFakeProducts()
        {
            _products.Clear();
            _products.Add(new Products
            {
                Id = GenerateId(),
                Name = "Laptop",
                Category = ProductCategoryEnum.Electronics,
                Price = 1500.00m,
                Stock = 10,
                Status = ProductStatusEnum.Active
            });

            _products.Add(new Products
            {
                Id = GenerateId(),
                Name = "USB-C Cable",
                Category = ProductCategoryEnum.Electronics,
                Price = 1200m,
                Stock = 18,
                Status = ProductStatusEnum.Active
            });
        }
        private string GenerateId()
        {
            // e.g., P-1A2B3C
            return "P" + Guid.NewGuid().ToString().Substring(0, 6);
        }
    }
}
