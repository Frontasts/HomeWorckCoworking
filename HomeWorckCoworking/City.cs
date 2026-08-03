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

        public bool AddCoworking(string nameCoworking)
        {
            if (nameCoworking == null || nameCoworking == string.Empty)
            {
                return false;
            }

            Coworking coworking = new Coworking(nameCoworking);
            _coworking.Add(coworking);

            return true;
        }
        
        public bool GetNameCoworkingAt(int index, out string nameCoworking)
        {
            if (_coworking.Count() - 1 < index || index == null || index < 0)
            {
                nameCoworking = "";
                return false;
            }

            nameCoworking = _coworking[index].GetName();
            return true;
        }

        public bool DeleteCoworking(string coworkingName)
        {
            if (coworkingName == null || coworkingName == string.Empty)
            {
                return false;
            }

            foreach (Coworking coworking in _coworking)
            {
                if (coworking.GetName() == coworkingName)
                {
                    _coworking.Remove(coworking);
                    return true;
                }
            }

            return false;
        }

        public bool AddFreelancerToCoworking(string coworkingName, Freelancer freelancer)
        {
            if (coworkingName == null || coworkingName == string.Empty)
            {
                return false;
            }

            if (freelancer == null)
            {
                return false;
            }

            foreach (Coworking coworking in _coworking)
            {
                if (coworking.GetName() == coworkingName)
                {
                    coworking.AddFreelancer(freelancer);
                    return true;
                }
            }

            return false;
        }

        public bool DeleteFreelancerFromCoworking(string coworkingName, string freelancerName)
        {
            if (coworkingName == null || coworkingName == string.Empty)
            {
                return false;
            }
            if (freelancerName == null || freelancerName == string.Empty)
            {
                return false;
            }

            foreach (Coworking coworking in _coworking)
            {
                if (coworking.GetName() == coworkingName)
                {
                    coworking.DeleteFreelancer(freelancerName);
                    return true;
                }
            }

            return false;
        }

        public void DeleteFreelancerFromAllCoworking(string freelancerName)
        {
            if (freelancerName == null || freelancerName == string.Empty)
            {
                return;
            }

            foreach (Coworking coworking in _coworking)
            {
                coworking.DeleteFreelancer(freelancerName);
            }
        }

        public List<Freelancer> GetAllFreelancerFromCoworking(string coworkingName)
        {
            if (coworkingName == null || coworkingName == string.Empty)
            {
                return null;
            }

            foreach (Coworking coworking in _coworking)
            {
                if (coworking.GetName() == coworkingName)
                {
                    List<Freelancer> freelancers = coworking.GetCopyFreelancerList();
                    return freelancers;
                }
            }

            return null;
        }

        public string GetName()
        {
            return _name;
        }
    }
}
