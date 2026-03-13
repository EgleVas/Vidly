namespace Vidly.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SeedUsers : DbMigration
    {
        public override void Up()
        {
            Sql(@"
                INSERT INTO [dbo].[AspNetUsers] ([Id], [Email], [EmailConfirmed], [PasswordHash], [SecurityStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEndDateUtc], [LockoutEnabled], [AccessFailedCount], [UserName]) VALUES (N'a804a8aa-0675-4d51-af4b-d4367c592a19', N'admin@vidly.com', 0, N'AHy0mNTfxhEyYQ/8MmuutgOWc2pf4ZksLaOYV4YGXuedBaiplPcXkCf3A7FuBlHzcQ==', N'0576bac8-2cff-464f-ad60-c2eb28dae099', NULL, 0, 0, NULL, 1, 0, N'admin@vidly.com')
                INSERT INTO [dbo].[AspNetUsers] ([Id], [Email], [EmailConfirmed], [PasswordHash], [SecurityStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEndDateUtc], [LockoutEnabled], [AccessFailedCount], [UserName]) VALUES (N'db350edb-c8e0-43d3-a351-231942a69b99', N'guest@vidly.com', 0, N'AJvQAdzQmRRlBalqqPaJ0bxZqiVr6YCYoOlbJaLXI7U1vN+VwSfHnKIUTdg0yAMWeA==', N'be8a33dd-ffab-4b9c-885c-eb27afe386d3', NULL, 0, 0, NULL, 1, 0, N'guest@vidly.com')
                INSERT INTO [dbo].[AspNetRoles] ([Id], [Name]) VALUES (N'b0130443-0618-4530-9e6a-2fd8e0fa8773', N'CanManageMovies')
                INSERT INTO [dbo].[AspNetUserRoles] ([UserId], [RoleId]) VALUES (N'a804a8aa-0675-4d51-af4b-d4367c592a19', N'b0130443-0618-4530-9e6a-2fd8e0fa8773')
            ");
        }
        
        public override void Down()
        {
        }
    }
}
