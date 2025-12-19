using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ProductType:BaseEntity<int>
    {
        //id
        public string Name { get; set; }

        // Navigational Property Many [produncts]

    }

}
