# Wellness Spa Management System

A comprehensive salon and spa management system built with modern web technologies, featuring client booking, staff management, inventory tracking, and business analytics.

## 🌟 Features

### Client Management
- **360° Client Profiles**: Comprehensive client information with appointment history, payment tracking, and preferences
- **Card & Table Views**: Flexible viewing options for client data
- **Client Search & Filtering**: Advanced search capabilities by name, email, phone, or status
- **Client Tags & Status**: VIP, New, Regular, and custom client categorization
- **Appointment History**: Complete tracking of all client interactions

### Advanced Dashboard
- **Real-time Analytics**: Live business insights with Chart.js integration
- **KPI Tracking**: Today's appointments, revenue, booking rates, and client metrics
- **Staff Performance**: Individual staff tracking with revenue and satisfaction metrics
- **Alert System**: Low stock alerts, appointment reminders, and business notifications
- **Quick Actions**: Direct access to common tasks and functions

### Staff Management
- **Staff Profiles**: Detailed staff information with roles, specialties, and contact details
- **Performance Tracking**: Revenue tracking, client satisfaction scores, and appointment metrics
- **Permission System**: Granular role-based access control
- **Schedule Management**: Today's schedule view with appointment status tracking
- **Status Indicators**: Available, busy, and offline status with real-time updates

### Inventory Management
- **Product Catalog**: Complete product management with categories and SKUs
- **Stock Tracking**: Real-time inventory levels with low stock alerts
- **Cost & Pricing**: Track cost prices, selling prices, and profit margins
- **Supplier Management**: Supplier information and reorder capabilities
- **Category Organization**: Skincare, Hair Care, Massage Products, Equipment, and more

### Booking System
- **Multi-Staff Calendar**: View all staff schedules simultaneously
- **Time Slot Management**: 8 AM - 6 PM scheduling with 1-hour slots
- **Drag & Drop**: Move appointments between staff members and time slots
- **Appointment Status**: In Progress, Completed, No Show, and Cancelled statuses
- **Quick Booking**: Click empty slots to create new appointments

### Configurable Settings
- **Business Information**: Customizable spa/salon details and branding
- **Service Tips**: Configurable tip suggestions with live preview
- **Consent Forms**: Dynamic consent form creation for different industries
- **Health Information**: Customizable health questionnaire fields
- **Payment Integration**: Paystack payment gateway setup

## 🎨 Design Features

### Dark Theme UI
- **Modern Aesthetic**: Sleek black background with hot pink (#ff1493) accent colors
- **Gradient Effects**: Beautiful linear gradients for headers and cards
- **Hover Animations**: Smooth transitions and hover effects throughout
- **Mobile Responsive**: Optimized for all device sizes

### User Experience
- **Intuitive Navigation**: Clean navigation with active state indicators
- **Modal Interfaces**: Professional modal dialogs for detailed views
- **Tab Interfaces**: Organized content with tabbed navigation
- **Search & Filter**: Advanced filtering options across all modules

## 📁 Project Structure

```
CalendarApp/
├── prototype/
│   ├── admin/
│   │   ├── dashboard.html      # Enhanced business dashboard
│   │   ├── clients.html        # Client 360° management
│   │   ├── staff.html          # Staff management system
│   │   ├── bookings.html       # Multi-staff scheduling
│   │   ├── inventory.html      # Inventory management
│   │   ├── settings.html       # Configurable business settings
│   │   └── services.html       # Service management
│   ├── client/
│   │   ├── index.html          # Client booking interface
│   │   ├── client-info.html    # Client information form
│   │   ├── payment.html        # Paystack payment integration
│   │   ├── services.html       # Service catalog
│   │   ├── about.html          # About page
│   │   └── contact.html        # Contact information
│   └── shared/
│       └── styles.css          # Shared styling
└── README.md                   # This file
```

## 🚀 Getting Started

### Prerequisites
- Modern web browser (Chrome, Firefox, Safari, Edge)
- Web server (optional for development)

### Installation
1. **Clone or download** the project files
2. **Navigate** to the project directory
3. **Open** `prototype/admin/dashboard.html` in your browser for the admin interface
4. **Open** `prototype/client/index.html` in your browser for the client booking interface

### Quick Start
1. **Admin Dashboard**: Start with `admin/dashboard.html` to see the complete business overview
2. **Client Booking**: Use `client/index.html` to experience the customer booking flow
3. **Staff Management**: Access `admin/staff.html` to manage staff profiles and permissions
4. **Inventory**: View `admin/inventory.html` for product and stock management

## 💡 Key Technologies

- **HTML5**: Semantic markup and modern web standards
- **CSS3**: Advanced styling with Grid, Flexbox, and animations
- **JavaScript**: ES6+ features with modular design patterns
- **Chart.js**: Interactive charts and data visualization
- **Local Storage**: Client-side data persistence
- **Responsive Design**: Mobile-first approach with CSS Grid and Flexbox

## 🔧 Configuration

### Business Setup
1. Navigate to **Settings** in the admin panel
2. Configure your **Business Information**
3. Set up **Payment & Tips** with custom tip percentages
4. Create **Consent Forms** specific to your industry
5. Customize **Health Information** fields as needed

### Staff Configuration
1. Add staff members through **Staff Management**
2. Set up **roles and permissions** for each staff member
3. Configure **specialties and services** per staff member
4. Set **availability schedules** and working hours

### Service Configuration
1. Define your **service catalog** with pricing
2. Set up **service categories** and descriptions
3. Configure **service duration** and requirements
4. Link services to **specific staff members**

## 📊 Analytics & Reporting

### Dashboard Metrics
- **Revenue Tracking**: Daily, monthly, and yearly revenue analytics
- **Appointment Analytics**: Booking trends and completion rates
- **Staff Performance**: Individual performance metrics and comparisons
- **Client Analytics**: New clients, retention rates, and satisfaction scores

### Real-time Updates
- **Live Data**: Dashboard updates every 30 seconds
- **Status Tracking**: Real-time appointment and staff status
- **Inventory Alerts**: Automatic low stock notifications
- **Performance Metrics**: Live calculation of KPIs and metrics

## 🎯 Industry Applications

This system is designed to be configurable for various industries:

- **Spas & Wellness Centers**
- **Beauty Salons**
- **Massage Therapy Clinics**
- **Fitness Centers**
- **Medical Spas**
- **Barbershops**
- **Nail Salons**
- **Physiotherapy Clinics**

## 🔐 Security Features

- **No Server Dependencies**: Runs entirely client-side for enhanced security
- **Payment Security**: Paystack integration ensures PCI compliance
- **Data Privacy**: No sensitive data stored on external servers
- **Role-based Access**: Granular permission system for staff access control

## 📱 Mobile Optimization

- **Responsive Design**: Optimized for tablets and smartphones
- **Touch-friendly Interface**: Large buttons and touch targets
- **Mobile Navigation**: Collapsible menu for mobile devices
- **Optimized Forms**: Mobile-friendly form inputs and validation

## 🛠️ Customization

### Styling
- **CSS Variables**: Easy color scheme modification
- **Component-based CSS**: Modular styling for easy customization
- **Brand Colors**: Update primary colors in the CSS files
- **Layout Options**: Flexible grid systems for layout modifications

### Functionality
- **Modular JavaScript**: Easy to extend and modify features
- **API Integration**: Ready for backend API integration
- **Data Models**: Structured data models for easy database integration
- **Event System**: Custom event handling for feature extensions

## 📈 Future Enhancements

- **Backend Integration**: Database connectivity and server-side processing
- **Advanced Analytics**: Machine learning insights and predictive analytics
- **Mobile App**: Native mobile applications for iOS and Android
- **Multi-location Support**: Franchise and multi-location management
- **Advanced Reporting**: PDF reports and automated email summaries
- **Integration APIs**: Third-party integrations (QuickBooks, MailChimp, etc.)

## 🤝 Contributing

This is a prototype system designed for demonstration and development purposes. To extend or modify:

1. **Fork** the project
2. **Create** a feature branch
3. **Make** your changes
4. **Test** thoroughly across different browsers
5. **Submit** a pull request with detailed descriptions

## 📄 License

This project is provided as-is for demonstration and educational purposes. Please ensure compliance with local business and data protection regulations when implementing in production environments.

## 📞 Support

For questions, customization requests, or technical support:
- **Documentation**: Refer to inline code comments for technical details
- **Best Practices**: Follow the established patterns for consistency
- **Testing**: Test all changes across multiple browsers and devices

---

**Built with ❤️ for the wellness and beauty industry**

*Empowering businesses with modern, efficient, and beautiful management tools.*