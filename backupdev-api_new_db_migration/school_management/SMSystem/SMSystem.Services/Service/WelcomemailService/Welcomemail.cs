using System;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Service.EmailService;
using Microsoft.Extensions.Configuration;

namespace SMSystem.Services.Service.WelcomemailService
{
    public class Welcomemail
    {
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public Welcomemail(IEmailService emailService, IConfiguration configuration)
        {
            _emailService = emailService;
            _configuration = configuration;
        }

        public async Task<(bool success, string message)>   SendWelcomeEmailAsync(Applicationuser user, School school, string password)
        {
            try
            {
                // Get school code from configuration
                var schoolCode = _configuration["Schoolcode:code"] ?? "N/A";

                // Validate required fields
                if (string.IsNullOrEmpty(school.Email))
                {
                    return (false, "School email not found.");
                }

                if (string.IsNullOrEmpty(school.SchoolName))
                {
                    return (false, "School name not found.");
                }

                if (string.IsNullOrEmpty(user.Email))
                {
                    return (false, "Teacher email not found."); // Fixed typo: "fasle" -> "false"
                }

                // Prepare the email content
                var emailContent = new EmailRequest
                {
                    FromEmail = "noreply@edship.in",
                    FromName = "Edship Technologies Private Limited",
                    Subject = $"Welcome to {school.SchoolName} Digital Platform",
                    Body = string.Format(@"
                            <!DOCTYPE html>
                            <html>
                            <head>
                                <meta charset=""UTF-8"">
                                <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                                <title>Welcome to {0} Digital Platform</title>
                                <style>
                                    body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; margin: 0; padding: 0; background-color: #f4f4f4; }}
                                    .container {{ max-width: 650px; margin: 20px auto; background: white; border-radius: 8px; overflow: hidden; box-shadow: 0 0 20px rgba(0,0,0,0.1); }}
                                    .header {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 30px; text-align: center; }}
                                    .header h1 {{ margin: 0; font-size: 26px; }}
                                    .content {{ padding: 30px; }}
                                    .greeting {{ font-size: 16px; margin-bottom: 20px; }}
                                    .section {{ margin: 25px 0; }}
                                    .section-title {{ color: #667eea; font-size: 18px; font-weight: bold; margin-bottom: 15px; border-bottom: 2px solid #667eea; padding-bottom: 5px; }}
                                    .credentials-box {{ background: #f8f9fa; padding: 20px; border-radius: 8px; border-left: 4px solid #667eea; margin: 15px 0; }}
                                    .credentials-box p {{ margin: 8px 0; }}
                                    .credentials-box strong {{ color: #667eea; }}
                                    .alert-box {{ background: #fff3cd; border-left: 4px solid #ffc107; padding: 15px; margin: 15px 0; border-radius: 4px; }}
                                    .alert-box strong {{ color: #856404; }}
                                    .app-download {{ background: #e8f4fd; padding: 20px; border-radius: 8px; margin: 15px 0; }}
                                    .app-download h4 {{ margin-top: 0; color: #0066cc; }}
                                    .app-links {{ display: flex; gap: 10px; margin: 10px 0; }}
                                    .app-link {{ display: inline-block; padding: 10px 20px; background: #667eea; color: white; text-decoration: none; border-radius: 5px; font-weight: bold; }}
                                    .support-box {{ background: #f0f0f0; padding: 20px; border-radius: 8px; margin: 15px 0; }}
                                    .support-box h4 {{ margin-top: 0; color: #333; }}
                                    .features {{ background: #f8f9fa; padding: 20px; border-radius: 8px; margin: 15px 0; }}
                                    .features h4 {{ margin-top: 0; color: #667eea; }}
                                    .features ul {{ list-style: none; padding: 0; }}
                                    .features ul li {{ padding: 8px 0; padding-left: 25px; position: relative; }}
                                    .features ul li:before {{ content: ""✔""; position: absolute; left: 0; color: #28a745; font-weight: bold; }}
                                    .footer {{ background: #f8f9fa; padding: 25px; text-align: center; color: #666; }}
                                    .footer p {{ margin: 10px 0; }}
                                    .footer-brand {{ font-size: 12px; color: #999; margin-top: 20px; padding-top: 20px; border-top: 1px solid #ddd; }}
                                </style>
                            </head>
                            <body>
                                <div class=""container"">
                                    <div class=""header"">
                                        <h1>Welcome to {0}'s Smart Digital Campus</h1>
                                    </div>
                                    
                                    <div class=""content"">
                                        <p class=""greeting"">Dear <strong>{1}</strong>,</p>
                                        
                                        <p>We are delighted to welcome you to <strong>{0}'s Smart Digital Campus</strong>. This platform is designed to keep you connected with school activities, learning progress, and communication - anytime, anywhere.</p>
                                        
                                        <div class=""section"">
                                            <div class=""section-title"">🔐 Your Login Details</div>
                                            <div class=""credentials-box"">
                                                <p><strong>School Code:</strong> {4}</p>
                                                <p><strong>Username:</strong> {2}</p>
                                                <p><strong>Temporary Password:</strong> {3}</p>
                                            </div>
                                            <div class=""alert-box"">
                                                <strong>⚠️ Important:</strong> Please change your password immediately after your first login to ensure account security.
                                            </div>
                                        </div>
                                        
                                        <div class=""section"">
                                            <div class=""section-title""> Download the App for Your Mobile</div>
                                            <div class=""app-download"">
                                                <h4>App Name: NORA Pulse</h4>
                                                //TODO change the links
                                                <p><strong>Google Play Store:</strong> <a href=""https://play.google.com/store/apps/details?id=com.edship.edship_teacher"" style=""color: #667eea;"">Download for Android</a></p>
                                                <p><strong>iOS App Store:</strong> <a href=""https://apps.apple.com/in/app/nora-connect/id6752776346"" style=""color: #667eea;"">Download for iPhone</a></p>
                                                <p><strong>Web Portal:</strong> <a href=""https://erp.edship.in"" style=""color: #667eea;"">Access Library and Portal</a></p>
                                            </div>
                                        </div>
                                        
                                        <div class=""section"">
                                            <div class=""section-title"">📞 Need Assistance?</div>
                                            <div class=""support-box"">
                                                <p>If you face any issues, our support team is always here to help:</p>
                                                <p>📞 <strong>Contact:</strong> {5}</p>
                                                <p>📧 <strong>Email:</strong> {6}</p>
                                                <p>💬 <strong>In-App Helpdesk:</strong> Available under ""Support""</p>
                                            </div>
                                        </div>
                                        
                                        <div class=""section"">
                                            <div class=""section-title"">✨ With This App, You Can:</div>
                                            <div class=""features"">
                                                <ul>
                                                    <li>Track attendance, homework & exam results</li>
                                                    <li>Receive circulars, notices & event updates instantly</li>
                                                    <li>Pay school fees securely online</li>
                                                    <li>Stay updated with transport & live bus tracking</li>
                                                    <li>Connect directly with teachers & school staff</li>
                                                </ul>
                                            </div>
                                        </div>
                                        
                                        <p style=""margin-top: 30px; font-size: 15px; line-height: 1.8;"">
                                            Welcome aboard! Together, let's create a smarter, safer, and more connected school experience.
                                        </p>
                                    </div>
                                    
                                    <div class=""footer"">
                                        <p><strong>Warm Regards,</strong></p>
                                        <p><strong>Principal,</strong><br>on behalf of <strong>{0}</strong></p>
                                        <p style=""margin-top: 15px; font-style: italic;"">(Powered by Edship Technologies Private Limited)</p>
                                        <div class=""footer-brand"">
                                            <p>© 2025 Edship Technologies Pvt Ltd. All rights reserved.</p>
                                            <p style=""font-size: 11px;"">Edship Technologies Private Limited<br>Email: noreply@edship.in</p>
                                        </div>
                                    </div>
                                </div>
                            </body>
                            </html>
                            ", school.SchoolName,
                            string.Join(" ", new[] { user.FirstName, user.MiddleName, user.LastName }
                                .Where(part => !string.IsNullOrWhiteSpace(part))),
                            user.Email, password, schoolCode, school.MobileNumber ?? "Contact School", school.Email ?? ""),
                    IsHtml = true,
                    ToEmail = user.Email
                };

                // Send the email
                await _emailService.SendEmailAsync(emailContent);
                return (true, "Email sent successfully.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }


        public async Task<(bool success, string message)> SendPasswordUpdateEmailAsync(Applicationuser user, School school, string password)
        {
            try
            {
                // Get school code from configuration
                var schoolCode = _configuration["Schoolcode:code"] ?? "N/A";

                // Validate required fields
                if (string.IsNullOrEmpty(school.Email))
                {
                    return (false, "School email not found.");
                }

                if (string.IsNullOrEmpty(school.SchoolName))
                {
                    return (false, "School name not found.");
                }

                if (string.IsNullOrEmpty(user.Email))
                {
                    return (false, "User email is not valid.");
                }

                // Prepare the email content
                var emailContent = new EmailRequest
                {
                    FromEmail = "noreply@edship.in",
                    FromName = "Edship Technologies Private Limited",
                    Subject = $"Password Update Notification - {school.SchoolName}",
                    Body = string.Format(@"
                            <!DOCTYPE html>
                            <html>
                            <head>
                                <meta charset=""UTF-8"">
                                <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                                <title>Password Update - {0}</title>
                                <style>
                                    body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; margin: 0; padding: 0; background-color: #f4f4f4; }}
                                    .container {{ max-width: 650px; margin: 20px auto; background: white; border-radius: 8px; overflow: hidden; box-shadow: 0 0 20px rgba(0,0,0,0.1); }}
                                    .header {{ background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%); color: white; padding: 30px; text-align: center; }}
                                    .header h1 {{ margin: 0; font-size: 26px; }}
                                    .content {{ padding: 30px; }}
                                    .greeting {{ font-size: 16px; margin-bottom: 20px; }}
                                    .credentials-box {{ background: #fff3cd; padding: 20px; border-radius: 8px; border-left: 4px solid #ffc107; margin: 20px 0; }}
                                    .credentials-box p {{ margin: 8px 0; }}
                                    .credentials-box strong {{ color: #856404; }}
                                    .warning-box {{ background: #f8d7da; padding: 20px; border-radius: 8px; border-left: 4px solid #dc3545; margin: 20px 0; color: #721c24; }}
                                    .warning-box h4 {{ margin-top: 0; color: #721c24; }}
                                    .warning-box ul {{ margin: 10px 0; padding-left: 20px; }}
                                    .support-box {{ background: #e8f4fd; padding: 20px; border-radius: 8px; margin: 20px 0; }}
                                    .support-box p {{ margin: 5px 0; }}
                                    .footer {{ background: #f8f9fa; padding: 25px; text-align: center; color: #666; }}
                                    .footer p {{ margin: 10px 0; }}
                                    .footer-brand {{ font-size: 12px; color: #999; margin-top: 20px; padding-top: 20px; border-top: 1px solid #ddd; }}
                                </style>
                            </head>
                            <body>
                                <div class=""container"">
                                    <div class=""header"">
                                        <h1>🔑 Password Update Notification</h1>
                                    </div>
                                    
                                    <div class=""content"">
                                        <p class=""greeting"">Dear <strong>{1}</strong>,</p>
                                        
                                        <p>This is to inform you that your password for <strong>{0}'s Digital Platform</strong> has been successfully updated.</p>
                                        
                                        <div class=""credentials-box"">
                                            <h4 style=""margin-top: 0; color: #856404;"">🔐 Your Updated Login Credentials</h4>
                                            <p><strong>School Code:</strong> {4}</p>
                                            <p><strong>Username:</strong> {2}</p>
                                            <p><strong>New Password:</strong> {3}</p>
                                            <p style=""margin-top: 15px; font-style: italic;"">Please keep this information secure and do not share it with anyone.</p>
                                        </div>
                                        
                                        <div class=""warning-box"">
                                            <h4>⚠️ Important Security Notice</h4>
                                            <p>If you did not request this password change, please contact the school administration immediately.</p>
                                            <p><strong>For your security, we recommend:</strong></p>
                                            <ul>
                                                <li>Change your password again after logging in if you feel it's necessary</li>
                                                <li>Use a strong, unique password that you haven't used elsewhere</li>
                                                <li>Keep your login credentials confidential</li>
                                                <li>Never share your password with anyone</li>
                                            </ul>
                                        </div>
                                        
                                        <p>You can now log in to the school portal, web application, or mobile app (NORA Connect) using your updated credentials.</p>
                                        
                                        <div class=""support-box"">
                                            <h4 style=""margin-top: 0; color: #0066cc;"">📞 Need Help?</h4>
                                            <p>📞 <strong>Contact:</strong> {5}</p>
                                            <p>📧 <strong>Email:</strong> {6}</p>
                                            <p>💬 <strong>In-App Helpdesk:</strong> Available under ""Support""</p>
                                        </div>
                                    </div>
                                    
                                    <div class=""footer"">
                                        <p><strong>Best regards,</strong></p>
                                        <p><strong>Administration Team</strong><br><strong>{0}</strong></p>
                                        <p style=""margin-top: 15px; font-style: italic;"">(Powered by Edship Technologies Private Limited)</p>
                                        <div class=""footer-brand"">
                                            <p>© 2025 Edship Technologies Pvt Ltd. All rights reserved.</p>
                                            <p style=""font-size: 11px;"">This is an auto-generated email. Please do not reply to this message.<br>Edship Technologies Private Limited | Email: noreply@edship.in</p>
                                        </div>
                                    </div>
                                </div>
                            </body>
                            </html>
                            ", school.SchoolName, 
                            string.Join(" ", new[] { user.FirstName, user.MiddleName, user.LastName }
                                .Where(part => !string.IsNullOrWhiteSpace(part))), 
                            user.Email, password, schoolCode, school.MobileNumber ?? "Contact School", school.Email ?? ""),
                    IsHtml = true,
                    ToEmail = user.Email
                };

                // Send the email
                await _emailService.SendEmailAsync(emailContent);
                return (true, "Password update email sent successfully.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool success, string message)> SendMissingInfoNotificationAsync(
            Applicationuser user,
            School school,
            string subject,
            string plainBody)
        {
            try
            {
                // Validate required fields (same pattern as SendPasswordUpdateEmailAsync)
                if (string.IsNullOrWhiteSpace(school.Email))
                    return (false, "School email not found.");

                if (string.IsNullOrWhiteSpace(school.SchoolName))
                    return (false, "School name not found.");

                if (string.IsNullOrWhiteSpace(user.Email))
                    return (false, "User email is not valid.");

                // Convert the plain text body to simple HTML (preserves newlines)
                var htmlBody = System.Net.WebUtility.HtmlEncode(plainBody).Replace("\n", "<br/>");

                var emailContent = new EmailRequest
                {
                    FromEmail = school.Email,
                    FromName = school.SchoolName,
                    Subject = subject,
                    Body = htmlBody,
                    IsHtml = true,
                    ToEmail = user.Email
                };

                await _emailService.SendEmailAsync(emailContent);
                return (true, "Notification email sent successfully.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}