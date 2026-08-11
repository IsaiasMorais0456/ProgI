using System;
using System.Collections.Generic;
using System.Text;
using Repository.VirtualDatabase;

namespace Repository.Seeds
{
    public static class CategorySeeds
    {
        public static void Seed()
        {
            MyData.Categories.AddRange(new List<Model.Category>
            {
                new Model.Category { Id = 1, Name = "Eletrônicos" },
                new Model.Category { Id = 2, Name = "Roupas" },
                new Model.Category { Id = 3, Name = "Alimentos" },
                new Model.Category { Id = 4, Name = "Livros" },
                new Model.Category { Id = 5, Name = "Móveis" }
            });
        }
    }
}
