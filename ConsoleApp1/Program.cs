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


