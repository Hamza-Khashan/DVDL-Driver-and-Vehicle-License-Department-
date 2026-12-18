using System.Data;
using DataAccessLayer;
using Models;

namespace BusinessLayer
{
    public class UserServices
    {
        public enum enLoginResult { Success, InvalidCredentials, Inactive }

        public stUser User;

        public UserServices()
        {
            User = new stUser();
            User.IsActive = true;
            User.Mode = stUser.enMode.AddNew;
        }

        private UserServices(stUser user)
        {
            User = user;
            User.Mode = stUser.enMode.Update;
        }

        public static DataTable GetAllUsers()
        {
            return UserDAL.GetUsers();
        }

        // 'password' (plain text) is required when adding a new user and ignored when updating.
        // To change an existing user's password use ChangePassword.
        public bool Save(string password = null)
        {
            switch (User.Mode)
            {
                case stUser.enMode.AddNew:
                    if (string.IsNullOrEmpty(password))
                        return false;
                    User.Password = PasswordHasher.Hash(password);
                    if (UserDAL.AddNewUser(ref User) == -1)
                        return false;
                    User.Mode = stUser.enMode.Update;
                    return true;

                case stUser.enMode.Update:
                    return UserDAL.UpdateUser(ref User);
            }
            return false;
        }

        public static UserServices Find(int userID)
        {
            stUser user = new stUser();
            return UserDAL.GetUserByID(userID, ref user) ? new UserServices(user) : null;
        }

        public static bool Delete(int userID)
        {
            return UserDAL.DeleteUser(userID);
        }

        public static bool IsUserNameExist(string userName, int userIDToExclude)
        {
            return UserDAL.IsUserNameExist(userName, userIDToExclude);
        }

        public static bool IsPersonAlreadyUser(int personID, int userIDToExclude)
        {
            return UserDAL.IsPersonAlreadyUser(personID, userIDToExclude);
        }

        // Inactive is reported only after the password is correct,
        // so it doesn't reveal which usernames exist.
        public static enLoginResult Login(string userName, string password, out UserServices user)
        {
            user = null;
            stUser found = new stUser();

            if (!UserDAL.GetUserByUserName(userName, ref found) || !PasswordHasher.Verify(password, found.Password))
                return enLoginResult.InvalidCredentials;

            if (!found.IsActive)
                return enLoginResult.Inactive;

            user = new UserServices(found);
            return enLoginResult.Success;
        }
        public static bool IsPasswordCorrect(int userID, string password)
        {
            stUser user = new stUser();
            bool userFound = UserDAL.GetUserByID(userID, ref user);

            if (userFound == false)
            {
                return false;
            }

            return PasswordHasher.Verify(password, user.Password);
        }

        public static bool ChangePassword(int userID, string oldPassword, string newPassword)
        {
            bool oldPasswordIsCorrect = IsPasswordCorrect(userID, oldPassword);

            if (oldPasswordIsCorrect == false)
            {
                return false;
            }

            string newPasswordHash = PasswordHasher.Hash(newPassword);
            return UserDAL.UpdatePassword(userID, newPasswordHash);
        }
    }
}
