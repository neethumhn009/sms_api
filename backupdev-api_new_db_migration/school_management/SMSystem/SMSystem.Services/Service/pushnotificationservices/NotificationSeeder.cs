using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Service.pushnotificationservices
{
    public static class NotificationSeeder
    {
        public static async Task Seed(ApplicationDbContext context)
        {
            Console.WriteLine($"--- Seeding started at {DateTime.Now} ---");

            // Fetch all schools
            var schools = await context.Schools.AsNoTracking().ToListAsync();
            Console.WriteLine($"Schools count: {schools.Count}");

            // Fetch all existing notifications with channels in one query
            var existingNotifications = await context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .ToListAsync();
            Console.WriteLine($"Schools count: {schools.Count}");

            // Define templates
            var notificationTemplates = new[]
            {
          ("Vehicle Departure/Arrival", "Bus departs, arrives or Delay at stop/school", true, false, false, true, true, false, false, "Notification,Pushnotification,SMS"),
    ("Student Leave Request", "Student applies leave", false, true, false, false, false, false, false,  "Notification,Pushnotification,SMS"),
  
    ("Exam Schedule Published", "New Exam Schedule Released", true, true, false, true,false, false, false,  "Notification,Pushnotification,SMS"),
    ("Exam Result Published", "Report card/results uploaded", true, false, false, true, true, false, false, "Notification,Pushnotification,SMS"),
    ("School Event Notification", "Event/circular announcement", true, true, false, true, true, false, false, "Notification,Pushnotification,SMS"),
    ("New Message From Teacher/Admin", "Real Time Chat from Teacher/Admin", true, true, false, true, true , false , false , "Notification,Pushnotification,SMS"),
    ("New Message from Parent", "Parent initiated chat or query", false, true, false, false , false , false , false , "Notification,Pushnotification,SMS"),
    ("Live Meeting Scheduled", "Live meetings scheduled by school", true, true, false, true, true, false, false, "Notification,Pushnotification,SMS"),
    ("Homework Assigned", "Assigned Homeworks,Submission,Submission Alret", true, true, false, true , false , false , false , "Notification,Pushnotification,SMS"),
    ("School Notice Notification", "Notice announcement", true, true, false, true, true, false, false, "Notification,Pushnotification, SMS"),
    ("Birthday", "Birthday Wishes", true, true, false, true , true , false , false , "Notification,Pushnotification , SMS"),
    ("New E-Book to Library Collection", "New Book Added", false, false, false, false, false, false, true,  "Notification,SMS"),
      ("New Physical to Library Collection", "New Book Added", false, false, false, false, false, false, true,  "Notification,SMS"),
        ("E-Book requests", "Requests for E-books", false, false, false, false, false, false, true,  "Notification,SMS"),
          ("Book-Reservation Requests", "Book reservation ", false, false, false, false, false, false, true,  "Notification,SMS"),
           ("Leave Apply From Staff", "Leave applied by staff for HRMS Admin review", false, false, false, false, false, true, false, "Notification,SMS"),
             ("Resignation From Staff", "Resignation applied by staff for HRMS Admin review", false, false, false, true, false, true, false, "Notification,SMS")
        };

            var newNotifications = new List<Notificationcontrol>();

            foreach (var school in schools)
            {
                Console.WriteLine($"Processing school: {school.SchoolName} (ID: {school.Id})");
                // Get notifications for this school in memory
                var schoolNotifications = existingNotifications
                    .Where(n => n.SchoolId == school.Id)
                    .ToDictionary(n => n.NotificationName, n => n);

                foreach (var (name, description, parent, teacher, driver, superAdmin, admin, hrmsadmin, libraryadmin, channels) in notificationTemplates)
                {
                    if (!schoolNotifications.TryGetValue(name, out var existingNotification))
                    {
                        Console.WriteLine($"  Adding new notification '{name}' for school ID {school.Id}");

                        var notif = new Notificationcontrol
                        {
                            NotificationName = name,
                            Notificationdescription = description,
                            parentnotify = parent,
                            teachernotify = teacher,
                            drivernotify = driver,
                            SuperAdminNotify = superAdmin,
                            Adminnotify = admin,
                            libraryadminNotify = libraryadmin,
                            HrmsAdminNotify = hrmsadmin,
                            SchoolId = school.Id,
                            NotificationChannels = new List<NotificationChannel>()
                        };

                        foreach (var channel in channels.Split(',', StringSplitOptions.TrimEntries))
                        {
                            if (parent) notif.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "Parent" });
                            if (teacher) notif.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "Teacher" });
                            if (driver) notif.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "Driver" });
                            if (superAdmin) notif.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "SuperAdmin" });
                            if (admin) notif.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "Admin" });
                            if (hrmsadmin) notif.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "HrmsAdmin" });
                            if (libraryadmin) notif.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "LibraryAdmin" });
                        }
                        newNotifications.Add(notif);
                    }
                    else
                    {
                        Console.WriteLine($"  Updating existing notification '{name}' for school ID {school.Id}");

                        var existingChannels = existingNotification.NotificationChannels
                            .Select(c => (c.NotificationChannelName, c.UserType))
                            .ToHashSet();

                        foreach (var channel in channels.Split(',', StringSplitOptions.TrimEntries))
                        {
                            if (parent && !existingChannels.Contains((channel, "Parent")))
                                existingNotification.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "Parent" });

                            if (teacher && !existingChannels.Contains((channel, "Teacher")))
                                existingNotification.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "Teacher" });

                            if (driver && !existingChannels.Contains((channel, "Driver")))
                                existingNotification.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "Driver" });

                            if (superAdmin && !existingChannels.Contains((channel, "SuperAdmin")))
                                existingNotification.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "SuperAdmin" });

                            if (admin && !existingChannels.Contains((channel, "Admin")))
                       
                                existingNotification.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "Admin" });
                            if (hrmsadmin && !existingChannels.Contains((channel, "HrmsAdmin")))
existingNotification.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "HrmsAdmin" });
                            if (libraryadmin && !existingChannels.Contains((channel, "LibraryAdmin")))

                                existingNotification.NotificationChannels.Add(new NotificationChannel { NotificationChannelName = channel, UserType = "LibraryAdmin" });

                        }
                    }
                }
            }

            // Bulk insert all new notifications
            if (newNotifications.Any())
            {
                await context.Notificationcontrols.AddRangeAsync(newNotifications);
            }

            // Save all changes (new notifications + updated channels)
            await context.SaveChangesAsync();

            Console.WriteLine($"--- Seeding completed at {DateTime.Now} ---");
        }
    }
}