namespace Rara.Loyalty.Application.Permissions;

using System.Reflection;

public static class Permission
{
    public static class Branches
    {
        public const string View = "Branches.View";
        public const string Manage = "Branches.Manage";
        public const string Create = "Branches.Create";
    }

    public static class Users
    {
        public const string View = "Users.View";
        public const string Manage = "Users.Manage";
        public const string Create = "Users.Create";
    }

    public static class Roles
    {
        public const string View = "Roles.View";
        public const string Manage = "Roles.Manage";
        public const string Create = "Roles.Create";
    }

    public static class Reports
    {
        public const string View = "Report.View";
    }

    public static IEnumerable<string> All()
    {
        return typeof(Permission)
            .GetNestedTypes()
            .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static))
            .Select(field => field.GetValue(null)!.ToString()!)
            .Cast<string>();
    }
}
