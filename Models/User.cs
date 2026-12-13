using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("BusinessLayer")]
[assembly: InternalsVisibleTo("DataAccessLayer")]

namespace Models
{
    public struct stUser
    {
        public enum enMode { AddNew, Update }
        public int UserID;
        public string UserName;
        public string Password;
        public int PersonID;
        public stPerson Person;
        public bool IsActive;
        internal enMode Mode;
    }
}
