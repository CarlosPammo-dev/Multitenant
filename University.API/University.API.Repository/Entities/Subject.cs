using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University.API.Repository.Entities
{
    public class Subject : EntityBase
    {
        public string Name { get; set; }
        public int Credits { get; set; }
    }
}
