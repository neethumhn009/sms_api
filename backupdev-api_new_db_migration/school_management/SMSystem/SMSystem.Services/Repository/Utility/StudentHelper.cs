using Microsoft.Extensions.Configuration;
using SMSystem.Entity.Models;
using SMSystem.Services.Service.EmailService;
using SMSystem.Services.Service.Utility;

namespace SMSystem.Services.Repository.Utility;

public class StudentHelper
{
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;

    public StudentHelper(IEmailService emailService, IConfiguration configuration)
    {
        _emailService = emailService;
        _configuration = configuration;
    }

    // Helper class for bulk email template data
    private sealed class BulkEmailTemplateData
    {
        public string Greeting { get; set; } = string.Empty;
        public string ChildrenSection { get; set; } = string.Empty;
        public string SchoolCode { get; set; } = string.Empty;
        public string ParentEmail { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string GooglePlayLink { get; set; } = string.Empty;
        public string IosAppLink { get; set; } = string.Empty;
        public string SupportContact { get; set; } = string.Empty;
        public string SupportEmail { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;
    }

    public async Task<(bool success, string message)> SendWelcomeEmailAsync(Student student,
        School school,
        Parent parent,
        string password)
    {
        try
        {
            // Validate required fields
            if (string.IsNullOrEmpty(school.Email))
            {
                return (false, "School email not found.");
            }

            if (string.IsNullOrEmpty(school.SchoolName))
            {
                return (false, "School name not found.");
            }

            if (string.IsNullOrEmpty(parent.Email))
            {
                return (false, "Parent email not found.");
            }
            var schoolCode = _configuration["Schoolcode:code"];
            string googlePlayLink = "https://play.google.com/store/apps/details?id=com.edship.nora";
            string iosAppLink = "https://apps.apple.com/in/app/nora-connect/id6752776346";
            string supportContact = school.MobileNumber ?? "Not available";
            string supportEmail = school.Email;


            // Prepare the email content
            var emailContent = new EmailRequest
            {
                FromEmail = "noreply@edship.in",
                FromName = school.SchoolName,
                Subject = $"Welcome to {school.SchoolName}'s Smart Digital Campus!",
                Body = $"""
                        <div style="font-family: Arial, sans-serif; color: #333; line-height: 1.6; padding: 20px;">
                        <p>Dear <strong>{student.FirstName.Trim()} {student.MiddelName.Trim()} {student.LastName.Trim()}</strong>,</p>

                        <p>We are delighted to welcome you to <strong>{school.SchoolName}</strong>’s Smart Digital Campus.</p>
                        <p>This platform is designed to keep you connected with school activities, learning progress, and communication — anytime, anywhere.</p>

                        <h2 style="color: #000; font-size: 20px; margin-top: 20px;">Your Login Details</h2>
                        <p>
                            <strong>School Code:</strong> <span style="background-color:#f4f4f4; color:#000; padding:4px 8px; border-radius:5px;">{schoolCode}</span><br>
                            <strong>Username:</strong> {parent.Email}<br>
                            <strong>Temporary Password:</strong> {password}
                        </p>

                        <p style="font-style: italic; color: #D9534F;">
                            **Please change your password immediately after your first login to ensure account security.**
                        </p>

                        <h2 style="color: #000; font-size: 20px; margin-top: 25px;">Download the App for your Mobile</h2>
                        <p>
                        <strong>App Name:</strong> NORA Connect<br>
                        <strong>Google Playstore:</strong>
                        <a href="{googlePlayLink}" style="color: #1a73e8; text-decoration: none;">Click here to download</a><br>
                        <strong>iOS Appstore:</strong>
                        <a href="{iosAppLink}" style="color: #1a73e8; text-decoration: none;">Click here to download</a><br>
                        </p>
                

                        <h2 style="color: #000; font-size: 20px; margin-top: 25px;">Need Assistance?</h2>
                        <p>
                        
            
                            📞 <strong>Contact:</strong> {supportContact}<br>
                            📧 <strong>Email:</strong> <a href="mailto:{supportEmail}" style="color:#000;">{supportEmail}</a><br>
                            💬 <strong>In-App Helpdesk:</strong> Available under “Support”
                        </p>

                        <h2 style="color: #000; font-size: 20px; margin-top: 25px;">With this App, You Can:</h2>
                        <ul>
                            <li>✔ Track attendance, homework & exam results</li>
                            <li>✔ Receive circulars, notices & event updates instantly</li>
                            <li>✔ Pay school fees securely online</li>
                            <li>✔ Stay updated with transport & live bus tracking</li>
                            <li>✔ Connect directly with teachers & school staff</li>
                        </ul>

                        <p>Welcome aboard! Together, let’s create a smarter, safer, and more connected school experience.</p>

                        <p style="margin-top: 25px;">
                            Warm Regards,<br>
                            <strong>Principal</strong><br>
                            on behalf of <strong>{school.SchoolName}</strong><br>
                            <span style="font-size: 13px; color: #888;">(Powered by Edship Technologies Private Limited)</span>
                        </p>
                        </div>
                    """,
                IsHtml = true,
                ToEmail = parent.Email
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

    /// <summary>
    /// Sends bulk welcome emails to parents with their children information
    /// Optimized for handling multiple children per parent (siblings)
    /// </summary>
    /// <param name="parent">Parent information</param>
    /// <param name="children">List of children for this parent</param>
    /// <param name="school">School information</param>
    /// <param name="password">Generated password</param>
    /// <returns>Success status and message</returns>
    public async Task<(bool success, string message)> SendBulkWelcomeEmailAsync(
        Parent parent,
        List<Student> children,
        School school,
        string password)
    {
        try
        {
            // Validate required fields
            if (string.IsNullOrEmpty(school.Email))
            {
                return (false, "School email not found.");
            }

            if (string.IsNullOrEmpty(school.SchoolName))
            {
                return (false, "School name not found.");
            }

            if (string.IsNullOrEmpty(parent.Email))
            {
                return (false, "Parent email not found.");
            }

            if (children == null || !children.Any())
            {
                return (false, "No children data provided.");
            }

            var schoolCode = _configuration["Schoolcode:code"];
            string googlePlayLink = "https://play.google.com/store/apps/details?id=com.edship.nora";
            string iosAppLink = "https://apps.apple.com/in/app/nora-connect/id6752776346";
            string supportContact = school.MobileNumber ?? "Not available";
            string supportEmail = school.Email;

            // Build greeting and children section
            string greeting = $"Dear <strong>{parent.FirstName} {parent.MiddleName} {parent.LastName}</strong>,";
            string childrenSection = BuildChildrenSection(children);

            // Prepare the email content
            var emailContent = new EmailRequest
            {
                FromEmail = school.Email,
                FromName = school.SchoolName,
                Subject = $"Welcome to {school.SchoolName}'s Smart Digital Campus - Login Credentials",
                Body = BuildBulkEmailTemplate(new BulkEmailTemplateData
                {
                    Greeting = greeting,
                    ChildrenSection = childrenSection,
                    SchoolCode = schoolCode,
                    ParentEmail = parent.Email,
                    Password = password,
                    GooglePlayLink = googlePlayLink,
                    IosAppLink = iosAppLink,
                    SupportContact = supportContact,
                    SupportEmail = supportEmail,
                    SchoolName = school.SchoolName
                }),
                IsHtml = true,
                ToEmail = parent.Email
            };

            // Send the email
            await _emailService.SendEmailAsync(emailContent);

            var childrenCount = children.Count;
            var childrenNames = string.Join(", ", children.Take(3).Select(c => c.FirstName));
            if (children.Count > 3) childrenNames += $" and {children.Count - 3} more";

            return (true, $"Bulk welcome email sent successfully to {parent.Email} for {childrenCount} children: {childrenNames}");
        }
        catch (Exception ex)
        {
            return (false, $"Failed to send bulk welcome email: {ex.Message}");
        }
    }

    /// <summary>
    /// Builds the children section for bulk emails
    /// Handles both single child and multiple children scenarios
    /// </summary>
    private static string BuildChildrenSection(List<Student> children)
    {
        if (children.Count == 1)
        {
            var child = children[0];
            var className = child.Class?.Name ?? "Not Assigned";
            var divisionName = child.Division?.Name ?? "";
            var classInfo = !string.IsNullOrEmpty(divisionName) ? $"{className} - {divisionName}" : className;

            return $"""
                <h3 style="color: #2c3e50; font-size: 18px; margin-top: 25px; margin-bottom: 15px; border-bottom: 2px solid #3498db; padding-bottom: 5px;">Student Information</h3>
                <table style="width: 100%; border-collapse: collapse; margin: 15px 0; background-color: #ffffff;">
                    <tr style="background-color: #f8f9fa;">
                        <td style="padding: 12px; border: 1px solid #dee2e6; font-weight: bold; width: 30%;">Student Name:</td>
                        <td style="padding: 12px; border: 1px solid #dee2e6;">{child.FirstName} {child.MiddelName} {child.LastName}</td>
                    </tr>
                    <tr>
                        <td style="padding: 12px; border: 1px solid #dee2e6; font-weight: bold;">Student ID:</td>
                        <td style="padding: 12px; border: 1px solid #dee2e6;">{child.StudentId}</td>
                    </tr>
                    <tr style="background-color: #f8f9fa;">
                        <td style="padding: 12px; border: 1px solid #dee2e6; font-weight: bold;">Class & Division:</td>
                        <td style="padding: 12px; border: 1px solid #dee2e6;">{classInfo}</td>
                    </tr>
                </table>
                """;
        }
        else
        {
            var childrenBuilder = new System.Text.StringBuilder();
            childrenBuilder.AppendLine("""
                <h3 style="color: #2c3e50; font-size: 18px; margin-top: 25px; margin-bottom: 15px; border-bottom: 2px solid #3498db; padding-bottom: 5px;">Students Information</h3>
                <table style="width: 100%; border-collapse: collapse; margin: 15px 0; background-color: #ffffff;">
                    <thead>
                        <tr style="background-color: #3498db; color: white;">
                            <th style="padding: 12px; border: 1px solid #dee2e6; text-align: left;">Student Name</th>
                            <th style="padding: 12px; border: 1px solid #dee2e6; text-align: left;">Student ID</th>
                            <th style="padding: 12px; border: 1px solid #dee2e6; text-align: left;">Class & Division</th>
                        </tr>
                    </thead>
                    <tbody>
                """);

            bool isEvenRow = false;
            foreach (var child in children.OrderBy(c => c.StudentId))
            {
                var className = child.Class?.Name ?? "Not Assigned";
                var divisionName = child.Division?.Name ?? "";
                var classInfo = !string.IsNullOrEmpty(divisionName) ? $"{className} - {divisionName}" : className;
                var rowColor = isEvenRow ? "#f8f9fa" : "#ffffff";

                childrenBuilder.AppendLine($"""
                        <tr style="background-color: {rowColor};">
                            <td style="padding: 12px; border: 1px solid #dee2e6;">{child.FirstName} {child.MiddelName} {child.LastName}</td>
                            <td style="padding: 12px; border: 1px solid #dee2e6;">{child.StudentId}</td>
                            <td style="padding: 12px; border: 1px solid #dee2e6;">{classInfo}</td>
                        </tr>
                    """);
                isEvenRow = !isEvenRow;
            }

            childrenBuilder.AppendLine("""
                    </tbody>
                </table>
                """);
            return childrenBuilder.ToString();
        }
    }

    /// <summary>
    /// Builds the complete HTML email template for bulk welcome emails
    /// </summary>
    private static string BuildBulkEmailTemplate(BulkEmailTemplateData data)
    {
        return $"""
            <div style="font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; color: #333; line-height: 1.6; max-width: 700px; margin: 0 auto; background-color: #ffffff;">
            
            <!-- Header -->
            <div style="background-color: #2c3e50; padding: 30px 20px; text-align: center; border-bottom: 4px solid #3498db;">
                <h1 style="color: #ffffff; margin: 0; font-size: 28px; font-weight: 600; letter-spacing: 1px;">DIGITAL CAMPUS ACCESS</h1>
                <p style="color: #ecf0f1; margin: 10px 0 0 0; font-size: 16px; font-weight: 300;">{data.SchoolName}</p>
            </div>

            <!-- Main Content -->
            <div style="background-color: #ffffff; padding: 40px 30px; border-left: 1px solid #e9ecef; border-right: 1px solid #e9ecef;">
                <div style="margin-bottom: 25px;">
                    {data.Greeting}
                </div>

                <p style="font-size: 16px; margin: 20px 0; color: #2c3e50;">We are pleased to provide you with access to <strong>{data.SchoolName}</strong>'s Digital Campus platform.</p>
                <p style="color: #7f8c8d; margin-bottom: 30px; font-size: 15px;">This secure portal enables you to monitor your child's academic progress, attendance, and school communications in real-time.</p>

                {data.ChildrenSection}

                <!-- Login Credentials Section -->
                <h3 style="color: #2c3e50; font-size: 18px; margin-top: 35px; margin-bottom: 20px; border-bottom: 2px solid #3498db; padding-bottom: 5px;">Login Credentials</h3>
                <div style="background-color: #f8f9fa; padding: 25px; border: 1px solid #dee2e6; margin: 20px 0;">
                    <table style="width: 100%; border-collapse: collapse;">
                        <tr>
                            <td style="padding: 10px 0; font-weight: bold; width: 25%; color: #2c3e50;">School Code:</td>
                            <td style="padding: 10px 0; font-family: 'Courier New', monospace; font-weight: bold; color: #e74c3c; font-size: 16px;">{data.SchoolCode}</td>
                        </tr>
                        <tr>
                            <td style="padding: 10px 0; font-weight: bold; color: #2c3e50;">Username:</td>
                            <td style="padding: 10px 0; color: #3498db; font-weight: 500;">{data.ParentEmail}</td>
                        </tr>
                        <tr>
                            <td style="padding: 10px 0; font-weight: bold; color: #2c3e50;">Password:</td>
                            <td style="padding: 10px 0; font-family: 'Courier New', monospace; font-weight: bold; color: #e74c3c; font-size: 16px;">{data.Password}</td>
                        </tr>
                    </table>
                </div>

                <!-- Security Notice -->
                <div style="background-color: #fff3cd; border: 1px solid #ffeaa7; padding: 15px; margin: 25px 0; border-left: 4px solid #f39c12;">
                    <p style="margin: 0; color: #856404; font-weight: 500;">
                        <strong>SECURITY NOTICE:</strong> For your account security, please change your password immediately after your first login.
                    </p>
                </div>

                <!-- Mobile Application Section -->
                <h3 style="color: #2c3e50; font-size: 18px; margin-top: 35px; margin-bottom: 15px; border-bottom: 2px solid #3498db; padding-bottom: 5px;">Mobile Application Access</h3>
                <div style="background-color: #f8f9fa; padding: 20px; border: 1px solid #dee2e6; margin: 20px 0;">
                    <p style="margin: 0 0 15px 0; color: #2c3e50;"><strong>Application Name:</strong> NORA Connect</p>
                    <table style="width: 100%; border-collapse: collapse;">
                        <tr>
                            <td style="padding: 8px 0; width: 30%; color: #2c3e50; font-weight: bold;">Android Users:</td>
                            <td style="padding: 8px 0;">
                                <a href="{data.GooglePlayLink}" style="color: #3498db; text-decoration: none; font-weight: 500;">Download from Google Play Store</a>
                            </td>
                        </tr>
                        <tr>
                            <td style="padding: 8px 0; color: #2c3e50; font-weight: bold;">iOS Users:</td>
                            <td style="padding: 8px 0;">
                                <a href="{data.IosAppLink}" style="color: #3498db; text-decoration: none; font-weight: 500;">Download from App Store</a>
                            </td>
                        </tr>
                    </table>
                </div>

                <!-- Support Information -->
                <h3 style="color: #2c3e50; font-size: 18px; margin-top: 35px; margin-bottom: 15px; border-bottom: 2px solid #3498db; padding-bottom: 5px;">Technical Support</h3>
                <div style="background-color: #f8f9fa; padding: 20px; border: 1px solid #dee2e6; margin: 20px 0;">
                    <table style="width: 100%; border-collapse: collapse;">
                        <tr>
                            <td style="padding: 8px 0; width: 20%; color: #2c3e50; font-weight: bold;">Phone:</td>
                            <td style="padding: 8px 0; color: #7f8c8d;">{data.SupportContact}</td>
                        </tr>
                        <tr>
                            <td style="padding: 8px 0; color: #2c3e50; font-weight: bold;">Email:</td>
                            <td style="padding: 8px 0;">
                                <a href="mailto:{data.SupportEmail}" style="color: #3498db; text-decoration: none;">{data.SupportEmail}</a>
                            </td>
                        </tr>
                        <tr>
                            <td style="padding: 8px 0; color: #2c3e50; font-weight: bold;">Help Desk:</td>
                            <td style="padding: 8px 0; color: #7f8c8d;">Available within the application under "Support" section</td>
                        </tr>
                    </table>
                </div>

                <!-- Platform Features -->
                <h3 style="color: #2c3e50; font-size: 18px; margin-top: 35px; margin-bottom: 15px; border-bottom: 2px solid #3498db; padding-bottom: 5px;">Platform Features</h3>
                <div style="background-color: #f8f9fa; padding: 20px; border: 1px solid #dee2e6; margin: 20px 0;">
                    <ul style="list-style: none; padding: 0; margin: 0;">
                        <li style="margin: 12px 0; padding: 12px; background-color: white; border-left: 4px solid #27ae60;">
                            <strong>Academic Monitoring:</strong> Real-time access to attendance records, homework assignments, and examination results
                        </li>
                        <li style="margin: 12px 0; padding: 12px; background-color: white; border-left: 4px solid #3498db;">
                            <strong>Communication Hub:</strong> Instant notifications for school circulars, announcements, and event updates
                        </li>
                        <li style="margin: 12px 0; padding: 12px; background-color: white; border-left: 4px solid #f39c12;">
                            <strong>Financial Services:</strong> Secure online fee payment and transaction history
                        </li>
                        <li style="margin: 12px 0; padding: 12px; background-color: white; border-left: 4px solid #e74c3c;">
                            <strong>Transportation:</strong> Live bus tracking and transport-related updates
                        </li>
                        <li style="margin: 12px 0; padding: 12px; background-color: white; border-left: 4px solid #9b59b6;">
                            <strong>Direct Communication:</strong> Secure messaging with teaching staff and administration
                        </li>
                        <li style="margin: 12px 0; padding: 12px; background-color: white; border-left: 4px solid #34495e;">
                            <strong>Digital Resources:</strong> Access to online library and educational materials
                        </li>
                    </ul>
                </div>
            </div>

            <!-- Footer -->
            <div style="background-color: #34495e; color: #ecf0f1; padding: 30px; text-align: center; border-top: 4px solid #3498db;">
                <p style="margin: 0 0 15px 0; font-size: 16px; font-weight: 300;">We look forward to enhancing your educational experience through our digital platform.</p>
                <hr style="border: none; height: 1px; background-color: #7f8c8d; margin: 25px 0;">
                <div style="font-size: 14px; color: #bdc3c7;">
                    <p style="margin: 8px 0; font-weight: 500;">Best Regards,</p>
                    <p style="margin: 8px 0; font-weight: 600;">Principal & Administration</p>
                    <p style="margin: 8px 0; font-weight: 500;">{data.SchoolName}</p>
                    <p style="margin: 20px 0 0 0; font-size: 12px; color: #95a5a6; font-style: italic;">
                        Powered by Edship Technologies Private Limited
                    </p>
                </div>
            </div>
            
            </div>
            """;
    }

    /// <summary>
    /// Sends notification email to existing parents when a new student is added under their account.
    /// Uses existing credentials - NO new password sent.
    /// </summary>
    /// <param name="student">Student information</param>
    /// <param name="school">School information</param>
    /// <param name="parent">Parent information</param>
    /// <returns>Success status and message</returns>
    public async Task<(bool success, string message)> SendExistingParentNotificationAsync(
        Student student,
        School school,
        Parent parent)
    {
        try
        {
            // Validate required data
            if (string.IsNullOrEmpty(school.Email))
            {
                return (false, "School email is not configured");
            }

            if (string.IsNullOrEmpty(school.SchoolName))
            {
                return (false, "School name is not configured");
            }

            if (string.IsNullOrEmpty(parent.Email))
            {
                return (false, "Parent email is not provided");
            }

            // Get configuration values
            var schoolCode = _configuration["Schoolcode:code"] ?? "N/A";
            var googlePlayLink = _configuration["AppLinks:GooglePlay"] ?? "https://play.google.com/store/apps/details?id=com.edship.nora";
            var iosAppLink = _configuration["AppLinks:iOS"] ?? "https://apps.apple.com/in/app/nora-connect/id6752776346";
            var supportContact = school.MobileNumber ?? "N/A";
            var supportEmail = school.Email;

            // Build student and parent names
            var studentName = $"{student.FirstName} {student.MiddelName} {student.LastName}".Trim();
            var className = student.Class?.Name ?? "Not Assigned";
            var divisionName = student.Division?.Name ?? "";
            var classInfo = !string.IsNullOrEmpty(divisionName) ? $"{className} - {divisionName}" : className;

            // Prepare the email content
            var emailContent = new EmailRequest
            {
                FromEmail = "noreply@edship.in",
                FromName = school.SchoolName,
                Subject = $"New Student Added - {school.SchoolName}'s Smart Digital Campus",
                Body = $"""
                        <div style="font-family: Arial, sans-serif; color: #333; line-height: 1.6; padding: 20px;">
                        <p>Dear <strong>{parent.FirstName} {parent.LastName}</strong>,</p>

                        <p>We are pleased to inform you that a new student has been successfully added to your parent account in <strong>{school.SchoolName}</strong>'s Smart Digital Campus.</p>

                        <h2 style="color: #000; font-size: 20px; margin-top: 20px;">Student Information</h2>
                        <table style="width: 100%; border-collapse: collapse; margin: 15px 0; background-color: #ffffff;">
                            <tr style="background-color: #f8f9fa;">
                                <td style="padding: 12px; border: 1px solid #dee2e6; font-weight: bold; width: 30%;">Student Name:</td>
                                <td style="padding: 12px; border: 1px solid #dee2e6;">{studentName}</td>
                            </tr>
                            <tr>
                                <td style="padding: 12px; border: 1px solid #dee2e6; font-weight: bold;">Student ID:</td>
                                <td style="padding: 12px; border: 1px solid #dee2e6;">{student.StudentId}</td>
                            </tr>
                            <tr style="background-color: #f8f9fa;">
                                <td style="padding: 12px; border: 1px solid #dee2e6; font-weight: bold;">Class & Division:</td>
                                <td style="padding: 12px; border: 1px solid #dee2e6;">{classInfo}</td>
                            </tr>
                        </table>

                        <h2 style="color: #000; font-size: 20px; margin-top: 20px;">Your Login Details</h2>
                        <p style="background-color: #fff3cd; border: 1px solid #ffeaa7; padding: 15px; margin: 15px 0; border-left: 4px solid #f39c12;">
                            ℹ️ You can access this student's information using your <strong>existing login credentials</strong>.
                        </p>
                        <p>
                            <strong>School Code:</strong> <span style="background-color:#f4f4f4; color:#000; padding:4px 8px; border-radius:5px;">{schoolCode}</span><br>
                            <strong>Username:</strong> {parent.Email}<br>
                            <strong>Password:</strong> Use your existing password
                        </p>

                        <h2 style="color: #000; font-size: 20px; margin-top: 25px;">Download the App for your Mobile</h2>
                        <p>
                        <strong>App Name:</strong> NORA Connect<br>
                        <strong>Google Playstore:</strong>
                        <a href="{googlePlayLink}" style="color: #1a73e8; text-decoration: none;">Click here to download</a><br>
                        <strong>iOS Appstore:</strong>
                        <a href="{iosAppLink}" style="color: #1a73e8; text-decoration: none;">Click here to download</a><br>
                        </p>
                

                        <h2 style="color: #000; font-size: 20px; margin-top: 25px;">Need Assistance?</h2>
                        <p>
                        
            
                            📞 <strong>Contact:</strong> {supportContact}<br>
                            📧 <strong>Email:</strong> <a href="mailto:{supportEmail}" style="color:#000;">{supportEmail}</a><br>
                            💬 <strong>In-App Helpdesk:</strong> Available under "Support"
                        </p>

                        <h2 style="color: #000; font-size: 20px; margin-top: 25px;">With this App, You Can:</h2>
                        <ul>
                            <li>✔ Track attendance, homework & exam results</li>
                            <li>✔ Receive circulars, notices & event updates instantly</li>
                            <li>✔ Pay school fees securely online</li>
                            <li>✔ Stay updated with transport & live bus tracking</li>
                            <li>✔ Connect directly with teachers & school staff</li>
                        </ul>

                        <p>Thank you for being part of our smart digital campus community.</p>

                        <p style="margin-top: 25px;">
                            Warm Regards,<br>
                            <strong>Principal</strong><br>
                            on behalf of <strong>{school.SchoolName}</strong><br>
                            <span style="font-size: 13px; color: #888;">(Powered by Edship Technologies Private Limited)</span>
                        </p>
                        </div>
                    """,
                IsHtml = true,
                ToEmail = parent.Email
            };

            // Send the email
            await _emailService.SendEmailAsync(emailContent);
            return (true, "Existing parent notification email sent successfully");
        }
        catch (Exception ex)
        {
            return (false, $"Failed to send existing parent notification: {ex.Message}");
        }
    }
}