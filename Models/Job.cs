using System;

namespace JobSeekerPoratal
{
    public class Job
    {
        //fields
        private string _title;
        private string _description;
        private string _location;
        private List<string> _tags;
        private Employer _employer;
        private List<Application> _application = new List<Application>();

        //constractor
        public Job(string title, string description, string location, List<string> tags, Employer employer)
        {
            _title = title;
            _description = description;
            _location = location;
            _tags = tags;
            _employer = employer;
        }

        //properties
        public string Title
        {
            get {return _title;}
            set {_title = value;}
        }
        public string Description
        {
            get {return _description;}
            set {_description = value;}
        }
        public string Location
        {
            get {return _location;}
            set {_location = value;}
        }
        public List<string> Tags
        {
            get {return _tags;}
            set {_tags = value;}
        }
        public Employer Employer
        {
            get {return _employer;}
            set {_employer = value;} 
        }
        public List<Application> Applications
        {
            get {return _application;}
            set {_application = value;}
        }

        //methods
        public void ReceiveApplication(Application app)
        {
            _application.Add(app);
        }
        public override string ToString()
        {
            return $"{Title} at {Employer.Name} - {Location}";
        }
    }
}