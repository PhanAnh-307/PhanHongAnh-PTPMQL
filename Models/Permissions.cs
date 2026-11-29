namespace DemoMVC.Models;

public static class Permissions
{
    public static class Student
    {
        public const string View = "Permissions.Student.View";
        public const string Create = "Permissions.Student.Create";
        public const string Edit = "Permissions.Student.Edit";
        public const string Delete = "Permissions.Student.Delete";
    }

    public static List<(string Value, string Name)> GetAll()
    {
        return new List<(string, string)>
        {
            (Student.View, "Xem danh sách sinh viên"),
            (Student.Create, "Thêm sinh viên"),
            (Student.Edit, "Sửa sinh viên"),
            (Student.Delete, "Xóa sinh viên")
        };
    }
}
