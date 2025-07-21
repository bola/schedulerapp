# Scheduling System Prototype

This is an HTML prototype for a scheduling and appointment booking system with two main applications:

## 🏗️ Structure

```
prototype/
├── admin/                  # Business Admin Application
│   ├── dashboard.html     # Main admin dashboard with today's schedule
│   ├── services.html      # Service management with image uploads
│   ├── staff.html         # Staff management (placeholder)
│   ├── bookings.html      # Booking management (placeholder)
│   ├── clients.html       # Client management (placeholder)
│   └── settings.html      # Business settings (placeholder)
├── client/                 # Client-Facing Booking Application
│   ├── index.html         # Homepage with service categories
│   ├── services.html      # Browse all services with images
│   ├── booking.html       # Multi-step booking process
│   ├── about.html         # About page (placeholder)
│   ├── contact.html       # Contact page (placeholder)
│   └── confirmation.html  # Booking confirmation (placeholder)
└── shared/
    └── styles.css         # Shared CSS styles for both applications
```

## 🎨 Features Demonstrated

### Admin Dashboard
- **Today's Schedule**: Visual timeline with appointment statuses
- **Service Management**: Add/edit services with image upload capability
- **Quick Actions**: Fast access to common tasks
- **Analytics Overview**: Basic statistics and recent activity

### Client Booking Flow
- **Service Discovery**: Browse by category with visual service cards
- **Image Integration**: Services display uploaded images prominently
- **Multi-Step Booking**: Guided process (Service → Staff/Date → Time → Details)
- **Responsive Design**: Works on desktop and mobile devices

### Key Visual Elements
- **Service Images**: Placeholder images showing where uploaded photos would appear
- **Interactive Calendar**: Date selection with availability indicators
- **Time Slot Selection**: Visual time picker with real-time availability
- **Status Badges**: Color-coded appointment statuses
- **Filtering**: Search and category filtering for services

## 🖼️ Image Integration

The prototype specifically demonstrates the enhanced image functionality:

1. **Service Cards**: Each service displays an image prominently
2. **Upload Interface**: Admin service management includes file upload fields
3. **Visual Browsing**: Client-side service selection enhanced with images
4. **Responsive Images**: Images adapt to different screen sizes

## 🚀 Technology Stack (For Final Implementation)

- **Frontend**: Blazor Server/WebAssembly
- **Backend**: .NET 8 Web API
- **Database**: SQL Server with Dapper ORM
- **Authentication**: ASP.NET Core Identity
- **File Storage**: Local file system → Azure Blob Storage

## 📱 Responsive Design

The prototype is fully responsive and includes:
- Mobile-friendly navigation
- Adaptive grid layouts
- Touch-friendly buttons and form elements
- Optimized image display across devices

## 🔗 Navigation

All pages are interconnected with:
- **Admin Navigation**: Access to all admin features
- **Client Navigation**: Service discovery and booking flow
- **Cross-App Links**: Admin can view client site, clients can access admin (with proper auth)

## 🎯 Next Steps

This prototype validates the core booking flow and visual design. The next phase would involve:

1. Converting HTML to Blazor components
2. Implementing .NET Web API backend
3. Setting up SQL Server database with Dapper
4. Adding authentication and authorization
5. Implementing file upload and image storage
6. Adding real-time availability checking
7. Integrating email notifications

## 📖 Usage

Open any HTML file in a web browser to explore the prototype. Start with:
- `client/index.html` for the client booking experience
- `admin/dashboard.html` for the admin management interface

All navigation links are functional and will guide you through the complete user experience.