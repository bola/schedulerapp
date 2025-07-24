import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { IonicModule } from '@ionic/angular';
import { MainLayoutComponent } from '../../components/main-layout/main-layout.component';
import { AuthService } from '../../services/auth.service';
import { User } from '../../interfaces/auth.interface';

interface ActivityItem {
  title: string;
  description: string;
  icon: string;
  color: string;
  timestamp: Date;
}

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.page.html',
  styleUrls: ['./dashboard.page.scss'],
  standalone: true,
  imports: [CommonModule, IonicModule, MainLayoutComponent]
})
export class DashboardPage implements OnInit {
  currentUser: User | null = null;
  userDisplayName: string = '';
  todayDate: Date = new Date();

  // KPI Data
  todaysAppointments: number = 0;
  todaysRevenue: number = 0;
  totalClients: number = 0;
  bookingRate: number = 0;

  // Monthly Stats
  monthlyAppointments: number = 0;
  monthlyRevenue: number = 0;
  newClientsThisMonth: number = 0;

  // Recent Activities
  recentActivities: ActivityItem[] = [];

  constructor(
    private authService: AuthService,
    private router: Router
  ) { }

  ngOnInit() {
    this.loadUserData();
    this.loadDashboardData();
  }

  private loadUserData() {
    this.currentUser = this.authService.getCurrentUser();
    if (this.currentUser) {
      this.userDisplayName = this.currentUser.firstName || this.currentUser.email.split('@')[0];
    }
  }

  private loadDashboardData() {
    // For now, we'll use demo data. In production, these would come from API calls
    this.loadKPIData();
    this.loadMonthlyStats();
    this.loadRecentActivities();
  }

  private loadKPIData() {
    // Demo KPI data - in production, these would be API calls
    this.todaysAppointments = 12;
    this.todaysRevenue = 1850;
    this.totalClients = 245;
    this.bookingRate = 87;
  }

  private loadMonthlyStats() {
    // Demo monthly stats - in production, these would be API calls
    this.monthlyAppointments = 289;
    this.monthlyRevenue = 28450;
    this.newClientsThisMonth = 23;
  }

  private loadRecentActivities() {
    // Demo activity data - in production, this would be an API call
    this.recentActivities = [
      {
        title: 'New Appointment Booked',
        description: 'Sarah Johnson - Deep Tissue Massage',
        icon: 'calendar-outline',
        color: 'primary',
        timestamp: new Date(Date.now() - 5 * 60 * 1000) // 5 minutes ago
      },
      {
        title: 'Payment Received',
        description: '$120 - Mark Thompson',
        icon: 'cash-outline',
        color: 'success',
        timestamp: new Date(Date.now() - 15 * 60 * 1000) // 15 minutes ago
      },
      {
        title: 'New Client Registered',
        description: 'Emma Davis joined your spa',
        icon: 'person-add-outline',
        color: 'secondary',
        timestamp: new Date(Date.now() - 45 * 60 * 1000) // 45 minutes ago
      },
      {
        title: 'Appointment Completed',
        description: 'Lisa Chen - Facial Treatment',
        icon: 'checkmark-circle-outline',
        color: 'success',
        timestamp: new Date(Date.now() - 2 * 60 * 60 * 1000) // 2 hours ago
      },
      {
        title: 'Low Stock Alert',
        description: 'Lavender Oil - 3 units remaining',
        icon: 'warning-outline',
        color: 'warning',
        timestamp: new Date(Date.now() - 3 * 60 * 60 * 1000) // 3 hours ago
      }
    ];
  }

  // Navigation methods for quick actions
  navigateToBookings() {
    // TODO: Navigate to bookings page when implemented
    console.log('Navigate to bookings');
  }

  navigateToClients() {
    // TODO: Navigate to clients page when implemented
    console.log('Navigate to clients');
  }

  navigateToServices() {
    // TODO: Navigate to services page when implemented
    console.log('Navigate to services');
  }

}