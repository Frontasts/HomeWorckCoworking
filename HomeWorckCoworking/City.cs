using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorckCoworking
{
    public class City
    {
        private string _name;
        private List<Coworking> _coworking;

        public City(string name, List<Coworking> coworking)
        {
            _name = name;
            _coworking = coworking;
        }

        public City(string name)
        {
            _name = name;
            _coworking = new List<Coworking>();
        }

        public string GetName()
        {
            return _name;
        }
    }
}
