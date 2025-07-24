import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { IonicModule, LoadingController, ToastController } from '@ionic/angular';
import { AuthService } from '../../services/auth.service';
import { LoginRequest } from '../../interfaces/auth.interface';

@Component({
  selector: 'app-login',
  templateUrl: './login.page.html',
  styleUrls: ['./login.page.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, IonicModule]
})
export class LoginPage implements OnInit {
  loginForm: FormGroup;
  showPassword = false;
  isLoading = false;
  loginError = '';

  constructor(
    private formBuilder: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private loadingController: LoadingController,
    private toastController: ToastController
  ) {
    this.loginForm = this.formBuilder.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required]]
    });
  }

  ngOnInit() {
    // Pre-fill with test credentials for development
    this.loginForm.patchValue({
      email: 'bolao@eminenttechnology.com',
      password: '2Bad4y0u!'
    });
  }

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }

  async onLogin() {
    if (this.loginForm.valid) {
      this.isLoading = true;
      this.loginError = '';
      
      const loading = await this.loadingController.create({
        message: 'Signing in...',
        spinner: 'circular'
      });
      await loading.present();

      const credentials: LoginRequest = {
        Email: this.loginForm.value.email,
        Password: this.loginForm.value.password,
        TenantDomain: window.location.hostname
      };

      this.authService.login(credentials).subscribe({
        next: async (response) => {
          await loading.dismiss();
          this.isLoading = false;
          
          if (response.success) {
            const toast = await this.toastController.create({
              message: 'Welcome back!',
              duration: 2000,
              color: 'success',
              position: 'top'
            });
            await toast.present();
            
            // Navigate to dashboard
            this.router.navigate(['/dashboard'], { replaceUrl: true });
          } else {
            this.loginError = response.message || 'Login failed. Please try again.';
          }
        },
        error: async (error) => {
          await loading.dismiss();
          this.isLoading = false;
          this.loginError = error.message || 'Connection error. Please check your network.';
          
          const toast = await this.toastController.create({
            message: this.loginError,
            duration: 3000,
            color: 'danger',
            position: 'top'
          });
          await toast.present();
        }
      });
    } else {
      // Mark all fields as touched to show validation errors
      Object.keys(this.loginForm.controls).forEach(key => {
        this.loginForm.get(key)?.markAsTouched();
      });
    }
  }
}