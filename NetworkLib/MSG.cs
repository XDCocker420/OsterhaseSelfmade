using Osterhase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkLib
{
    public class MSG
    {
        public enum Type { SEARCH, RESULT, INSERT, None };
        public Type MessageType { get; set; } = Type.None;
        public List<PersonModel> PersonModels { get; set; } = new List<PersonModel>();
        public PersonModel PersonModel { get; set; }
    }
}
