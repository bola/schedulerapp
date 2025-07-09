/*
Post-Deployment Script Template                            
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.        
 Use SQLCMD syntax to include a file in the post-deployment script.            
 Example:      :r .\myfile.sql                                
 Use SQLCMD syntax to reference a variable in the post-deployment script.        
 Example:      :setvar TableName MyTable                            
               SELECT * FROM [$(TableName)]                    
--------------------------------------------------------------------------------------
*/

-- Insert default tenant (for development)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Tenants] WHERE [Domain] = 'demo.wellnessspa.local')
BEGIN
    INSERT INTO [dbo].[Tenants] 
    ([Name], [Domain], [Plan], [ContactEmail], [ContactPhone], [TimeZone], [Currency], [IsActive], [CreatedBy], [ModifiedBy])
    VALUES 
    ('Demo Wellness Spa', 'demo.wellnessspa.local', 'Premium', 'admin@demo.wellnessspa.local', '+234-123-456-7890', 'Africa/Lagos', 'NGN', 1, 'System', 'System')
END

DECLARE @TenantId INT = (SELECT [TenantId] FROM [dbo].[Tenants] WHERE [Domain] = 'demo.wellnessspa.local')

-- Insert default admin user
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [TenantId] = @TenantId AND [Email] = 'admin@demo.wellnessspa.local')
BEGIN
    INSERT INTO [dbo].[Users] 
    ([TenantId], [Email], [PasswordHash], [Salt], [Role], [IsActive], [EmailConfirmed], [CreatedBy], [ModifiedBy])
    VALUES 
    (@TenantId, 'admin@demo.wellnessspa.local', 'AQAAAAEAACcQAAAAEHashed_Password_Here', 'Salt_Here', 2, 1, 1, 'System', 'System')
    
    DECLARE @UserId INT = SCOPE_IDENTITY()
    
    -- Insert admin user profile
    INSERT INTO [dbo].[UserProfiles] 
    ([UserId], [FirstName], [LastName], [Phone], [CreatedBy], [ModifiedBy])
    VALUES 
    (@UserId, 'System', 'Administrator', '+234-123-456-7890', 'System', 'System')
END

-- Insert business settings
IF NOT EXISTS (SELECT 1 FROM [dbo].[BusinessSettings] WHERE [TenantId] = @TenantId)
BEGIN
    INSERT INTO [dbo].[BusinessSettings] 
    ([TenantId], [BusinessName], [Description], [Address], [City], [Country], [Phone], [Email], [CreatedBy], [ModifiedBy])
    VALUES 
    (@TenantId, 'Demo Wellness Spa', 'A premium wellness and spa facility offering massage, facial, and therapeutic services', 
     '123 Wellness Street', 'Lagos', 'Nigeria', '+234-123-456-7890', 'info@demo.wellnessspa.local', 'System', 'System')
END

-- Insert default service categories
IF NOT EXISTS (SELECT 1 FROM [dbo].[ServiceCategories] WHERE [TenantId] = @TenantId)
BEGIN
    INSERT INTO [dbo].[ServiceCategories] 
    ([TenantId], [Name], [Description], [DisplayOrder], [IsActive], [CreatedBy], [ModifiedBy])
    VALUES 
    (@TenantId, 'Massage Therapy', 'Relaxing and therapeutic massage services', 1, 1, 'System', 'System'),
    (@TenantId, 'Facial Treatments', 'Professional facial and skincare treatments', 2, 1, 'System', 'System'),
    (@TenantId, 'Body Treatments', 'Full body wellness and beauty treatments', 3, 1, 'System', 'System'),
    (@TenantId, 'Therapy & Recovery', 'Specialized therapy and recovery services', 4, 1, 'System', 'System')
END

-- Insert default payment methods
IF NOT EXISTS (SELECT 1 FROM [dbo].[PaymentMethods] WHERE [TenantId] = @TenantId)
BEGIN
    INSERT INTO [dbo].[PaymentMethods] 
    ([TenantId], [Name], [Type], [IsActive], [IsDefault], [CreatedBy], [ModifiedBy])
    VALUES 
    (@TenantId, 'Cash Payment', 'Cash', 1, 1, 'System', 'System'),
    (@TenantId, 'Card/POS Payment', 'Card', 1, 0, 'System', 'System'),
    (@TenantId, 'Bank Transfer', 'Transfer', 1, 0, 'System', 'System'),
    (@TenantId, 'Paystack Gateway', 'Gateway', 1, 0, 'System', 'System')
END

-- Insert default notification templates
IF NOT EXISTS (SELECT 1 FROM [dbo].[NotificationTemplates] WHERE [TenantId] = @TenantId)
BEGIN
    INSERT INTO [dbo].[NotificationTemplates] 
    ([TenantId], [Name], [Type], [TriggerEvent], [Subject], [Body], [IsActive], [IsDefault], [CreatedBy], [ModifiedBy])
    VALUES 
    (@TenantId, 'Booking Confirmation Email', 'Email', 'BookingConfirmed', 
     'Booking Confirmation - {{ClientName}}', 
     'Dear {{ClientName}}, your booking for {{ServiceName}} on {{BookingDate}} at {{BookingTime}} has been confirmed. Thank you!', 
     1, 1, 'System', 'System'),
    (@TenantId, 'Payment Received Email', 'Email', 'PaymentReceived', 
     'Payment Confirmation - {{Amount}}', 
     'Dear {{ClientName}}, we have received your payment of {{Amount}} for {{ServiceName}}. Thank you!', 
     1, 1, 'System', 'System'),
    (@TenantId, 'Appointment Reminder SMS', 'SMS', 'AppointmentReminder', 
     '', 
     'Hi {{ClientName}}, this is a reminder for your {{ServiceName}} appointment tomorrow at {{BookingTime}}. See you soon!', 
     1, 1, 'System', 'System')
END