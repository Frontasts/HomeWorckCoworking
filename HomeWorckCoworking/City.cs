using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorckCoworking
{
    public class City
    {
        private List<Coworking> _coworking;

        public City(List<Coworking> coworking)
        {
            _coworking = coworking;
        }

        public City()
        {
            _coworking = new List<Coworking>();
        }
    }
}
