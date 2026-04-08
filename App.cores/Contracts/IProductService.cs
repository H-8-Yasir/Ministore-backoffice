using App.cores.Models;
using App.cores.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.cores.Contracts
{
    public interface IProductService
    {
        public Products Add(Products product);
        public bool UPdate(Products product);
        public bool Delete(String id);
        public Products GetById(String id);
        public List<Products> GetAll();
        public List<Products> Search(string text, ProductCategoryEnum? category, ProductStatusEnum? status);
        // public bool Exists(String id);
    }
}
