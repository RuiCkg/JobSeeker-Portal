using System;

namespace JobSeekerPoratal
{
    public abstract class User
    {
        //fields
        private int _userID;
        private string _name;
        private string _email;
        private string _password;

        //constractor
        public User(int id, string name, string email, string password)
        {
            _userID = id;
            _name = name;
            _email = email;
            _password = password;
        }

        //properties
        public int UserID
        {
            get {return _userID;}
            set {_userID = value;}
        }
        public string Name
        {
            get {return _name;}
            set {_name = value;}
        }
        public string Email
        {
            get {return _email;}
            set {_email = value;}
        }
        public string Password
        {
            get {return _password;}
            set {_password = value;}
        }

        //Authentication for password
        public bool Authentication(string password)
        {
            return _password == password;
        }

        //method
        public abstract void ViewJobs(List<Job> jobs);
    }
}

