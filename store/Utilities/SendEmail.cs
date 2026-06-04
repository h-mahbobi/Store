using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

public class SendEmail
{
    //go to this address and enable :https://myaccount.google.com/lesssecureapps

    //public static void Send(string To, string From, string pass, string Subject, string Body)
    //{

    //    MailMessage mail = new MailMessage();

    //    mail.From = new MailAddress(From, Subject);
    //    mail.To.Add(To);
    //    mail.Subject = Subject;
    //    mail.Body = Body;
    //    mail.IsBodyHtml = true;
    //    SmtpClient sc = new SmtpClient("smtp.gmail.com");
    //    NetworkCredential nc = new NetworkCredential(From, pass);//username doesn't include @gmail.com
    //    sc.UseDefaultCredentials = true;
    //    sc.Credentials = nc;
    //    sc.EnableSsl = true;
    //    sc.Port = 587;
    //    sc.Send(mail);

    //}


    public static void MailSender(string to, string from, string pass, string title, string subject, string Body)
    {
        System.Net.Mail.MailMessage sMail = new System.Net.Mail.MailMessage();
        sMail.To.Add(to);
        // System.Net.Mail.MailAddress fromm = new System.Net.Mail.MailAddress("info@sisholding.com", "FSP CLUB");
        System.Net.Mail.MailAddress fromm = new System.Net.Mail.MailAddress(from, title);
        sMail.From = fromm;
        sMail.Subject = subject;
        sMail.Body = Body;
        sMail.BodyEncoding = System.Text.Encoding.UTF8;
        System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient();
        smtp.Host = store.Configuration.StoreSettings.SmtpHost;
        sMail.IsBodyHtml = true;
        //smtp.Port = 587;
        smtp.Credentials = new System.Net.NetworkCredential(from, pass);
        smtp.Send(sMail);
    }
}
