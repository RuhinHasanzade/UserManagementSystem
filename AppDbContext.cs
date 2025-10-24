using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagmentSystem
{
    public class AppDbContext
    {
        public  User[] Users { get; set; }

        public AppDbContext() 
        { 
            Users = new User[0];
                
        }
    }
}
