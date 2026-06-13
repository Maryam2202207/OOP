using System;
using System.Security.Principal;

class User
{
    public string Username, Email;
    public int Age;

    public User(string u, string e, int a)
    {
        Username = u;
        Email = e;
        Age = a;
    }

    public virtual void Login()
    {
        Console.WriteLine("User login");
    }

    public void Logout()
    {
        Console.WriteLine("User logout");
    }

    public void Show()
    {
        Console.WriteLine(Username + " " + Email + " " + Age);
    }
}

class Admin : User
{
    public string Phone;

    public Admin(string u, string e, int a, string p)
        : base(u, e, a)
    {
        Phone = p;
    }

    public override void Login()
    {
        Console.WriteLine("Admin login");
    }

    public void Products()
    {
        Console.WriteLine("Add / Edit / Show products");
    }
}

class Program
{
    static void Main()
    {
        User u = new User("Ali", "ali@gmail.com", 20);
        u.Login();
        u.Show();
        u.Logout();

        Console.WriteLine("-----");

        Admin a = new Admin("Ahmed", "ahmed@gmail.com", 30, "0300");
        a.Login();
        a.Show();
        a.Products();
        a.Logout();
    }
}


User class banti hai
username, email, age store hota hai
Login(), Logout(), ShowDetails() methods hotay hain
Admin class User se inherit karti hai
Admin ke paas User ki sari properties/methods aa jati hain
extra cheezen: Role, Phone
extra methods: product wali actions
Method overriding
Admin apna Login() bana leta hai
jab admin.Login() call hota hai → “Admin is logged in” print hota hai
Main function
pehle User ka object banta hai → normal user flow run hota hai
phir Admin ka object banta hai → admin ka extended flow run hota hai


Easy Concept Yaad Rakh:
User = normal account
Admin = special user (inherit User)
override Login = admin ka different login message
Main = objects banake functions call