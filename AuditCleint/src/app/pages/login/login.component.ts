import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
})
export class LoginComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  loginForm!: FormGroup;
  isSubmitting = signal(false);
  errorMessage = signal<string | null>(null);
  showPassword = signal(false);

  ngOnInit(): void {
    const rememberedCode = this.authService.getRememberedIdentifier();

    this.loginForm = this.fb.group({
      usernameOrEmployeeCode: [rememberedCode || '', [Validators.required]],
      password: ['', [Validators.required]],
      rememberMe: [!!rememberedCode],
    });
  }

  get usernameControl() {
    return this.loginForm.get('usernameOrEmployeeCode');
  }

  get passwordControl() {
    return this.loginForm.get('password');
  }

  togglePasswordVisibility(): void {
    this.showPassword.update((val) => !val);
  }

  onSubmit(): void {
    this.errorMessage.set(null);

    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    const { usernameOrEmployeeCode, password, rememberMe } = this.loginForm.value;

    this.isSubmitting.set(true);

    this.authService
      .login({
        usernameOrEmployeeCode: usernameOrEmployeeCode.trim(),
        password,
      })
      .subscribe({
        next: () => {
          this.authService.setRememberedIdentifier(
            usernameOrEmployeeCode.trim(),
            !!rememberMe
          );
          this.isSubmitting.set(false);

          // Navigate to returnUrl or default to dashboard
          const returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/dashboard';
          this.router.navigateByUrl(returnUrl);
        },
        error: (error) => {
          this.isSubmitting.set(false);
          let message = 'Invalid username/employee code or password. Please try again.';

          if (error?.status === 0) {
            message = 'Unable to reach the authentication server (https://localhost:7206). Please ensure the backend is running.';
          } else if (error?.error?.message) {
            message = error.error.message;
          } else if (typeof error?.error === 'string' && error.error.length > 0) {
            message = error.error;
          } else if (error?.status === 401) {
            message = 'Unauthorized: Invalid credentials provided.';
          } else if (error?.status === 400) {
            message = 'Bad Request: Please check the supplied credentials.';
          }

          this.errorMessage.set(message);
        },
      });
  }

  dismissError(): void {
    this.errorMessage.set(null);
  }
}
