namespace UserManagementAPI.Models;

// موديل المستخدم
public class User
{
    // المعرّف الفريد
    public int Id { get; set; }

    // اسم المستخدم
    public string Name { get; set; } = "";

    // عمر المستخدم
    public int Age { get; set; }

    // البريد الإلكتروني
    public string Email { get; set; } = "";
}