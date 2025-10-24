using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagmentSystem;

public class UserService
{

    private readonly AppDbContext _appDbContext;

    public UserService()
    {
        _appDbContext = new AppDbContext();
    }


    public void CreateUser(User user)
    {


        bool isExist = false;
        User[] newUsers = new User[_appDbContext.Users.Length + 1];

        for (int i=0; i<_appDbContext.Users.Length; i++)
        {
            if (_appDbContext.Users[i].Id == user.Id)
            {
                isExist = true;
                break;
            }
        }
        if (isExist)
        {
            Console.WriteLine("User artiq movcutdur");
            return;
        }
       
            for (int i = 0; i < _appDbContext.Users.Length; i++)
            {
                newUsers[i] = _appDbContext.Users[i];
            }

            newUsers[newUsers.Length - 1] = user;

            _appDbContext.Users = newUsers;

        Console.WriteLine("User ugular elve edildi");

    }

    public void GetUserById(int id)
    {
        //User user = _appDbContext.Users[id-1];
        //UserInfo(user);

        for (int i = 0; i < _appDbContext.Users.Length; i++) 
        {
            if (_appDbContext.Users[i].Id == id) 
            { 
                UserInfo(_appDbContext.Users[i]);
            }
        } 
    }

    public void GetAllUser()
    {
        for (int i = 0; i < _appDbContext.Users.Length; i++)
        {
            UserInfo(_appDbContext.Users[i]);
        }
    }

    public void UserInfo(User user)
    {
        Console.WriteLine($" ID: {user.Id}  , Username: {user.Name} , Email: {user.Email} , Password: {user.Password} , Age: {user.Age} ");
    }

    public void DeleteUser(int id) 
    {
        //for (int i = 0; i < _appDbContext.Users.Length; i++)
        //{
        //    if (_appDbContext.Users[i].Id == id)
        //    {
        //        continue;
        //    }
        //}

        User[] newUsersArr = new User[_appDbContext.Users.Length-1];
        
        for(int i = 0; i<_appDbContext.Users.Length; i++)
        {
            if (_appDbContext.Users[i].Id != id) 
            {
                newUsersArr[i] = _appDbContext.Users[i];
            }
        }

        _appDbContext.Users = newUsersArr;

        Console.WriteLine("User silindi");
    }

}
