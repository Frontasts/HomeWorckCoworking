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
        private List<Freelancer> _frelancers;

        public Coworking(string name)
        {
            _name = name;
            _frelancers = new List<Freelancer>();
        }

        public bool GetFrelancerNameAt(int index, out string frelancerName)
        {
            if (_frelancers.Count() < index || index == null || index < 0)
            {
                frelancerName = "";
                return false;
            }

            frelancerName = _frelancers[index].GetName();
            return true;
        }

        public string GetName()
        {
            return _name;
        }
    }
}
