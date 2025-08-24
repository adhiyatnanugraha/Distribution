using LogisticalApi.Services.Interface;
using System.IO;
using System;
using MailKit.Net.Smtp;
using MimeKit;
using LogisticalApi.Dtos.Email;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models;
using LogisticalApi.Models.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using LogisticalApi.Models.Staff;
using System.Linq.Expressions;
using LogisticalApi.Helpers;

namespace ControlGlobalApi.Services
{
    public class MailgunService : IMailgunService
    {
        string Image = "https://i.ibb.co/GcLHgD7/email-Template.png";
        DateTime now = TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.Local);

        private string frontendUrl;
        private string backendUrl;

        public MailgunService(IOptions<EnvSettings> envSettings)
        {
            frontendUrl = envSettings.Value.FrontendURL;
            backendUrl = envSettings.Value.BackendURL;
        }

        public void SendMailgun(SendMailgunDto Mailgun, string Role)
        {
            MimeMessage mail = new MimeMessage();
            mail.From.Add(new MailboxAddress("", ""));
            mail.To.Add(new MailboxAddress("me", Mailgun.Email));

            // attachments
            var bodyBuilder = new BodyBuilder();
            mail.Subject = "Reset Password";
            switch (Mailgun.MailType)
            {
                case "forgotPassword":
                    mail.Subject = "Reset Password";
                    string forgotPassword = $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>Reset Password Email</title>
    <style>
        body {{
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
            background-color: #f4f4f4;
        }}

        .email-container {{
            background-color: #fff;
            margin: 20px auto;
            border-radius: 8px;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
            max-width: 600px;
            overflow: hidden;
        }}

        .email-body {{
            padding: 20px;
        }}

        .email-body p {{
            margin-top: 10px;
            margin-bottom: 0px;
            line-height: 1.6;
        }}

        .email-body a {{
            color: #1a73e8;
            text-decoration: none;
        }}

        .button-container {{
            text-align: center;
            margin-bottom: 45px;
            width: 100%;
        }}

        .button-style {{
            display: inline-block;
            padding: 10px 0;
            color: #fff !important;
            font-weight: 700;
            width: 100%;
            background: #1a73e8;
            border-radius: 5px;
            text-decoration: none;
        }}

        .text-best-regards {{
            margin-top: 35px;
            color: #8D99A5;
        }}

        .email-footer {{
            position: relative;
            text-align: center;
        }}

        .email-footer img {{
            width: 100%;
            height: auto;
        }}

        .footer-text {{
            position: absolute;
            bottom: 10px;
            left: 10px;
            color: white;
            font-size: 12px;
            text-align: left;
            padding: 10px;
            border-radius: 4px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            width: 35rem;
        }}

        .img-logo-footer {{
            width: 75px !important;
            height: 35px !important;
        }}

        .overlay {{
            position: absolute;
            bottom: 0;
            left: 0;
            right: 0;
            height: 100%;
            background-color: rgba(5, 40, 95, 0.5);
            /* Semi-transparan biru tua ifb-brand-v6 */
        }}
    </style>
</head>

<body>
    <div class=""email-container"">
        <div class=""email-body"">
            <!-- Name -->
            <p>Hi {Mailgun.FullName},</p>
            <p>Your have requested a password reset, click the button below to proceed:</p>
            <!-- Button -->
            <div class=""button-container"">
               <a href=""{backendUrl}/#/login?{Mailgun.Token}"" target=""_blank"" class=""button-style"">Create New Password</a>
            </div>
            <p>If you did not request a password reset, please disregard this email.<br>
                For any assistance, contact our support team at
                <a href=""mailto:dev@onebyone.io"">dev@onebyone.io</a>.<br>
                Thank you.
            </p>
            <div class=""text-best-regards"">
                Best Regards,<br>
                IFB Support Team
            </div>
        </div>
        <div class=""email-footer"">
            <!-- Image -->
            <img src=""https://assets.loglines.ai/images/ifb-images/ifb_emailtemplate.gif""
                alt=""IFB"">
        </div>
    </div>
</body>

</html>
";
                    bodyBuilder.HtmlBody = forgotPassword;
                    break;
                case "quotationRequest":
                    mail.Subject = "Quotation Request";
                    string quotationRequest = $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>Reset Password Email</title>
    <style>
        body {{
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
            background-color: #f4f4f4;
        }}
        .email-container {{
            background-color: #fff;
            margin: 20px auto;
            border-radius: 8px;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
            max-width: 600px;
            overflow: hidden;
        }}
        .email-body {{
            padding: 20px;
        }}
        .email-body p {{
            margin-top: 10px;
            margin-bottom: 0px;
            line-height: 1.6;
        }}
        .email-body a {{
            color: #1a73e8;
            text-decoration: none;
        }}
        .button-container {{
            text-align: center;
            margin-bottom: 45px;
            width: 100%;
        }}
        .button-style {{
            display: inline-block;
            padding: 10px 0;
            color: #fff !important;
            font-weight: 700;
            width: 100%;
            background: #1a73e8;
            border-radius: 5px;
            text-decoration: none;
        }}
        .text-best-regards {{
            margin-top: 35px;
            color: #8D99A5;
        }}
        .email-footer {{
            position: relative;
            text-align: center;
        }}
        .email-footer img {{
            width: 100%;
            height: auto;
        }}
        .footer-text {{
            position: absolute;
            bottom: 10px;
            left: 10px;
            color: white;
            font-size: 12px;
            text-align: left;
            padding: 10px;
            border-radius: 4px;
        }}
    </style>
</head>
<body>
    <div class=""email-container"">
        <div class=""email-body"">
            <!-- Name -->
            <p>Hi Christian,</p>
            <p>Your have requested a password reset, click the button below to proceed:</p>
            <!-- Button -->
            <div class=""button-container"">
                <a href=""{frontendUrl}/#/login?{Mailgun.Token}"" target=""_blank"" class=""button-style"">Create New Password</a>
            </div>
            <p>If you did not request a password reset, please disregard this email.<br>
            For any assistance, contact our support team at 
                <a href=""mailto:dev@onebyone.io"">dev@onebyone.io</a>.<br>
            Thank you.</p>
            <div class=""text-best-regards"">
                Best Regards,<br>
                LogLines Support Team
            </div>
        </div>
        <div class=""email-footer"">
            <!-- Image -->
            <img src=""https://upload.wikimedia.org/wikipedia/commons/thumb/1/1c/MAERSK_MC_KINNEY_M%C3%96LLER_%26_MARSEILLE_MAERSK_%2848694054418%29.jpg/1200px-MAERSK_MC_KINNEY_M%C3%96LLER_%26_MARSEILLE_MAERSK_%2848694054418%29.jpg"" alt=""IFB"">
            <div class=""footer-text"">
                <p>&copy; IFB International Freightbridge<br>
                Your Reliable Global Logistics Partner<br>
                <a href=""https://www.ifb.com"" style=""color: white; text-decoration: none;"">www.ifb.com</a></p>
            </div>
        </div>
    </div>
</body>
</html>

";
                    bodyBuilder.HtmlBody = quotationRequest;
                    break;
                case "welcomeUser":
                    mail.Subject = $"Welcome to IFB {Role} Portal";
                    string welcomeEmail = GetEmailTemplate(Mailgun.FullName, $"{frontendUrl}/#/login?token={Mailgun.Token}&email={Mailgun.Email}",Role);
                    bodyBuilder.HtmlBody = welcomeEmail;
                    break;
            }
            bodyBuilder.TextBody = "This is some plain text";
            mail.Body = bodyBuilder.ToMessageBody();

            // Send it!
            using (var client = new SmtpClient())
            {
                // XXX - Should this be a little different?
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                client.Connect("smtp.mailgun.org", 587, false);
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                client.Authenticate("", "");

                client.Send(mail);
                client.Disconnect(true);
            }
        }

        public string GetEmailTemplate(string user, string resetPasswordUrl, string role)
        {
            try
            {
                string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "welcomeEmailTemplate.html");
                string template = File.ReadAllText(templatePath);

                template = template.Replace("[User]", user);
                template = template.Replace("[Role]", role);
                template = template.Replace("https://google.com", resetPasswordUrl);
                template = template.Replace("[Support Email or Contact Info]", "");

                return template;
            }
            catch (Exception ex)
            {
                return GetFallbackWelcomeTemplate(user, resetPasswordUrl,role);
            }
        }
        private string GetFallbackWelcomeTemplate(string VendorName, string resetPasswordUrl,string Role)
        {
            return $@"
<!DOCTYPE html>
<html lang=""en"">

<head>
    <meta charset=""UTF-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <title>New Vendor Booking Notification</title>
    <link href=""https://fonts.googleapis.com/css2?family=Roboto:wght@300;400&display=swap"" rel=""stylesheet"" />
    <style>
        body {{
            font-family: 'Roboto', Helvetica, Arial, sans-serif;
            margin: 0;
            padding: 0;
            background-color: #f5f6f7;
        }}

        .container {{
            max-width: 644px;
            margin: 0 auto;
            background-color: #f3f8ff;
        }}

        .header {{
            background-image: url('https://ifb-prod.s3.eu-central-1.amazonaws.com/uploads/images/Email+Template+Header.png');
            background-size: cover;
            background-position: left;
            background-repeat: no-repeat;
            background-color: #063277;
            height: 100px;
            padding: 20px;
        }}

        .content {{
            padding: 30px;
            color: #465a6c;
            font-weight: 300;
            font-size: 16px;
        }}

        .content p {{
            margin-top: 0;
        }}

        .content p.title {{
            color: #05285f;
            font-weight: 400;
        }}

        .content .list-items {{
            padding-left: 0;
            list-style-type: none;
            color: #05285f;
            font-weight: 400;
            margin-top: 0;
        }}

        .action-list {{
            margin-top: 0;
        }}

        .btn {{
            display: inline-block;
            width: 200px;
            text-decoration: none;
            padding: 12px 0;
            font-weight: bold;
            border-radius: 4px;
            font-family: Arial, sans-serif;
            text-align: center;
            transition: background-color 0.3s ease, color 0.3s ease, border 0.3s ease;
        }}

        .btn-primary {{
            background-color: #063277;
            color: #ffffff !important;
            border: 1px solid #063277;
        }}

        .btn-primary:hover {{
            background-color: #05285f;
            color: #ffffff;
        }}

        .footer {{
            background-color: #D8E7FF;
            padding: 20px 30px;
            font-size: 14px;
            color: #06317784;
        }}

        .items-center {{
            display: flex !important;
            justify-content: center !important;
            align-items: center !important;
        }}
    </style>
</head>

<body>
    <div class=""container"">
        <div class=""header""></div>
        <div class=""content"">
            <p>Dear [Vendor Name],</p>
            <p>
                We’re pleased to inform you that your user account has been successfully created in the IFB {Role}
                Portal.
            </p>
            <p>
                To get started, please click the button below to <span style=""color: #05285f; font-weight: 400;"">update
                    your password.</span>
                If you have any issues accessing the portal or resetting your password, feel free to contact our support
                team at <span style=""color: #05285f; font-weight: 300;"">[Support Email or Contact Info].</span>
            </p>
            <p>Welcome aboard!</p>
            <p style=""margin-top: 50px;"">
                Best regards,<br />
                IFB Support Team</p>
            <div class=""items-center"" style=""margin-top: 40px; margin-bottom: 20px;"">
                <a href=""https://google.com"" target=""_blank"" class=""btn btn-primary"">
                    Update your password
                </a>
            </div>
        </div>
        <div class=""footer"">
            © OneByOne Pty Ltd 2025. <br />
            Connect and control with digital precision™
        </div>
    </div>
</body>

</html>

";
        }

        /*public string poStatusToOpenCompleteMessage(PoContainer p)
        {
            return $@"<!doctype html>
<html xmlns=""http://www.w3.org/1999/xhtml"" xmlns:v=""urn:schemas-microsoft-com:vml"" xmlns:o=""urn:schemas-microsoft-com:office:office"">

<head>
    <title>

    </title>
    <!--[if !mso]><!-- -->
    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"">
    <!--<![endif]-->
    <meta http-equiv=""Content-Type"" content=""text/html; charset=UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1"">
 

</head>

<body style=""background-color:#f9f9f9;"">


    <div style=""background-color:#f9f9f9;"">


        <!--[if mso | IE]>
      <table
         align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" style=""width:600px;"" width=""600""
      >
        <tr>
          <td style=""line-height:0px;font-size:0px;mso-line-height-rule:exactly;"">
      <![endif]-->


        <div style=""background:#f9f9f9;background-color:#f9f9f9;Margin:0px auto;max-width:600px;"">

            <table align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""background:#f9f9f9;background-color:#f9f9f9;width:100%;"">
                <tbody>
                    <tr>
                        <td style=""border-bottom:#f9f9f9 solid 5px;direction:ltr;font-size:0px;padding:20px 0;text-align:center;vertical-align:top;"">
                            <!--[if mso | IE]>
                  <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0"">
                
        <tr>
      
        </tr>
      
                  </table>
                <![endif]-->
                        </td>
                    </tr>
                </tbody>
            </table>

        </div>


        <!--[if mso | IE]>
          </td>
        </tr>
      </table>
      
      <table
         align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" style=""width:600px;"" width=""600""
      >
        <tr>
          <td style=""line-height:0px;font-size:0px;mso-line-height-rule:exactly;"">
      <![endif]-->


        <div style=""background:#f9f9f9;background-color:#f9f9f9;Margin:0px auto;max-width:600px;"">

            <table align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""background:#f9f9f9;background-color:#f9f9f9;width:100%;"">
                <tbody>
                    <tr>
                        <td style=""border:#f9f9f9 solid 1px;border-top:0px;direction:ltr;font-size:0px;padding:0px 0;text-align:center;vertical-align:top;"">
                            <!--[if mso | IE]>
                  <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0"">
                
        <tr>
      
            <td
               style=""vertical-align:bottom;width:600px;""
            >
          <![endif]-->
                            <div class=""mj-column-per-100 outlook-group-fix"" style=""font-size:13px;text-align:left;direction:ltr;display:inline-block;vertical-align:bottom;width:100%;"">

                                <table border=""0"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""vertical-align:bottom;"" width=""100%"">

                                    <tr>
                                        <td align=""center"" style=""font-size:0px;padding:40px 40px;word-break:break-word; background-color: #00b0f2; padding-bottom:40px;"">

                                            <table align=""left"" border=""0"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;border-spacing:0px;"">
                                                <tbody>
                                                    <tr>
                                                        <td style=""width:64px;"">

                                                            <img height=""auto"" src=""https://i.ibb.co/QmC0CpJ/Logo-Logistical-White.png"" style=""border:0;display:block;outline:none;text-decoration:none;width:210px;height:70px;"" width=""64"" />

                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td align=""center"" style=""font-size:0px;padding:30px 25px;padding-bottom:0px;word-break:break-word;"">

                                            <div style=""font-family:'bahnschrift',Arial,sans-serif;font-size:36px;font-weight:bold;line-height:1;text-align:left;color:#111a25;"">
                                                PO has been successfully detached
                                            </div>

                                        </td>
                                    </tr>

                                    <tr>
                                        <td align=""center"" style=""font-size:0px;padding:10px 25px;padding-bottom:10px;word-break:break-word;"">

                                            <div style=""font-family:'bahnschrift',Arial,sans-serif;font-size:15px;line-height:1.5;text-align:left;color:#555;"">
                                               <h4>
                                                Hi {"PAN teams"}. <br>
                                                The request to change PO status with number {p.PoNo} to Open has been completed. <br>
                                                To see updated PO, you can go through the Portal or by clicking the ""PO Details"" button below.
                                               </h4>
                                            </div>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td align=""center"" style=""font-size:0px;padding:10px 25px;padding-top:0px;padding-bottom:20px;word-break:break-word;"">

                                            <table align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:separate;line-height:100%;"">
                                                <tr>
                                                    <a
                              class=""button button2""
                              style=""
                                border: 1px;
                                border-radius: 5px;
                                color: #f9f9f9;
                                text-align: center;
                                text-decoration: none;
                                display: inline-block;
                                font-size: 15px;
                                margin: 4px 2px;
                                transition-duration: 0.4s;
                                cursor: pointer;
                                background-color: #f9f9f9;
                                color: #00b0f2;
                                border: 2px solid #00b0f2;
                                font-family: 'bahnschrift', Arial, sans-serif;
                                text-align: center;
                                font-weight: bold;
                                padding-top: 20px;
                                padding-bottom: 20px;
                                padding-left: 20px;
                                padding-right: 20px;
                              "" href=""https://jpl.logistical.one/#/purchase-order-detail/{p.Id}""
                              target=""_blank"">PO Details</a>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align=""left"" style=""font-size:0px;padding:10px 25px;padding-bottom:25px;word-break:break-word;"">

                                            <div style=""font-family:'bahnschrift',Arial,sans-serif;font-size:16px;line-height:20px;text-align:left;color:#4f5f73;"">
                                                
                                            </div>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td align=""left"" style=""font-size:0px;padding:10px 25px;padding-bottom:25px;word-break:break-word;"">

                                            <div style=""font-family:'bahnschrift',Arial,sans-serif;font-size:16px;line-height:20px;text-align:left;color:#4f5f73;"">
                                                Thankyou. <br>
                                                Logistical Onebyone.
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </div>

                            <!--[if mso | IE]>
            </td>
          
        </tr>
      
                  </table>
                <![endif]-->
                        </td>
                    </tr>
                </tbody>
            </table>

        </div>


        <!--[if mso | IE]>
          </td>
        </tr>
      </table>
      
      <table
         align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" style=""width:600px;"" width=""600""
      >
        <tr>
          <td style=""line-height:0px;font-size:0px;mso-line-height-rule:exactly;"">
      <![endif]-->


        <div style=""Margin:0px auto;max-width:600px;"">

            <table align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""width:100%;"">
                <tbody>
                    <tr>
                        <td style=""direction:ltr;font-size:0px;padding:20px 20px;text-align:center;vertical-align:top; background-color: #e5f8ff;"">
                            <!--[if mso | IE]>
                  <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0"">     
        <tr>
      
            <td
               style=""vertical-align:bottom;width:600px;""
            >
          <![endif]-->
                            <div class=""mj-column-per-100 outlook-group-fix"" style=""font-size:13px;text-align:left;direction:ltr;display:inline-block;vertical-align:bottom;width:100%;"">

                                <table border=""0"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" width=""100%"">
                                    <tbody>
                                        <tr>
                                            <td style=""vertical-align:bottom;padding:0;"">

                                                <table border=""0"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" width=""100%"">

                                                    <tr>
                                                        <td align=""center"" style=""font-size:0px;padding:0;word-break:break-word;"">

                                                            <div style=""font-family:'bahnschrift',Arial,sans-serif;font-size:16px;font-weight:300;line-height:1;text-align:left;color:#6b7682;"">
                                                                <h4>&copy; OneByOne Logistical Pty Ltd 2024. <br> <br>
                                                                Connect and control with digital precision&trade;</h4>
                                                            </div>

                                                        </td>
                                                    </tr>

                                                    <tr>
                                                        <td align=""center"" style=""font-size:0px;padding:0px;word-break:break-word;"">
                                                            <div style=""font-family:'bahnschrift',Arial,sans-serif;font-size:12px;font-weight:300;line-height:1;text-align:left;color:#414a57;"">
                                                                
                                                            </div>
                                                        </td>
                                                    </tr>

                                                </table>

                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <!--[if mso | IE]>
            </td>
        </tr>
                  </table>
                <![endif]-->
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        <!--[if mso | IE]>
          </td>
        </tr>
      </table>
      <![endif]-->
    </div>
</body>
</html>";
        }*/

        [Obsolete]
        public void SendMailInvitation(SendMailgunDto Mailgun)
        {
            MimeMessage mail = new MimeMessage();
            mail.From.Add(new MailboxAddress("Excited Admin", ""));
            mail.To.Add(new MailboxAddress("Excited User", Mailgun.Email));

            // attachments
            var bodyBuilder = new BodyBuilder();
            mail.Subject = "Invitation";
            var invitation = $@"<html xmlns=""http://www.w3.org/1999/xhtml"">
          <head>
            <meta http-equiv=""content-type"" content=""text/html; charset=utf-8"" />
            <meta name=""viewport"" content=""width=device-width, initial-scale=1.0;"" />
            <meta name=""format-detection"" content=""telephone=no"" />
            <link rel=""stylesheet"" href=""../style.css"" />
            <title>Get this responsive email template</title>
          </head>
          <body>
            <!-- SECTION / BACKGROUND -->
            <!-- Set message background color one again -->
            <table
              width=""100%""
              align=""center""
              border=""0""
              cellpadding=""0""
              cellspacing=""0""
              style=""
                border-collapse: collapse;
                border-spacing: 0;
                margin: 0;
                padding: 0;
                width: 100%;
              ""
              class=""background""
            >
              <tr>
                <td
                  align=""center""
                  valign=""top""
                  style=""
                    border-collapse: collapse;
                    border-spacing: 0;
                    margin: 0;
                    padding: 0;
                  ""
                  bgcolor=""#F0F0F0""
                >
                  <table
                    border=""0""
                    cellpadding=""0""
                    cellspacing=""0""
                    align=""center""
                    width=""560""
                    style=""
                      border-collapse: collapse;
                      border-spacing: 0;
                      padding: 0;
                      width: 560;
                      max-width: 560px;
                    ""
                    class=""wrapper""
                  >
                    <tr>
                      <td
                        align=""left""
                        valign=""top""
                        style=""
                          border-collapse: collapse;
                          border-spacing: 0;
                          margin: 0;
                          padding: 0;
                          padding-left: 6.25%;
                          padding-right: 6.25%;
                          width: 87.5%;
                          padding-top: 20px;
                          padding-bottom: 20px;
                        ""
                      >
                        <a href=""#""
                          ><img
                            src=""https://i.ibb.co/N7TzH7m/logistical-logo-22.png""
                            alt=""logistical-logo-22""
                            border=""0""
                        /></a>
                      </td>
                    </tr>
                  </table>

                  <!-- WRAPPER / CONTEINER -->
                  <!-- Set conteiner background color -->
                  <table
                    border=""0""
                    cellpadding=""0""
                    cellspacing=""0""
                    align=""center""
                    bgcolor=""#FFFFFF""
                    width=""560""
                    style=""
                      border-collapse: collapse;
                      border-spacing: 0;
                      padding: 0;
                      width: inherit;
                      max-width: 560px;
                    ""
                    class=""container""
                  >
                    <!-- HEADER -->
                    <!-- Set text color and font family ('sans-serif' or 'Georgia, serif') -->
                    <tr>
                      <td
                        align=""left""
                        valign=""top""
                        style=""
                          border-collapse: collapse;
                          border-spacing: 0;
                          margin: 0;
                          padding: 0;
                          padding-left: 6.25%;
                          padding-right: 6.25%;
                          width: 87.5%;
                          font-size: 110%;
                          /* font-weight: bold; */
                          line-height: 347%;
                          padding-top: 25px;
                          color: #000000;
                          font-family: sans-serif;
                        ""
                        class=""header""
                      >
                        Hi {Mailgun.FullName}
                      </td>
                    </tr>
                    <!-- Set text color and font family ('sans-serif' or 'Georgia, serif') -->
                    <tr>
                      <td
                        align=""left""
                        valign=""top""
                        style=""
                          border-collapse: collapse;
                          border-spacing: 0;
                          margin: 0;
                          padding: 0;
                          /* padding-bottom: 3px; */
                          padding-left: 6.25%;
                          padding-right: 6.25%;
                          width: 87.5%;
                          font-size: 110%;
                          font-weight: 300;
                          line-height: 150%;
                          /* padding-top: 5px; */
                          color: #000000;
                          font-family: sans-serif;
                        ""
                        class=""subheader""
                      >
                        You have received an invitation from OneByOne to attend the
                        meeting on {Mailgun.Date?.ToString("dd-MMM-yyyy 'at' HH:mm")}
                      </td>
                    </tr>
                    <tr>
                      <td
                        align=""left""
                        valign=""top""
                        style=""
                          border-collapse: collapse;
                          border-spacing: 0;
                          margin: 0;
                          padding: 0;
                          padding-bottom: 3px;
                          padding-left: 6.25%;
                          padding-right: 6.25%;
                          width: 87.5%;
                          font-size: 110%;
                          font-weight: 400;
                          line-height: 150%;
                          padding-top: 5px;
                          color: #000000;
                          font-family: sans-serif;
                        ""
                        class=""subheader""
                      >
                        click on the file bellow to include the schedule to your
                        calender
                      </td>
                    </tr>
                    <tr>
                      <td
                        align=""left""
                        valign=""top""
                        style=""
                          border-collapse: collapse;
                          border-spacing: 0;
                          margin: 0;
                          padding: 0;
                          padding-bottom: 3px;
                          padding-left: 6.25%;
                          padding-right: 6.25%;
                          width: 87.5%;
                          font-size: 115%;
                          font-weight: 700;
                          line-height: 150%;
                          padding-top: 5px;
                          color: #000000;
                          font-family: sans-serif;
                        ""
                        class=""subheader""
                      >
                      <div style=""margin-top: 4rem;""></div>
                        Having Trouble?
                        <a href=""https://app.logistical.com/help""
                          >help.Logistical.com</a
                        >
                        <br />
                        <div style=""margin-bottom: 1rem;""></div>
                      </td>
                    </tr>

                    <!-- HERO IMAGE -->
                    <!-- Image text color should be opposite to background color. Set your url, image src, alt and title. Alt text should fit the image size. Real image size should be x2 (wrapper x2). Do not set height for flexible images (including 'auto'). URL format: http://domain.com/?utm_source={{Campaign-Source}}&utm_medium=email&utm_content={{Ìmage-Name}}&utm_campaign={{Campaign-Name}} -->
                    <tr>
                      <td
                        align=""center""
                        valign=""top""
                        style=""
                          border-collapse: collapse;
                          border-spacing: 0;
                          margin: 0;
                          padding: 0;
                        ""
                        class=""hero""
                      >
                      <img
                            border=""0""
                            vspace=""0""
                            hspace=""0""
                            src=""{Image}""
                            alt=""Email-Image""
                            title=""Hero Image""
                            width=""560""
                            style=""
                              width: 100%;
                              color: #000000;
                              font-size: 13px;
                              margin: 0;
                              padding: 0;
                              outline: none;
                              text-decoration: none;
                              -ms-interpolation-mode: bicubic;
                              border: none;
                              display: block;
                            ""
                        />
                      </td>
                    </tr>
                  </table>
                </td>
              </tr>
            </table>
          </body>
        </html>";
            bodyBuilder.HtmlBody = invitation;
            bodyBuilder.TextBody = "This is some plain text";
            mail.Body = bodyBuilder.ToMessageBody();

            if (!string.IsNullOrEmpty(Mailgun.AttachmentPath))
            {
                var attachment = new MimePart("application", "octet-stream")
                {
                    Content = new MimeContent(File.OpenRead(Mailgun.AttachmentPath), ContentEncoding.Default),
                    ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                    ContentTransferEncoding = ContentEncoding.Base64,
                    FileName = Path.GetFileName(Mailgun.AttachmentPath)
                };
                var multipart = new Multipart("mixed");
                multipart.Add(attachment);
                mail.Body = new Multipart("mixed")
                {
                    mail.Body,
                    multipart
                };
            }

            // Send it!
            using (var client = new SmtpClient())
            {
                // XXX - Should this be a little different?
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                client.Connect("smtp.mailgun.org", 587, false);
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                client.Authenticate("", "");
                client.Send(mail);
                client.Disconnect(true);
            }
        }

        public void SendBookingConfirmation(SendMailgunDto Mailgun, CurrentStaff Staff)
        {
            MimeMessage mail = new MimeMessage();

            string templateName, subject;

                // VENDOR BOOKING NOTIFICATION: Vendor mengirim ke Operator
                string senderEmail = !string.IsNullOrEmpty(Staff.Email) ? Staff.Email : "";
                string senderName = !string.IsNullOrEmpty(Staff.FullName) ? Staff.FullName : "";

                mail.From.Add(new MailboxAddress(senderName, senderEmail));
                mail.To.Add(new MailboxAddress("", Mailgun.Email)); // Mailgun.Email berisi EmailByBranch
                mail.ReplyTo.Add(new MailboxAddress(senderName, senderEmail));

                templateName = "New-VendorBooking.html";
                subject = "New Vendor Booking Notification - Action Required";

            var bodyBuilder = new BodyBuilder();
            mail.Subject = subject;

            // Read the HTML template
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateName);
            string htmlTemplate = File.ReadAllText(templatePath);

            // Common replacements
            string emailBody = htmlTemplate
                .Replace("[XXX]", Mailgun.BranchCode ?? "N/A")
                .Replace("[Insert Booking Ref]", Mailgun.BookingReference ?? "N/A")
                .Replace("<li>Consignee: </li>",
                    string.IsNullOrEmpty(Mailgun.Consignee) ? "" : $"<li>Consignee: {Mailgun.Consignee}</li>")
                .Replace("<li>Consignor: </li>",
                    string.IsNullOrEmpty(Mailgun.Consignor) ? "" : $"<li>Consignor: {Mailgun.Consignor}</li>")
                .Replace("<li>Notify Party </li>",
                    string.IsNullOrEmpty(Mailgun.NotifyParty) ? "" : $"<li>Notify Party: {Mailgun.NotifyParty}</li>")
                .Replace("<li>Origin: </li>",
                    string.IsNullOrEmpty(Mailgun.OriginPort) ? "" : $"<li>Origin: {Mailgun.OriginPort}</li>")
                .Replace("<li>Destination: </li>",
                    string.IsNullOrEmpty(Mailgun.DestinationPort) ? "" : $"<li>Destination: {Mailgun.DestinationPort}</li>")
                .Replace("<li>ETD: </li>",
                    string.IsNullOrEmpty(Mailgun.EstimatedDelivery) ? "" : $"<li>ETD: {Mailgun.EstimatedDelivery}</li>")
                .Replace("<li>Container Information: </li>",
                    string.IsNullOrEmpty(Mailgun.ContainerInfo) ? "" : $"<li>Container Information: {Mailgun.ContainerInfo}</li>");

                // Untuk template new-vendor-booking, tambahkan replacement untuk OPERATOR_EMAIL
                emailBody = emailBody
                    .Replace("[FOLLOW_UP_TOKEN]", Mailgun.FollowUpToken ?? "")
                    .Replace("[BOOKING_RECEIVED_TOKEN]", Mailgun.BookingReceivedToken ?? "")
                    .Replace("[VENDOR_EMAIL]", Mailgun.VendorEmail ?? Staff.Email)
                    .Replace("[VENDOR_NAME]", Mailgun.VendorName ?? Staff.FullName)
                    .Replace("[OPERATOR_EMAIL]", Mailgun.Email ?? "dev@onebyone.io")
                    .Replace("[ORIGIN_PORT]", Mailgun.OriginPort ?? "N/A")
                    .Replace("[DESTINATION_PORT]", Mailgun.DestinationPort ?? "N/A")
                    .Replace("[CONSIGNEE]", Mailgun.Consignee ?? "N/A")
                    .Replace("[CONSIGNOR]", Mailgun.Consignor ?? "N/A")
                    .Replace("[NOTIFY PARTY]", Mailgun.NotifyParty ?? "N/A")
                    .Replace("[CONTAINER]", Mailgun.ContainerInfo ?? "N/A")
                    .Replace("[ETD]", DateHelper.FormatToUtcDateString(Mailgun.EstimatedDelivery) ?? "N/A");

            bodyBuilder.HtmlBody = emailBody;

            if (Mailgun.PdfAttachment != null && Mailgun.PdfAttachment.Length > 0)
            {
                try
                {
                    // Add PDF attachment
                    var pdfAttachment = new MimePart("application", "pdf")
                    {
                        Content = new MimeContent(new MemoryStream(Mailgun.PdfAttachment)),
                        ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                        ContentTransferEncoding = ContentEncoding.Base64,
                        FileName = !string.IsNullOrEmpty(Mailgun.PdfFileName) ? Mailgun.PdfFileName : $"booking-{Mailgun.BookingReference}.pdf"
                    };
                    var multipart = new Multipart("mixed");
                    multipart.Add(bodyBuilder.ToMessageBody());
                    multipart.Add(pdfAttachment);

                    mail.Body = multipart;
                }
                catch (Exception ex)
                {
                    // If attachment fails, send email without attachment
                    Console.WriteLine($"Failed to attach PDF: {ex.Message}");
                    mail.Body = bodyBuilder.ToMessageBody();
                }
            }
            else
            {
                mail.Body = bodyBuilder.ToMessageBody();
            }

            using (var client = new SmtpClient())
            {
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                client.Connect("smtp.mailgun.org", 587, false);
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                client.Authenticate("", "");
                client.Send(mail);
                client.Disconnect(true);
            }
        }

        public void SendSubmittedShippingInstruction(SendMailgunDto Mailgun, CurrentStaff Staff)
        {
            MimeMessage mail = new MimeMessage();

            string templateName, subject;

            // VENDOR BOOKING NOTIFICATION: Vendor mengirim ke Operator
            string senderEmail = !string.IsNullOrEmpty(Staff.Email) ? Staff.Email : "";
            string senderName = !string.IsNullOrEmpty(Staff.FullName) ? Staff.FullName : "";

            mail.From.Add(new MailboxAddress(senderName, senderEmail));
            mail.To.Add(new MailboxAddress("", Mailgun.Email)); // Mailgun.Email berisi EmailByBranch
            mail.ReplyTo.Add(new MailboxAddress(senderName, senderEmail));

            templateName = "Shipping Instruction Received.html";
            subject = "Shipping Instruction Received – Action Required";

            var bodyBuilder = new BodyBuilder();
            mail.Subject = subject;

            // Read the HTML template
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateName);
            string htmlTemplate = File.ReadAllText(templatePath);

            // Common replacements
            string emailBody = htmlTemplate
                .Replace("[Insert SI Ref]", Mailgun.BookingReference ?? "N/A")
                .Replace("<li>Consignee: </li>",
                    string.IsNullOrEmpty(Mailgun.Consignee) ? "" : $"<li>Consignee: {Mailgun.Consignee}</li>")
                .Replace("<li>Consignor: </li>",
                    string.IsNullOrEmpty(Mailgun.Consignor) ? "" : $"<li>Consignor: {Mailgun.Consignor}</li>")
                .Replace("<li>Notify Party </li>",
                    string.IsNullOrEmpty(Mailgun.NotifyParty) ? "" : $"<li>Notify Party: {Mailgun.NotifyParty}</li>")
                .Replace("<li>Origin: </li>",
                    string.IsNullOrEmpty(Mailgun.OriginPort) ? "" : $"<li>Origin: {Mailgun.OriginPort}</li>")
                .Replace("<li>Destination: </li>",
                    string.IsNullOrEmpty(Mailgun.DestinationPort) ? "" : $"<li>Destination: {Mailgun.DestinationPort}</li>")
                .Replace("<li>ETD: </li>",
                    string.IsNullOrEmpty(Mailgun.EstimatedDelivery) ? "" : $"<li>ETD: {Mailgun.EstimatedDelivery}</li>")
                .Replace("<li>Container Information: </li>",
                    string.IsNullOrEmpty(Mailgun.ContainerInfo) ? "" : $"<li>Container Information: {Mailgun.ContainerInfo}</li>");

            // Untuk template new-vendor-booking, tambahkan replacement untuk OPERATOR_EMAIL
            var url = $"{frontendUrl}/#/confirmation-si/{Mailgun.BookingReference}/{Mailgun.Token}";

            emailBody = emailBody
                .Replace("[CONFIRM_TOKEN_URL]", url ?? "")
                .Replace("[VENDOR_EMAIL]", Mailgun.VendorEmail ?? Staff.Email)
                .Replace("[VENDOR_NAME]", Mailgun.VendorName ?? Staff.FullName)
                .Replace("[OPERATOR_EMAIL]", Mailgun.Email ?? "dev@onebyone.io")
                .Replace("[ORIGIN_PORT]", Mailgun.OriginPort ?? "N/A")
                .Replace("[DESTINATION_PORT]", Mailgun.DestinationPort ?? "N/A")
                .Replace("[CONSIGNEE]", Mailgun.Consignee ?? "N/A")
                .Replace("[CONSIGNOR]", Mailgun.Consignor ?? "N/A")
                .Replace("[NOTIFY PARTY]", Mailgun.NotifyParty ?? "N/A")
                .Replace("[CONTAINER]", Mailgun.ContainerInfo ?? "N/A")
                .Replace("[ETD]", DateHelper.FormatToUtcDateString(Mailgun.EstimatedDelivery) ?? "N/A");

            bodyBuilder.HtmlBody = emailBody;

            if (Mailgun.PdfAttachment != null && Mailgun.PdfAttachment.Length > 0)
            {
                try
                {
                    // Add PDF attachment
                    var pdfAttachment = new MimePart("application", "pdf")
                    {
                        Content = new MimeContent(new MemoryStream(Mailgun.PdfAttachment)),
                        ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                        ContentTransferEncoding = ContentEncoding.Base64,
                        FileName = !string.IsNullOrEmpty(Mailgun.PdfFileName) ? Mailgun.PdfFileName : $"booking-{Mailgun.BookingReference}.pdf"
                    };
                    var multipart = new Multipart("mixed");
                    multipart.Add(bodyBuilder.ToMessageBody());
                    multipart.Add(pdfAttachment);

                    mail.Body = multipart;
                }
                catch (Exception ex)
                {
                    // If attachment fails, send email without attachment
                    Console.WriteLine($"Failed to attach PDF: {ex.Message}");
                    mail.Body = bodyBuilder.ToMessageBody();
                }
            }
            else
            {
                mail.Body = bodyBuilder.ToMessageBody();
            }

            using (var client = new SmtpClient())
            {
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                client.Connect("smtp.mailgun.org", 587, false);
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                client.Authenticate("", "");
                client.Send(mail);
                client.Disconnect(true);
            }
        }
        public void SendShipInstructionAcknowledgment(SendMailgunDto mailgun, bool isForVendor)
        {
            MimeMessage mail = new MimeMessage();

            string templateName = "Final-ShipInstruction.html"; // Menggunakan template yang sudah ada
            string subject;

            if (isForVendor)
            {
                // Email to vendor
                mail.From.Add(new MailboxAddress("", mailgun.OperatorEmail ?? ""));
                mail.To.Add(new MailboxAddress(mailgun.VendorName, mailgun.Email));
                mail.ReplyTo.Add(new MailboxAddress("", mailgun.OperatorEmail ?? ""));

                subject = "Final Shipping Instruction - Processing Complete";
            }
            else
            {
                // Email to operator
                mail.From.Add(new MailboxAddress("", ""));
                mail.To.Add(new MailboxAddress("", mailgun.Email));
                mail.ReplyTo.Add(new MailboxAddress("", ""));

                subject = "Final Shipping Instruction - Ready for Processing";
            }

            var bodyBuilder = new BodyBuilder();
            mail.Subject = subject;

            // Read the HTML template
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateName);

            string htmlTemplate;
            if (File.Exists(templatePath))
            {
                htmlTemplate = File.ReadAllText(templatePath);
            }
            else
            {
                // Fallback template jika file tidak ditemukan
                htmlTemplate = GetFallbackAcknowledgmentTemplate(isForVendor);
            }

            // Replace placeholders sesuai dengan template Final-ShipInstruction.html
            string emailBody = htmlTemplate
                .Replace("[Insert SI Ref]", mailgun.BookingReference ?? "N/A")
                .Replace("[Insert Consignee]", mailgun.Consignee ?? "N/A")
                .Replace("[Insert Consignor]", mailgun.Consignor ?? "N/A")
                .Replace("[Insert Notify Party]", mailgun.NotifyParty ?? "N/A")
                .Replace("[Insert Origin]", mailgun.OriginPort ?? "N/A")
                .Replace("[Insert Destination]", mailgun.DestinationPort ?? "N/A")
                .Replace("[Insert ETD]", DateHelper.FormatToUtcDateString(mailgun.EstimatedDelivery) ?? "N/A")
                .Replace("[Insert Container Info]", mailgun.ContainerInfo ?? "N/A")
                .Replace("[Vendor(Shipper Name)]", mailgun.VendorName ?? "N/A");

            bodyBuilder.HtmlBody = emailBody;

            // Add PDF attachment if available
            if (mailgun.PdfAttachment != null && mailgun.PdfAttachment.Length > 0)
            {
                try
                {
                    var pdfAttachment = new MimePart("application", "pdf")
                    {
                        Content = new MimeContent(new MemoryStream(mailgun.PdfAttachment)),
                        ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                        ContentTransferEncoding = ContentEncoding.Base64,
                        FileName = !string.IsNullOrEmpty(mailgun.PdfFileName) ? mailgun.PdfFileName : $"shipping-instruction-{mailgun.BookingReference}.pdf"
                    };

                    var multipart = new Multipart("mixed");
                    multipart.Add(bodyBuilder.ToMessageBody());
                    multipart.Add(pdfAttachment);

                    mail.Body = multipart;
                }
                catch (Exception ex)
                {
                    // If attachment fails, send email without attachment
                    Console.WriteLine($"Failed to attach PDF: {ex.Message}");
                    mail.Body = bodyBuilder.ToMessageBody();
                }
            }
            else
            {
                mail.Body = bodyBuilder.ToMessageBody();
            }

            using (var client = new SmtpClient())
            {
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                client.Connect("smtp.mailgun.org", 587, false);
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                client.Authenticate("", "");
                client.Send(mail);
                client.Disconnect(true);
            }
        }
        private string GetFallbackAcknowledgmentTemplate(bool isForVendor)
        {
            if (isForVendor)
            {
                return @"
        <h2>Shipping Instruction Acknowledged</h2>
        <p>Dear [VENDOR_NAME],</p>
        <p>Your shipping instruction has been acknowledged and is now being processed by our operations team.</p>
        <p><strong>Reference:</strong> [Insert SI Ref]</p>
        <p><strong>Origin:</strong> [ORIGIN_PORT]</p>
        <p><strong>Destination:</strong> [DESTINATION_PORT]</p>
        <p>We will keep you updated on the progress.</p>
        <p>Best regards,<br>IFB Operations Team</p>
        ";
            }
            else
            {
                return @"
        <h2>Shipping Instruction Acknowledged</h2>
        <p>A shipping instruction has been acknowledged and is ready for processing.</p>
        <p><strong>Reference:</strong> [Insert SI Ref]</p>
        <p><strong>Vendor:</strong> [VENDOR_NAME] ([VENDOR_EMAIL])</p>
        <p><strong>Origin:</strong> [ORIGIN_PORT]</p>
        <p><strong>Destination:</strong> [DESTINATION_PORT]</p>
        <p>Please proceed with processing this shipment.</p>
        ";
            }
        }
    }
}

