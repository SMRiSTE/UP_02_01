namespace ShevchenkoBicycleDriveApp
{
    public class Core
    {
        public static ShevchenkoBicycleDriveDBEntities Context = new ShevchenkoBicycleDriveDBEntities();
        public static User CurrentUser { get; set; }
    }
}