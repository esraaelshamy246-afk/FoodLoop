using System.Collections.Generic;

namespace FoodLoop
{
    public class UserManager
    {

        public bool RegisterUser(User newUser)
        {
            foreach (User user in UserStore.Users)
            {
                if (user.Email.ToLower() == newUser.Email.ToLower())
                {
                    return false;
                }
            }

            UserStore.Users.Add(newUser);
            UserStore.SaveUsers();
            return true;
        }


        public User LoginUser(string email, string password)
        {
            foreach (User user in UserStore.Users)
            {
                if (user.Email.ToLower() == email.ToLower() &&
                    user.Password == password)
                {
                    return user;
                }
            }

            return null;
        }


        public User FindUserByEmail(string email)
        {
            foreach (User user in UserStore.Users)
            {
                if (user.Email.ToLower() == email.ToLower())
                {
                    return user;
                }
            }

            return null;
        }


        public List<User> GetAllUsers()
        {
            return UserStore.Users;
        }

    }
}