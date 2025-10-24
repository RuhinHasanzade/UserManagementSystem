namespace UserManagmentSystem;

internal class Program
{
    static void Main(string[] args)
    {
        //UserService userService = new UserService();
        //User user1 = new User(1,"Ruhin","32DASD@","12345",19);
        //User user2 = new User(1, "Aysel", "eqweqweq", "31231", 19);
        //userService.CreateUser(user1);
        //userService.CreateUser(user2);
        ////userService.UserInfo(user1);
        ////userService.UserInfo(user2);
        //userService.GetAllUser();
        //userService.GetUserById(1);

        UserService service = new UserService();
        Util.RunMenu(service);


    }
}
