using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorckCoworking
{
    public class Freelancer
    {
        private string _name;

        public Freelancer(string name)
        {
            _name = name;
        }

        public string GetName()
        {
            return _name;
        }
    }
}
