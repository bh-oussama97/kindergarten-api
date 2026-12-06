using KindergartenApi.Models;

namespace KindergartenApi.Data
{
    public class Seed
    {
        public static async Task SeedData(KindergartenDbContext context)
        {
            if (context.Users.Any() || context.Kindergartens.Any())
            {
                return; // Database has already been seeded
            }

            var staticPasswordHash = "$2a$11$X5z0K3yZ6QvE8u1v2w3r4u5z6QvE8u1v2w3r4u5z6QvE8u1v2w3r4";

            var users = new List<User>
            {
                new User { Id = "u1", Name = "Admin User", Email = "admin@kinder.com", PasswordHash = staticPasswordHash, Role = "admin", Region = "Downtown" },
                new User { Id = "u2", Name = "Alice Owner", Email = "owner@kinder.com", PasswordHash = staticPasswordHash, Role = "owner", Region = "North District", SubscriptionStatus = "active" },
                new User { Id = "u3", Name = "Bob Teacher", Email = "teacher@kinder.com", PasswordHash = staticPasswordHash, Role = "teacher", Region = "North District" },
                new User { Id = "u4", Name = "Charlie Parent", Email = "parent@kinder.com", PasswordHash = staticPasswordHash, Role = "parent", Region = "North District", ChildName = "Leo Parent" }
            };

            var kindergartens = new List<Kindergarten>
            {
                new Kindergarten
                {
                    Id = "k1",
                    Name = "Sunshine Little Stars Kinder",
                    Region = "North District",
                    Address = "123 Sunshine Blvd, North District",
                    SubscriptionPlan = "Premium",
                    PhotoUrl = "https://images.unsplash.com/photo-1587654780291-39c9404d746b?w=600&auto=format&fit=crop&q=80",
                    Description = "A vibrant kindergarten focusing on Montessori learning, arts, and outdoor play.",
                    ActivitiesJson = "[\"Drawing & Painting\", \"Music & Rhythm\", \"Outdoor Playground\", \"Early Math\"]",
                    OwnerId = "u2",
                    Lat = 37.7749,
                    Lng = -122.4194
                },
                new Kindergarten
                {
                    Id = "k2",
                    Name = "Happy Kids Academy",
                    Region = "East Suburbs",
                    Address = "456 Garden St, East Suburbs",
                    SubscriptionPlan = "Standard",
                    PhotoUrl = "https://images.unsplash.com/photo-1577896851231-70ef18881754?w=600&auto=format&fit=crop&q=80",
                    Description = "Nurturing environment with bilingual classes and advanced motor skill workshops.",
                    ActivitiesJson = "[\"Bilingual Storytime\", \"Block Building\", \"Yoga for Kids\", \"Gardening\"]",
                    OwnerId = "u2",
                    Lat = 37.7833,
                    Lng = -122.4167
                },
                new Kindergarten
                {
                    Id = "k3",
                    Name = "Tiny Tots Discovery Center",
                    Region = "Downtown",
                    Address = "789 Central Ave, Downtown",
                    SubscriptionPlan = "Basic",
                    PhotoUrl = "https://images.unsplash.com/photo-1503676260728-1c00da094a0b?w=600&auto=format&fit=crop&q=80",
                    Description = "Cozy and creative learning space right in the heart of the city.",
                    ActivitiesJson = "[\"Sensory Play\", \"Puppet Show\", \"Number Songs\", \"Nap Time\"]",
                    OwnerId = "u2",
                    Lat = 37.7600,
                    Lng = -122.4400
                },
                new Kindergarten
                {
                    Id = "k4",
                    Name = "Rainbow Valley Preschool",
                    Region = "North District",
                    Address = "321 Pinecrest Road, North District",
                    SubscriptionPlan = "Standard",
                    PhotoUrl = "https://images.unsplash.com/photo-1544717305-2782549b5136?w=600&auto=format&fit=crop&q=80",
                    Description = "Focuses on creative imagination, nature exploration, and social-emotional growth.",
                    ActivitiesJson = "[\"Nature Walks\", \"Clay Modeling\", \"Story Drama\", \"Acoustic Music\"]",
                    OwnerId = "u2",
                    Lat = 37.7900,
                    Lng = -122.4250
                },
                new Kindergarten
                {
                    Id = "k5",
                    Name = "Little Einsteins Learning Hub",
                    Region = "East Suburbs",
                    Address = "88 Oakridge Way, East Suburbs",
                    SubscriptionPlan = "Premium",
                    PhotoUrl = "https://images.unsplash.com/photo-1509062522246-3755977927d7?w=600&auto=format&fit=crop&q=80",
                    Description = "STEM-inspired kindergarten encouraging curiosity, building, and logical thinking.",
                    ActivitiesJson = "[\"Junior Coding\", \"Robotics Blocks\", \"Science Experiments\", \"Chess for Kids\"]",
                    OwnerId = "u2",
                    Lat = 37.7700,
                    Lng = -122.4050
                },
                new Kindergarten
                {
                    Id = "k6",
                    Name = "Crescent Moon Kindergarten",
                    Region = "Downtown",
                    Address = "55 Metropolitan Blvd, Downtown",
                    SubscriptionPlan = "Basic",
                    PhotoUrl = "https://images.unsplash.com/photo-1546410531-bb4caa6b424d?w=600&auto=format&fit=crop&q=80",
                    Description = "Warm community-centric daycare and early kindergarten with flexible hours.",
                    ActivitiesJson = "[\"Puppetry\", \"Baking & Cooking\", \"Phonics & Speech\", \"Water Play\"]",
                    OwnerId = "u2",
                    Lat = 37.7500,
                    Lng = -122.4300
                },
                new Kindergarten
                {
                    Id = "k7",
                    Name = "Global Kids Academy",
                    Region = "North District",
                    Address = "702 Horizon Blvd, North District",
                    SubscriptionPlan = "Premium",
                    PhotoUrl = "https://images.unsplash.com/photo-1577896851231-70ef18881754?w=600&auto=format&fit=crop&q=80",
                    Description = "International kindergarten with multilingual immersion and global culture programs.",
                    ActivitiesJson = "[\"French Basics\", \"Global Dance\", \"Ecology Projects\", \"Orff Music\"]",
                    OwnerId = "u2",
                    Lat = 37.7810,
                    Lng = -122.4320
                },
                new Kindergarten
                {
                    Id = "k8",
                    Name = "Meadow Brook Nursery",
                    Region = "East Suburbs",
                    Address = "14 Riverbend Lane, East Suburbs",
                    SubscriptionPlan = "Standard",
                    PhotoUrl = "https://images.unsplash.com/photo-1503676260728-1c00da094a0b?w=600&auto=format&fit=crop&q=80",
                    Description = "Tranquil countryside setting focused on nature learning, farm animals, and crafts.",
                    ActivitiesJson = "[\"Flower Planting\", \"Pottery\", \"Storytelling Circle\", \"Nature Crafts\"]",
                    OwnerId = "u2",
                    Lat = 37.7650,
                    Lng = -122.3980
                },
                new Kindergarten
                {
                    Id = "k9",
                    Name = "Starlight Premier Kindergarten",
                    Region = "Downtown",
                    Address = "900 Grand Avenue, Downtown",
                    SubscriptionPlan = "Premium",
                    PhotoUrl = "https://images.unsplash.com/photo-1509062522246-3755977927d7?w=600&auto=format&fit=crop&q=80",
                    Description = "State-of-the-art facility featuring interactive smartboards and physical agility training.",
                    ActivitiesJson = "[\"Smartboard Learning\", \"Gymnastics\", \"Little Chefs\", \"Chess Club\"]",
                    OwnerId = "u2",
                    Lat = 37.7550,
                    Lng = -122.4150
                },
                new Kindergarten
                {
                    Id = "k10",
                    Name = "Sunflower Early Learning",
                    Region = "North District",
                    Address = "411 Blossom Street, North District",
                    SubscriptionPlan = "Basic",
                    PhotoUrl = "https://images.unsplash.com/photo-1587654780291-39c9404d746b?w=600&auto=format&fit=crop&q=80",
                    Description = "Friendly neighborhood preschool centered around foundational literacy and play.",
                    ActivitiesJson = "[\"Alphabet Songs\", \"Finger Paints\", \"Sand Play\", \"Puzzle Solving\"]",
                    OwnerId = "u2",
                    Lat = 37.7950,
                    Lng = -122.4100
                }
            };

            var schedules = new List<ScheduleItem>
            {
                new ScheduleItem
                {
                    Id = "s1",
                    KindergartenId = "k1",
                    Date = "2026-11-02",
                    Day = "Monday",
                    TimeSlot = "08:00 - 09:00",
                    ActivityName = "Morning Circle & Welcome Songs",
                    Description = "Greeting each other, calendar review, and warm-up songs.",
                    TeacherName = "Bob Teacher"
                }
            };

            var payments = new List<PaymentTransaction>
            {
                new PaymentTransaction
                {
                    Id = "p1",
                    ParentId = "u4",
                    ChildName = "Leo Parent",
                    KindergartenName = "Sunshine Little Stars Kinder",
                    Amount = 350,
                    Date = "2026-11-01",
                    Status = "Paid",
                    StripePaymentId = "pi_3Mxyz123987"
                }
            };

            await context.Users.AddRangeAsync(users);
            await context.Kindergartens.AddRangeAsync(kindergartens);
            await context.ScheduleItems.AddRangeAsync(schedules);
            await context.PaymentTransactions.AddRangeAsync(payments);
            await context.SaveChangesAsync();
        }
    }
}
