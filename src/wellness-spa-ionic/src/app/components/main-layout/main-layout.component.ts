import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, NavigationEnd } from '@angular/router';
import { Subscription } from 'rxjs';
import { filter } from 'rxjs/operators';
import { IonicModule } from '@ionic/angular';
import { AuthService } from '../../services/auth.service';
import { User } from '../../interfaces/auth.interface';

@Component({
  selector: 'app-main-layout',
  templateUrl: './main-layout.component.html',
  styleUrls: ['./main-layout.component.scss'],
  standalone: true,
  imports: [CommonModule, IonicModule]
})
export class MainLayoutComponent implements OnInit, OnDestroy {
  currentUser: User | null = null;
  userDisplayName: string = '';
  currentRoute: string = '';
  isUserMenuOpen: boolean = false;
  popoverEvent: Event | undefined;
  private routerSubscription: Subscription = new Subscription();

  constructor(
    private authService: AuthService,
    private router: Router
  ) { }

  ngOnInit() {
    this.loadUserData();
    this.subscribeToRouterEvents();
  }

  ngOnDestroy() {
    this.routerSubscription.unsubscribe();
  }

  private loadUserData() {
    this.currentUser = this.authService.getCurrentUser();
    if (this.currentUser) {
      // Use firstName if available, otherwise use email username
      this.userDisplayName = this.currentUser.firstName || 
                            this.currentUser.email.split('@')[0];
    }
  }

  private subscribeToRouterEvents() {
    this.routerSubscription = this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe((event: NavigationEnd) => {
        this.currentRoute = event.url;
      });
  }

  isActiveRoute(route: string): boolean {
    return this.currentRoute.startsWith(route);
  }

  navigateTo(route: string) {
    this.router.navigate([route]);
  }

  navigateToProfile() {
    this.router.navigate(['/settings']);
  }

  toggleUserMenu(event: Event) {
    event.stopPropagation();
    this.popoverEvent = event;
    this.isUserMenuOpen = !this.isUserMenuOpen;
  }

  closeUserMenu() {
    this.isUserMenuOpen = false;
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/login'], { replaceUrl: true });
  }
}