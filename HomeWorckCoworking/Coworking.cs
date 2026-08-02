using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorckCoworking
{
    public class Coworking
    {
        private string _name;
        private List<Freelancer> _frencers;

        public Coworking(string name)
        {
            _name = name;
            _frencers = new List<Freelancer>();
        }

        public bool GetFrelancerNameAt(int index, out string frelancerName)
        {
            if (_frencers.Count() < index || index == null || index < 0)
            {
                frelancerName = "";
                return false;
            }

            frelancerName = _frencers[index].GetName();
            return true;
        }

        public string GetName()
        {
            return _name;
        }
    }
}
