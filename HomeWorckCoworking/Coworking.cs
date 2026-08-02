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
        private List<Freelancer> _freelancers;

        public Coworking(string name)
        {
            _name = name;
            _freelancers = new List<Freelancer>();
        }

        public bool AddFreelancer(Freelancer freelancer)
        {
            if (freelancer == null)
            {
                return false;
            }

            _freelancers.Add(freelancer);
            return true;
        }

        public bool DeleteFreelancer(string freelancerName)
        {
            foreach (Freelancer freelancer in _freelancers)
            {
                if (freelancer.GetName() == freelancerName)
                {
                    _freelancers.Remove(freelancer);
                    return true;
                }
            }

            return false;
        }

        public List<Freelancer> GetCopyFreelancerList()
        {
            int freelancersLenght = _freelancers.Count;

            Freelancer[] tempArrayFreelancers = new Freelancer[freelancersLenght];

            _freelancers.CopyTo(tempArrayFreelancers);
            List<Freelancer> freelansers = tempArrayFreelancers.ToList();

            return freelansers;
        }

        public bool GetFrelancerNameAt(int index, out string frelancerName)
        {
            if (_freelancers.Count() < index || index == null || index < 0)
            {
                frelancerName = "";
                return false;
            }

            frelancerName = _freelancers[index].GetName();
            return true;
        }

        public string GetName()
        {
            return _name;
        }
    }
}
