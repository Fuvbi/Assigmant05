using Assigmant05.Question01;
using Assigmant05.Question02;
using Assigmant05.Question03;

namespace Assigmant05
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 01:
            //ICircle circle = new Circle() {Radius=4.66 };
            //circle.DisplayShapeInfo();

            //IRectangle rectangle = new Rectangle()
            //{
            //    Width = 10.2,
            //    Height = 22.1
            //};

            //rectangle.DisplayShapeInfo();





            #endregion

            #region Question 02:

            //IAuthenticationService authService = new BasicAuthenticationService();

            //bool isAuthenticated = authService.AuthenticateUser("Ahmed_Admin", "12345");


            //if (isAuthenticated)
            //{

            //    authService.AuthorizeUser("Ahmed_Admin", "Administrator");

            //}
            //else
            //{
            //    Console.WriteLine("Invalid username or password.");
            //}

            //if (authService.AuthorizeUser("admin", "Admin"))
            //    Console.WriteLine("User authorized for Admin role.");

            //else
            //{
            //    Console.WriteLine("Invalid credentials.");

            //}





            #endregion


            #region Question 03:
            INotificationService emailService = new EmailNotificationService();
            INotificationService smsService = new SmsNotificationService();
            INotificationService pushService = new PushNotificationService();

            emailService.SendNotification("mohamed@example.com", "Welcome Mohamed!");
            smsService.SendNotification("+20123456789", "Your code is 1234");
            pushService.SendNotification("User123", "You have a new message!");


            #endregion







        }
    }
}
